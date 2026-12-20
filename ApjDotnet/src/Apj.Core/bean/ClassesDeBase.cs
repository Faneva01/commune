using System.Reflection;
using constante;
using utilitaire;

namespace bean
{
    /// <summary>Équivalent de <c>bean.ResultatEtSomme</c> : une page de résultats + les totaux.</summary>
    public class ResultatEtSomme
    {
        private object[] resultat;
        private double[] sommeEtNombre;

        public ResultatEtSomme() { }
        public ResultatEtSomme(object[] resultat) { this.resultat = resultat; }
        public ResultatEtSomme(object[] resultat, double[] sommeEtNombre)
        {
            this.resultat = resultat;
            this.sommeEtNombre = sommeEtNombre;
        }

        public object[] GetResultat() => resultat;
        public void SetResultat(object[] valeur) => resultat = valeur;

        /// <summary>Une case par colonne sommée, puis le nombre total de lignes en dernier.</summary>
        public double[] GetSommeEtNombre() => sommeEtNombre;
        public void SetSommeEtNombre(double[] valeur) => sommeEtNombre = valeur;

        public void Initialise(string[] colSomme)
        {
            resultat = Array.Empty<object>();
            sommeEtNombre = new double[(colSomme?.Length ?? 0) + 1];
        }

        /// <summary>Met l'attribut à 0 sur toutes les lignes et remet les sommes à 0.</summary>
        public void Cacher(string nomChamp)
        {
            if (resultat != null)
                foreach (ClassMAPTable o in resultat) o.SetValChamp(nomChamp, 0);
            if (sommeEtNombre != null)
                for (int i = 0; i < sommeEtNombre.Length - 1; i++) sommeEtNombre[i] = 0;
        }
    }

    /// <summary>
    /// Équivalent de <c>bean.ClassUser</c> : ajoute le suivi de l'utilisateur.
    /// ⚠ comme en Java, n'en héritez pas directement : utilisez <see cref="ClassEtat"/>.
    /// </summary>
    public abstract class ClassUser : ClassMAPTable
    {
        public string Iduser { get; set; }
        public string Idverif { get; set; }
        public string Idrempli { get; set; }
        public DateTime? Dateverif { get; set; }
        public DateTime? Daterempli { get; set; }
        public DateTime? Datesaisie { get; set; }
        public string Direction { get; set; }
        public string Service { get; set; }
    }

    /// <summary>
    /// Équivalent de <c>bean.ClassEtat</c> : objet à cycle de vie (créé 1 → visé 11, annulé 0, clôturé 9…).
    /// Règle APJ : <c>etat &gt;= 11</c> ⇒ objet figé.
    /// </summary>
    public abstract class ClassEtat : ClassUser
    {
        public int Etat { get; set; } = ConstanteEtat.GetEtatCreer();

        /// <summary>Visa : <c>ControlerUpdate</c>, état 1 → 11, UPDATE + historique « Validation par … ».</summary>
        public virtual object ValiderObject(string refUser, ApjConnection c)
        {
            SetMode("modif");
            ControlerUpdate(c);
            if (Etat >= ConstanteEtat.GetEtatValider()) throw new Exception("Objet deja vise");
            Etat = ConstanteEtat.GetEtatValider();
            SetActionValidation("Validation");
            UpdateToTableWithHisto(refUser, c);
            return this;
        }

        public virtual void ControleAnnule(ApjConnection c) { }

        public virtual object AnnulerObject(string refUser, ApjConnection c)
        {
            SetMode("modif");
            ControleAnnule(c);
            Etat = ConstanteEtat.GetEtatAnnuler();
            SetActionValidation("Annulation");
            UpdateToTableWithHisto(refUser, c);
            return this;
        }

        public virtual void AnnulerVisa(string refUser, ApjConnection c)
        {
            SetMode("modif");
            Etat = ConstanteEtat.GetEtatCreer();
            SetActionValidation("Annulation visa");
            UpdateToTableWithHisto(refUser, c);
        }

        public virtual object CloturerObject(string refUser, ApjConnection c)
        {
            Controler(c);
            Etat = ConstanteEtat.GetEtatCloture();
            SetActionValidation("Cloture");
            UpdateToTableWithHisto(refUser, c);
            return this;
        }

        /// <summary>Action métier libre (livrer, payer…) : à surcharger.</summary>
        public virtual void ChangeState(string acte, string refUser, ApjConnection c) =>
            throw new NotSupportedException("Action non geree : " + acte);

        /// <summary>UPDATE table SET etat = valeur WHERE id = 'id' — sans contrôle ni historique.</summary>
        public int UpdateEtat(int valeur, string id, ApjConnection c) =>
            UpdateToTable("etat = " + valeur + " where " + GetAttributIDName() + " = '" + Utilitaire.ReplaceChar(id) + "'", c);

        public string ChaineEtat() => GetEtatText(Etat);

        public static string GetEtatText(int etat) => etat switch
        {
            0 => "<b style='color:orange'>ANNUL&Eacute;(E)</b>",
            1 => "<b style='color:blue'>CR&Eacute;&Eacute;(E)</b>",
            9 => "<b style='color:gray'>CL&Ocirc;TUR&Eacute;(E)</b>",
            11 => "<b style='color:green'>TRAIT&Eacute;(E)</b>",
            _ => etat.ToString()
        };
    }

    /// <summary>Équivalent de <c>bean.TypeObjet</c> : table de référence (id, val, desce).</summary>
    public class TypeObjet : ClassMAPTable
    {
        public string Id { get; set; }
        public string Val { get; set; }
        public string Desce { get; set; }

