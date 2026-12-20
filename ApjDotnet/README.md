# APJ.NET — portage d'apj-core2 en .NET 8

Ce dépôt contient le portage en C# de **`apj-core2.jar`** (69 classes Java, 25 packages), avec le **socle minimal** d'`apj-core.jar` dont il dépend. La base cible est **Oracle**.

L'API reste volontairement fidèle à APJ : un développeur APJ y retrouve les mêmes packages, classes et méthodes.

## Structure

```
ApjDotnet/
├── src/Apj.Core/        socle (sous-ensemble d'apj-core.jar)
│   ├── bean/            ClassMAPTable, ClassUser, ClassEtat, TypeObjet, ClassGeom, UploadPj,
│   │                    CGenUtil, ResultatEtSomme, ListeColonneTable, AdminGen, GenUtil
│   ├── utilitaire/      UtilDB, ApjConnection, Dialecte(Oracle), PropertiesLoader, Utilitaire, ChiffreLettre
│   ├── historique/      MapHistorique, MapUtilisateur, MapUtilisateurServiceDirection, MapRoles
│   ├── constante/       ConstanteEtat
│   ├── user/            UserEJB (interface) + UserEJBBean (CRUD, transactions, visa, filtre par rang)
│   └── affichage/       Page.GetContenuServlet, TableauRecherche, PageUpload, FileItem, Reflexion
├── src/Apj.Core2/       portage complet d'apj-core2.jar (mêmes packages qu'en Java)
├── tests/Apj.Tests/     tests xUnit sans base de données
├── sql/01-apj-systeme-oracle.sql   tables système du framework (+ séquences et fonctions getseq)
└── apj.properties.exemple
```

## Correspondances Java → C#

| Java (APJ) | C# (APJ.NET) |
|---|---|
| package `utilisateur` | `namespace utilisateur` (nom identique, en minuscules) |
| champ + `getX/setX` | propriété `X { get; set; }` (= colonne, casse ignorée) |
| `construirePK(Connection c)` | `ConstruirePK(ApjConnection c)` |
| `java.sql.Connection` | `utilitaire.ApjConnection` (`SetAutoCommit`, `Commit`, `Rollback`, `Close`) |
| `java.sql.Date` / `Timestamp` | `DateTime?` |
| `ResultSet` | `DbDataReader` |
| `Class.forName(c).newInstance()` | `affichage.Reflexion.Instancier(c)` |
| `HttpServletRequest` / session | `HttpRequest` / `web.SessionApj.GetAttribute(ctx, "u")` |
| `FileItem` (commons-fileupload) | `affichage.FileItem` (`web.FormulaireMultipart.ParseRequest`) |
| Apache POI | NPOI (même API) |
| zxing | ZXing.Net (+ encodeur PNG intégré) |
| JasperReports | `reporting.IMoteurRapport` (à brancher : `ReportingUtils.Moteur = …`) |
| iText HTML → PDF | `web.servlet.IConvertisseurHtmlPdf` (à brancher : `ServletDownload.ConvertisseurPdf = …`) |

Seules les **propriétés des classes dérivées** sont mappées. Les réglages du framework restent des méthodes (`SetNomTable`, `PreparePk`, `MakePK`…), ce qui évite de les confondre avec des colonnes. Pour qu'une propriété ne soit jamais mappée, ajoutez-lui `[NonMappe]`.

## Écrire une classe métier

