using bean;

namespace utilisateur
{
    /// <summary>
    /// Équivalent de <c>utilisateur.RestrictionLibelle</c> : vue <c>RESTRICTION_LIBELLE</c>, droits d'un rôle
    /// par table présentés en colonnes (ajout, modif, suppr, read).
    /// </summary>
    public class RestrictionLibelle : ClassMAPTable
    {
        public string Idrole { get; set; }
        public string Tablename { get; set; }
        public string Ajout { get; set; }
        public string Modif { get; set; }
        public string Suppr { get; set; }
        public string Read { get; set; }
        public string Idaction { get; set; }
        public string Iddirection { get; set; }

        public RestrictionLibelle(string idrole, string tablename, string ajout, string modif, string suppr,
            string read, string idaction, string iddirection)
        {
            Idrole = idrole;
            Tablename = tablename;
            Ajout = ajout;
            Modif = modif;
            Suppr = suppr;
            Read = read;
            Idaction = idaction;
            Iddirection = iddirection;
            SetNomTable("RESTRICTION_LIBELLE");
        }

        public RestrictionLibelle()
        {
            SetNomTable("RESTRICTION_LIBELLE");
        }

        public override string GetTuppleID() => Idrole;

        public override string GetAttributIDName() => "idrole";
    }
}