        public TypeObjet() { }

        public TypeObjet(string nomTable) { SetNomTable(nomTable); }

        public TypeObjet(string id, string val, string desce)
        {
            Id = id; Val = val; Desce = desce;
        }

        public TypeObjet(string nomTable, string id, string val, string desce) : this(id, val, desce)
        {
            SetNomTable(nomTable);
        }

        /// <summary>(nomTable, nomProcedure, prefixe, val, desce) : prêt pour une insertion.</summary>
        public TypeObjet(string nomTable, string nomProcedure, string prefixe, string val, string desce)
        {
            SetNomTable(nomTable);
            PreparePk(prefixe, nomProcedure);
            Val = val; Desce = desce;
        }

        public override string GetAttributIDName() => "id";
        public override string GetTuppleID() => Id;
        public override string[] GetMotCles() => new[] { "id", "val", "desce" };
        public override string[] GetValMotCles() => new[] { "val" };
        public override string GetValColLibelle() => Val;

        public override void ConstruirePK(ApjConnection c) => Id = MakePK(c);

        public static TypeObjet GetById(string id, TypeObjet[] liste) => liste.FirstOrDefault(t => t.Id == id);
    }

    /// <summary>
    /// Équivalent de <c>bean.ClassGeom</c> (objet géographique). En Java : attribut PostGIS <c>PGgeometry geom</c>.
    /// Ici la géométrie est gardée en WKT (texte) : à convertir côté SQL (SDO_UTIL.FROM_WKTGEOMETRY en Oracle).
    /// </summary>
    public abstract class ClassGeom : ClassEtat
    {
        public string Geom { get; set; }

        public object GetValField(PropertyInfo champ) => champ.GetValue(this);
    }

    /// <summary>Équivalent de <c>bean.UploadPj</c> : pièce jointe (id, libelle, chemin, mere).</summary>
    public class UploadPj : ClassMAPTable
    {
        private string libelle;

        public string Id { get; set; }
        public string Chemin { get; set; }
        public string Mere { get; set; }

        /// <summary>Libellé vide ⇒ "-" (comme APJ).</summary>
        public string Libelle
        {
            get => libelle;
            set => libelle = string.IsNullOrEmpty(value) ? "-" : value;
        }

        public UploadPj() { }
        public UploadPj(string nomTable) { SetNomTable(nomTable); }

        public UploadPj(string nomTable, string nomProcedure, string prefixe, string libelle, string chemin, string mere)
        {
            SetNomTable(nomTable);
            SetNomProcedureSequence(nomProcedure);
            SetIndicePk(prefixe);
            Libelle = libelle; Chemin = chemin; Mere = mere;
        }

        public override string GetAttributIDName() => "id";
        public override string GetTuppleID() => Id;
        public override void ConstruirePK(ApjConnection c) => Id = MakePK(c);
    }

    /// <summary>Équivalent de <c>bean.AdminGen</c> : filtrage en mémoire d'un tableau d'objets.</summary>
    public static class AdminGen
    {
        /// <summary>Garde les objets dont chaque attribut <c>colonnes[i]</c> vaut <c>valeurs[i]</c> (texte, casse ignorée).</summary>
        public static ClassMAPTable[] Find(ClassMAPTable[] liste, string[] colonnes, string[] valeurs)
        {
            if (liste == null) return Array.Empty<ClassMAPTable>();
            var res = liste.Where(o =>
            {
                for (int i = 0; i < colonnes.Length; i++)
                {
                    var v = o.GetValeur(colonnes[i]);
                    var s = v == null ? null : (string)ConversionValeur.DepuisBase(v, typeof(string));
                    if (!string.Equals(s, valeurs[i], StringComparison.OrdinalIgnoreCase)) return false;
                }
                return true;
            }).ToArray();
            if (liste.Length == 0) return res;
            var tableau = Array.CreateInstance(liste.GetType().GetElementType()!, res.Length);
            Array.Copy(res, tableau, res.Length);
            return (ClassMAPTable[])tableau;
        }
    }

    /// <summary>
    /// Équivalent minimal de <c>bean.GenUtil</c> (ancienne API de lecture, antérieure à CGenUtil),
    /// conservée pour les classes qui en héritent encore (<c>lc.DirectionUtil</c>).
    /// </summary>
    public abstract class GenUtil
    {
        protected string nomTable;
        protected string nomCle;

        protected GenUtil() { }

        protected GenUtil(string nomTable, string nomCle)
        {
            this.nomTable = nomTable;
            this.nomCle = nomCle;
        }

        public string GetNomTable() => nomTable;
        public void ModifNomTable(string valeur) => nomTable = valeur;

        /// <summary>Convertit tout le résultat en objets.</summary>
        public abstract object[] ResultatGen(System.Data.Common.DbDataReader r);

        /// <summary>Convertit au plus <paramref name="nombre"/> lignes.</summary>
        public abstract object[] ResultatLimit(int nombre, System.Data.Common.DbDataReader r);

        /// <summary><c>select * from nomTable where 1&lt;2 {apresWhere}</c>.</summary>
        public object[] Rechercher(string apresWhere, ApjConnection c = null)
        {
            bool estOuvert = false;
            try
            {
                if (c == null) { c = new UtilDB().GetConn(); estOuvert = true; }
                using var r = c.ExecuteQuery("select * from " + nomTable + " where 1<2 " + (apresWhere ?? ""));
                return ResultatGen(r);
            }
            finally
            {
                if (estOuvert) c?.Close();
            }
        }
    }
}
