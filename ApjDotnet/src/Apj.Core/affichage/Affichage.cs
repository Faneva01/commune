using System.Net;
using System.Security;
using System.Text;
using bean;
using utilitaire;

namespace affichage
{
    /// <summary>
    /// Remplace <c>org.apache.commons.fileupload.FileItem</c> : un champ d'un formulaire multipart
    /// (champ texte ou fichier). Côté ASP.NET Core, <c>web.FormulaireMultipart</c> (Apj.Core2) construit ces objets.
    /// </summary>
    public class FileItem
    {
        public string FieldName { get; set; }
        public bool IsFormField { get; set; }
        /// <summary>Nom du fichier envoyé (null pour un champ texte).</summary>
        public string Name { get; set; }
        public string ContentType { get; set; }
        public byte[] Contenu { get; set; } = Array.Empty<byte>();
        private string valeurTexte;

        public long GetSize() => Contenu.LongLength;
        public string GetFieldName() => FieldName;
        public string GetName() => Name;
        public string GetContentType() => ContentType;
        public bool IsFormFieldItem() => IsFormField;
        public byte[] Get() => Contenu;
        public Stream GetInputStream() => new MemoryStream(Contenu, false);

        public string GetString() => valeurTexte ?? Encoding.UTF8.GetString(Contenu);
        public string GetString(string encodage) => valeurTexte ?? Encoding.GetEncoding(encodage).GetString(Contenu);

        /// <summary>Écrit le fichier sur disque (<c>FileItem.write(File)</c>).</summary>
        public void Write(string chemin) => File.WriteAllBytes(chemin, Contenu);

        public static FileItem Champ(string nom, string valeur) =>
            new FileItem { FieldName = nom, IsFormField = true, valeurTexte = valeur ?? "", Contenu = Encoding.UTF8.GetBytes(valeur ?? "") };

        public static FileItem Fichier(string nom, string nomFichier, string typeContenu, byte[] contenu) =>
            new FileItem { FieldName = nom, IsFormField = false, Name = nomFichier, ContentType = typeContenu, Contenu = contenu };
    }

    /// <summary>
    /// Sous-ensemble de <c>affichage.Page</c> : les deux méthodes statiques appelées par les servlets
    /// de listes déroulantes dépendantes (<c>/Deroulante</c>).
    /// </summary>
    public static class Page
    {
        /// <summary>
        /// Ordre des paramètres identique au Java (valeurFiltre, nomTable, nomClasse, colFiltre, colValeur, colAffiche).
        /// Instancie <paramref name="nomClasse"/>, lit <c>select * from nomTable where colFiltre='valeur'</c>
        /// et renvoie <c>{"valeure":[{"id":"..","valeur":".."}, …]}</c>.
        /// </summary>
        public static string GetContenuServlet(string valeurFiltre, string nomTable, string nomClasse,
            string nomColoneFiltre, string nomColvaleur, string nomColAffiche) =>
            Construire(nomClasse, nomTable, nomColoneFiltre, valeurFiltre, nomColvaleur, nomColAffiche, false);

        /// <summary>Idem, avec une première option vide <c>{"id":"","valeur":"-"}</c> si <paramref name="avecTiret"/>.</summary>
        public static string GetContenuServletWithTiret(string valeurFiltre, string nomTable, string nomClasse,
            string nomColoneFiltre, string nomColvaleur, string nomColAffiche, bool avecTiret) =>
            Construire(nomClasse, nomTable, nomColoneFiltre, valeurFiltre, nomColvaleur, nomColAffiche, avecTiret);

        private static string Construire(string nomClasse, string nomTable, string colFiltre, string valeur,
            string colValeur, string colAffiche, bool avecTiret)
        {
            var e = Reflexion.Instancier(nomClasse);
            e.SetNomTable(nomTable);
            var sql = "select * from " + nomTable + " where " + colFiltre + "='" + Utilitaire.ReplaceChar(valeur) + "'";
            var liste = (ClassMAPTable[])CGenUtil.Rechercher(e, sql);
            var sb = new StringBuilder("[");
            if (avecTiret)
            {
                sb.Append("{\"id\":\"\",\"valeur\":\"-\"}");
                if (liste.Length > 0) sb.Append(',');
            }
            for (int i = 0; i < liste.Length; i++)
            {
                var id = Convert.ToString(CGenUtil.GetValeurFieldByMethod(liste[i], colValeur));
                var aff = Convert.ToString(CGenUtil.GetValeurFieldByMethod(liste[i], colAffiche));
                sb.Append("{\"id\":\"").Append(Json(id)).Append("\",\"valeur\":\"").Append(Json(aff)).Append("\"}");
                if (i < liste.Length - 1) sb.Append(',');
            }
            sb.Append(']');
            return "{\"valeure\":" + sb + "}";
        }

        internal static string Json(string s) =>
            s == null ? "" : System.Text.Json.JsonEncodedText.Encode(s).ToString();
    }

    /// <summary>
    /// Sous-ensemble de <c>affichage.TableauRecherche</c> : tableau HTML d'une liste d'objets
    /// et ses exports CSV / XML (utilisé par <c>/download</c>).
    /// </summary>
    public class TableauRecherche
    {
        private readonly ClassMAPTable[] data;
        private readonly string[] colonnes;
        private string[] libelleAffiche;
        private string html;
        private string htmlPdf;
        private string expcsv;
        private string expxml;

        public TableauRecherche(ClassMAPTable[] data, string[] colonnes)
        {
            this.data = data ?? Array.Empty<ClassMAPTable>();
            this.colonnes = colonnes ?? Array.Empty<string>();
            libelleAffiche = this.colonnes;
        }

        public ClassMAPTable[] GetData() => data;
        public void SetLibelleAffiche(string[] valeur) => libelleAffiche = valeur;
        public string[] GetLibelleAffiche() => libelleAffiche;