```csharp
using bean;
using utilitaire;

public class Logement : ClassEtat
{
    public string Id { get; set; }
    public string IdFokontany { get; set; }
    public string Lot { get; set; }
    public DateTime? DateCreation { get; set; }

    public Logement() { SetNomTable("LOGEMENT"); }

    public override string GetAttributIDName() => "id";
    public override string GetTuppleID() => Id;
    public override void ConstruirePK(ApjConnection c)
    {
        PreparePk("LOG", "getseqlogement");   // séquence seqlogement + fonction getseqlogement
        Id = MakePK(c);                        // LOG000001
    }
    public override void Controler(ApjConnection c)
    {
        if (string.IsNullOrEmpty(Lot)) throw new Exception("Le LOT est obligatoire");
    }
}

// lecture « par l'exemple »
var crt = new Logement { IdFokontany = "FKT000003" };
Logement[] liste = (Logement[])CGenUtil.Rechercher(crt, null, null, null, " order by lot");

// écriture via la façade (transaction + historique)
var u = new user.UserEJBBean();
u.TestLogin("admin", "admin");
u.CreateObject(new Logement { IdFokontany = "FKT000003", Lot = "LOT II A 45" });
```

## Brancher dans une application ASP.NET Core

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
var app = builder.Build();
app.UseSession();
app.MapApj();   // /autocomplete, /Deroulante, /download, /ImportUtilServlet

app.MapPost("/login", (HttpContext ctx, string identifiant, string passe) =>
{
    var u = new user.UserEJBBean();
    u.TestLogin(identifiant, passe);
    web.SessionApj.SetAttribute(ctx, "u", u);      // équivalent de session.setAttribute("u", u)
    return Results.Redirect("/");
});
app.Run();
```

## Démarrer

1. Exécuter `sql/01-apj-systeme-oracle.sql` sur le schéma Oracle.
2. Copier `apj.properties.exemple` en `apj.properties` à côté de l'exécutable, ou définir `APJ_PROPERTIES`.
3. Lancer `dotnet build`, puis `dotnet test` (les tests n'ont pas besoin d'Oracle).

## Écarts connus avec le Java

Chaque écart est signalé dans le code par un commentaire `// NOTE portage`. Les principaux :

- **Bugs Java corrigés :**
  - le constructeur `MenuDynamique(id)` levait toujours « ID NON VALIDE » ;
  - une apostrophe manquait dans `Table.GetListeTable` ;
  - certains constructeurs ne fixaient pas la table ;
  - `Date.getHours()` faisait échouer les notifications ;
  - `ServletDownload` n'exportait rien quand `donnee=1` et `recap` étaient renseignés ;
  - l'appel réflexif de `SigService.around` échouait.
- **Bugs Java conservés et signalés :**
  - `DeleteFromServeur` supprime `where id = null`, donc rien ;
  - le changement d'année casse la numérotation de `UtilitaireServeurPDF` ;
  - `GestionRole` écrit l'historique au nom de l'utilisateur `"1060"`, codé en dur ;
  - `Table.GetListeTable(idrole)` lit `r.nomtable` au lieu de `r.tablename`.
- **Sécurité :** les valeurs concaténées dans le SQL sont échappées (`Utilitaire.ReplaceChar`). `ac_Where` et `awhere` restent concaténés tels quels, comme en Java : ne les alimentez jamais avec une saisie libre.
- **SIG :** `service.SigService` garde le SQL PostGIS d'origine. Il faut le réécrire en Oracle Spatial pour l'utiliser sur Oracle.
- **Swing :** `JPanel.paint` n'est pas porté. Les QR codes sont produits directement en PNG (`byte[]`).
- **Authentification :** `UserEJBBean.TestLogin` compare le mot de passe en clair. Surchargez `VerifierMotDePasse` pour brancher un hachage ; l'APJ Java utilisait un chiffrement réversible, ParamCrypt.
- **Vues CNAPS :** `NOTIFICATION_LIBELLE*`, `NOTIF_COMPLET` et `RESTRICTION_LIBELLE` ne sont pas créées par le script SQL.
- **Licence NPOI :** NPOI 2.8 demande d'accepter sa licence (OSMF EULA), via `<AcceptNPOIOSMFLicense>true</AcceptNPOIOSMFLicense>` dans `Apj.Core2.csproj`. Sinon, revenez à NPOI 2.7.x.
