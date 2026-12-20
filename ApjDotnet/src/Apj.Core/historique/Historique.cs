using bean;
using utilitaire;

namespace historique
{
    /// <summary>
    /// Équivalent de <c>historique.MapHistorique</c> : une ligne de la table HISTORIQUE par écriture
    /// « WithHisto » (« Insertion par 12 », « Validation par 12 »…).
    /// </summary>
    public class MapHistorique : ClassMAPTable
    {
        public string IdHistorique { get; set; }
        public DateTime? DateHistorique { get; set; }
        public string Heure { get; set; }
        public string Objet { get; set; }
        public string Action { get; set; }
        public string IdUtilisateur { get; set; }
        public string RefObjet { get; set; }

        public MapHistorique()
        {
            SetNomTable("historique");
        }

        /// <summary>(objet, action, idUtilisateur, refObjet) : date et heure courantes.</summary>
        public MapHistorique(string objet, string action, string idUtilisateur, string refObjet) : this()
        {
            PreparePk("EX", "getSeqHistorique");
            Objet = objet;
            Action = action;
            IdUtilisateur = idUtilisateur;
            RefObjet = refObjet;
            DateHistorique = DateTime.Today;
            Heure = Utilitaire.HeureCourante();
        }

        public override string GetAttributIDName() => "idHistorique";
        public override string GetTuppleID() => IdHistorique;

        public override void ConstruirePK(ApjConnection c)
        {
            PreparePk("EX", "getSeqHistorique");
            IdHistorique = MakePK(c);
        }
    }

    /// <summary>Équivalent de <c>historique.MapRoles</c> (table roles).</summary>
    public class MapRoles : ClassMAPTable
    {
        public string Idrole { get; set; }
        public string Descrole { get; set; }
        public int Rang { get; set; }

        public MapRoles() { SetNomTable("roles"); }

        public override string GetAttributIDName() => "idrole";
        public override string GetTuppleID() => Idrole;
    }

    /// <summary>
    /// Équivalent de <c>historique.MapUtilisateur</c> : l'utilisateur connecté (table utilisateur).
    /// <c>refuser</c> est un entier (cas particulier du framework).
    /// </summary>
    public class MapUtilisateur : ClassMAPTable
    {
        public int Refuser { get; set; }
        public string Loginuser { get; set; }
        public string Pwduser { get; set; }
        public string Idrole { get; set; }
        public string Nomuser { get; set; }
        public string Adruser { get; set; }
        public string Teluser { get; set; }
        public int Rang { get; set; }

        public MapUtilisateur() { SetNomTable("utilisateur"); }

        public MapUtilisateur(int refuser, string loginuser, string pwduser, string nomuser, string adruser,
            string teluser, string idrole) : this()
        {
            Refuser = refuser; Loginuser = loginuser; Pwduser = pwduser; Nomuser = nomuser;
            Adruser = adruser; Teluser = teluser; Idrole = idrole;
        }

        public MapUtilisateur(string loginuser, string pwduser) : this()
        {
            Loginuser = loginuser; Pwduser = pwduser;
        }

        public override string GetAttributIDName() => "refuser";

        /// <summary>Le refuser en texte : c'est la valeur passée comme <c>u</c> aux méthodes métier.</summary>
        public override string GetTuppleID() => Refuser.ToString();

        public override string[] GetMotCles() => new[] { "loginuser", "nomuser" };

        public virtual bool IsSuperUser() => string.Equals(Idrole, "admin", StringComparison.OrdinalIgnoreCase);

        public override void ConstruirePK(ApjConnection c)
        {
            PreparePk("", "getSeqUtilisateur");
            Refuser = Utilitaire.GetMaxSeq("getSeqUtilisateur", c);
        }
    }

    /// <summary>Équivalent de <c>historique.MapUtilisateurServiceDirection</c> : utilisateur + service + direction.</summary>
    public class MapUtilisateurServiceDirection : MapUtilisateur
    {
        public string Service { get; set; }
        public string Direction { get; set; }

        public MapUtilisateurServiceDirection() { SetNomTable("utilisateurrole"); }

        public MapUtilisateurServiceDirection(int refuser, string loginuser, string pwduser, string nomuser,
            string adruser, string teluser, string idrole, string service, string direction)
            : base(refuser, loginuser, pwduser, nomuser, adruser, teluser, idrole)
        {
            SetNomTable("utilisateurrole");
            Service = service;
            Direction = direction;
        }
    }
}
