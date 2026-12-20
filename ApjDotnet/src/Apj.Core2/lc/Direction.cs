using bean;
using utilitaire;

namespace lc
{
    /// <summary>Équivalent de <c>lc.Direction</c> : direction de l'organisation (table <c>direction</c>).</summary>
    public class Direction : ClassMAPTable
    {
        public string IdDir { get; set; }
        public string Libelledir { get; set; }
        public string Descdir { get; set; }
        public double IdDirecteur { get; set; }
        public string AbbrevDir { get; set; }

        public Direction()
        {
            SetNomTable("direction");
        }

        public Direction(string libelledir, string descdir, double idDirecteur, string abbrevDir)
        {
            Libelledir = libelledir;
            Descdir = descdir;
            IdDirecteur = idDirecteur;
            AbbrevDir = abbrevDir;
            SetNomTable("direction");
        }

        public Direction(string idDir, string libelledir, string descdir, double idDirecteur, string abbrevDir)
        {
            IdDir = idDir;
            Libelledir = libelledir;
            Descdir = descdir;
            IdDirecteur = idDirecteur;
            AbbrevDir = abbrevDir;
            SetNomTable("direction");
        }

        public override string GetAttributIDName() => "idDir";

        /// <summary><c>String.valueOf(idDir)</c> : "null" si vide.</summary>
        public override string GetTuppleID() => IdDir ?? "null";

        public override void ConstruirePK(ApjConnection c)
        {
            SetNomTable("direction");
            PreparePk("DIR", "getSeqDirection");
            IdDir = MakePK(c);
        }
    }
}