        public void MakeHtml() => html = Generer("table table-bordered table-striped", "table");
        public void MakeHtmlPDF() => htmlPdf = Generer(null, "table-pdf");

        public string GetHtml()
        {
            if (html == null) MakeHtml();
            return html;
        }

        public string GetHtmlPDF()
        {
            if (htmlPdf == null) MakeHtmlPDF();
            return htmlPdf;
        }

        /// <summary>CSV séparé par des points-virgules (Excel français).</summary>
        public string GetExpcsv()
        {
            if (expcsv != null) return expcsv;
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(";", libelleAffiche.Select(Csv)));
            foreach (var o in data) sb.AppendLine(string.Join(";", colonnes.Select(c => Csv(Valeur(o, c)))));
            return expcsv = sb.ToString();
        }

        public void SetExpcsv(string valeur) => expcsv = valeur;

        public string GetExpxml()
        {
            if (expxml != null) return expxml;
            var sb = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<liste>\n");
            foreach (var o in data)
            {
                sb.Append("  <").Append(NomXml(o.GetNomTable())).Append('>');
                foreach (var c in colonnes)
                    sb.Append('<').Append(NomXml(c)).Append('>').Append(SecurityElement.Escape(Valeur(o, c)))
                      .Append("</").Append(NomXml(c)).Append('>');
                sb.Append("</").Append(NomXml(o.GetNomTable())).Append(">\n");
            }
            return expxml = sb.Append("</liste>").ToString();
        }

        public void SetExpxml(string valeur) => expxml = valeur;

        private string Generer(string classe, string id)
        {
            var sb = new StringBuilder("<table id=\"").Append(id).Append('"');
            if (classe != null) sb.Append(" class=\"").Append(classe).Append('"');
            sb.Append(" border=\"1\" width=\"100%\"><thead><tr>");
            foreach (var l in libelleAffiche) sb.Append("<th>").Append(WebUtility.HtmlEncode(l)).Append("</th>");
            sb.Append("</tr></thead><tbody>");
            foreach (var o in data)
            {
                sb.Append("<tr>");
                foreach (var c in colonnes) sb.Append("<td>").Append(WebUtility.HtmlEncode(Valeur(o, c))).Append("</td>");
                sb.Append("</tr>");
            }
            return sb.Append("</tbody></table>").ToString();
        }

        private static string Valeur(ClassMAPTable o, string colonne)
        {
            var v = o.GetValeur(colonne);
            return v == null ? "" : (string)ConversionValeur.DepuisBase(v, typeof(string));
        }

        private static string Csv(string s)
        {
            s ??= "";
            return s.IndexOfAny(new[] { ';', '"', '\n', '\r' }) >= 0 ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;
        }

        private static string NomXml(string s) => new string((s ?? "ligne").Where(ch => char.IsLetterOrDigit(ch) || ch == '_').ToArray());
    }

    /// <summary>
    /// Sous-ensemble de <c>affichage.PageUpload</c> : lecture d'un formulaire multipart.
    /// Champs spéciaux reconnus comme en APJ : <c>classe</c> (classe à instancier), <c>nomtable</c>.
    /// </summary>
    public class PageUpload
    {
        protected readonly Dictionary<string, string> valeurFromFileUpload = new(StringComparer.OrdinalIgnoreCase);
        protected readonly List<FileItem> fileItems = new();

        public PageUpload(FileItem[] items)
        {
            foreach (var item in items ?? Array.Empty<FileItem>())
            {
                if (item.IsFormField) valeurFromFileUpload[item.FieldName] = item.GetString();
                else fileItems.Add(item);
            }
        }

        public Dictionary<string, string> GetValeurFromFileUpload() => valeurFromFileUpload;

        /// <summary>Les fichiers (champs non texte) du formulaire.</summary>
        public List<FileItem> GetFileItems() => fileItems;

        public string GetValeur(string nom) => valeurFromFileUpload.TryGetValue(nom, out var v) ? v : null;

        /// <summary>Instancie la classe du champ <c>classe</c> et la remplit avec les champs de même nom que ses attributs.</summary>
        public ClassMAPTable GetObjectAvecValeur()
        {
            var nomClasse = GetValeur("classe") ?? throw new Exception("Champ 'classe' absent du formulaire");
            var o = Reflexion.Instancier(nomClasse);
            var table = GetValeur("nomtable");
            if (!string.IsNullOrEmpty(table)) o.SetNomTable(table);
            foreach (var p in o.GetFieldList())
            {
                if (valeurFromFileUpload.TryGetValue(p.Name, out var v)) o.SetValChamp(p.Name, v);
            }
            return o;
        }
    }

    /// <summary>
    /// Remplace <c>Class.forName(nom).newInstance()</c>. Les noms Java (« utilisateur.Role ») et .NET
    /// sont cherchés dans tous les assemblages chargés.
    /// ⚠ Comme en APJ, n'instanciez jamais une classe reçue d'un formulaire sans restreindre les espaces de noms autorisés.
    /// </summary>
    public static class Reflexion
    {
        public static Type TrouverType(string nomClasse)
        {
            var t = Type.GetType(nomClasse);
            if (t != null) return t;
            foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
            {
                t = a.GetType(nomClasse, false, true);
                if (t != null) return t;
            }
            throw new TypeLoadException("Classe introuvable : " + nomClasse);
        }

        public static ClassMAPTable Instancier(string nomClasse)
        {
            var t = TrouverType(nomClasse);
            if (!typeof(ClassMAPTable).IsAssignableFrom(t)) throw new Exception(nomClasse + " n'est pas une ClassMAPTable");
            return (ClassMAPTable)Activator.CreateInstance(t);
        }
    }
}
