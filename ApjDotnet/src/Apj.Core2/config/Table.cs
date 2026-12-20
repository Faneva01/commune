using bean;
using utilitaire;

namespace config
{
    /// <summary>
    /// Équivalent de <c>config.Table</c> : nom d'une table de l'application (vue <c>matable</c>),
    /// utilisé pour lister les tables sur lesquelles poser des restrictions.
    /// </summary>
    public class Table : ClassMAPTable
    {
        public string Table_name { get; set; }

        public Table()
        {
            SetNomTable("table");
        }

        public Table(string table_name)
        {
            SetNomTable("table");
            Table_name = table_name;
        }

        public override string GetTuppleID() => null;

        public override string GetAttributIDName() => null;

        /// <summary>Tables qui n'ont encore aucune restriction pour le rôle.</summary>
        public Table[] GetListeTable(string idrole)
        {
            // NOTE portage : valeur échappée (Utilitaire.ReplaceChar) avant concaténation.
            // Requête Java conservée telle quelle : elle lit r.nomtable alors que la colonne de restriction
            // s'appelle tablename (utilisée par la surcharge à deux paramètres) — à vérifier sur votre schéma.
            var sql = "SELECT * FROM matable where 1<2 and  table_name not in(select r.nomtable from restriction r where r.idrole='" +
                      Utilitaire.ReplaceChar(idrole) + "')";
            Console.Write(sql);
            return Lire(sql);
        }

        /// <summary>Tables qui n'ont encore aucune restriction pour le rôle et la direction.</summary>
        public Table[] GetListeTable(string idrole, string iddirection)
        {
            // NOTE portage : le Java oubliait l'apostrophe fermante après la direction ("...='DIR)"),
            // ce qui rendait la requête invalide ; corrigé en "...='DIR')" (même forme que modules.GestionRole).
            var sql = "SELECT * FROM matable where 1<2 and  table_name not in(select r.tablename from restriction r where r.idrole='" +
                      Utilitaire.ReplaceChar(idrole) + "' and r.iddirection='" + Utilitaire.ReplaceChar(iddirection) + "')";
            return Lire(sql);
        }

        /// <summary>Exécute la requête et lit la 1ʳᵉ colonne comme nom de table.</summary>
        internal static Table[] Lire(string sql)
        {
            ApjConnection c = new UtilDB().GetConn();
            try
            {
                var liste = new List<Table>();
                using (var rs = c.ExecuteQuery(sql))
                {
                    while (rs.Read())
                    {
                        var t = new Table();
                        t.Table_name = rs.IsDBNull(0) ? null : Convert.ToString(rs.GetValue(0));
                        liste.Add(t);
                    }
                }
                return liste.ToArray();
            }
            finally
            {
                c?.Close();
            }
        }
    }
}
