using bean;
using utilitaire;

namespace utilisateur
{
    /// <summary>
    /// Équivalent de <c>utilisateur.Restriction</c> : interdiction d'une action sur une table pour un rôle
    /// (et éventuellement une direction). Table <c>restriction</c>.
    /// </summary>
    public class Restriction : ClassMAPTable
    {
        public string Id { get; set; }
        public string Idrole { get; set; }
        public string Idaction { get; set; }
        public string Tablename { get; set; }
        public string Autorisation { get; set; }
        public string Description { get; set; }
        public string Iddirection { get; set; }

        /// <summary>
        /// (idrole, idaction, tablename, inutilise, description, iddirection) : autorisation = "false".
        /// Le 4e paramètre n'est pas utilisé par le code Java.
        /// </summary>
        public Restriction(string idrole, string idaction, string tablename, string inutilise, string description, string iddirection)
        {
            Idrole = idrole;
            Idaction = idaction;
            Tablename = tablename;
            Autorisation = "false";
            Description = description;
            Iddirection = iddirection;
            SetNomTable("restriction");
        }

        /// <summary>(idrole, idaction, tablename) : autorisation = "false", description vide.</summary>
        public Restriction(string idrole, string idaction, string tablename)
        {
            SetNomTable("restriction");
            Idrole = idrole;
            Idaction = idaction;
            Tablename = tablename;
            Autorisation = "false";
            Description = "";
        }

        /// <summary>(idrole, idaction, tablename, iddirection) : autorisation = "non".</summary>
        public Restriction(string idrole, string idaction, string tablename, string iddirection)
        {
            SetNomTable("restriction");
            Idrole = idrole;
            Idaction = idaction;
            Tablename = tablename;
            Autorisation = "non";
            Iddirection = iddirection;
        }

        public Restriction()
        {
            SetNomTable("restriction");
        }

        public override string GetTuppleID() => Id;

        public override string GetAttributIDName() => "id";

        public override void ConstruirePK(ApjConnection c)
        {
            SetNomTable("restriction");
            PreparePk("RES", "getSeqRestriction");
            Id = MakePK(c);
        }
    }
}
