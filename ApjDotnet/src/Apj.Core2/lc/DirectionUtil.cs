using System.Data.Common;
using System.Globalization;
using bean;

namespace lc
{
    /// <summary>
    /// Équivalent de <c>lc.DirectionUtil</c> : lecteur « ancienne API » (<c>GenUtil</c>) de la table direction.
    /// Les colonnes sont lues par position : idDir, libelledir, descdir, idDirecteur, abbrevDir.
    /// </summary>
    public class DirectionUtil : GenUtil
    {
        public DirectionUtil() : base("direction", "lc.Direction") { }

        public override object[] ResultatGen(DbDataReader rs)
        {
            try
            {
                var liste = new List<Direction>();
                while (rs.Read())
                {
                    liste.Add(new Direction(Texte(rs, 0), Texte(rs, 1), Texte(rs, 2),
                        rs.IsDBNull(3) ? 0 : Convert.ToDouble(rs.GetValue(3), CultureInfo.InvariantCulture), Texte(rs, 4)));
                }
                return liste.ToArray();
            }
            catch (Exception e)
            {
                Console.WriteLine("Recherche Direction" + e.Message);
                return null;
            }
            finally
            {
                try { rs?.Close(); }
                catch (DbException e) { Console.WriteLine("Erreur Fermeture SQL Direction" + e.Message); }
            }
        }

        public override object[] ResultatLimit(int nombre, DbDataReader rs) =>
            throw new NotSupportedException("Method resultatLimit() not yet implemented.");

        private static string Texte(DbDataReader rs, int i) =>
            rs.IsDBNull(i) ? null : Convert.ToString(rs.GetValue(i), CultureInfo.InvariantCulture);
    }
}
