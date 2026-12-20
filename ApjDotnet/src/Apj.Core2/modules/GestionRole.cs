using bean;
using config;
using Microsoft.AspNetCore.Http;
using utilisateur;
using utilitaire;

namespace modules
{
    /// <summary>
    /// Équivalent de <c>modules.GestionRole</c> : gestion des restrictions (table <c>restriction</c>)
    /// par rôle, action, table et direction.
    /// </summary>
    public class GestionRole
    {
        public GestionRole() { }

        /// <summary>
        /// 1 si une restriction existe pour (action, table, direction), 0 sinon.
        /// Le 1er paramètre (utilisateur) n'est pas utilisé par le code Java.
        /// </summary>
        public int TestRestriction(string user, string idaction, string tablename, string iddirection, ApjConnection c)
        {
            var crt = new Restriction();
            crt.Tablename = tablename;
            // NOTE portage : valeurs échappées (Utilitaire.ReplaceChar) avant concaténation.
            var apresWhere = " AND idaction='" + Utilitaire.ReplaceChar(idaction) + "' and IDDIRECTION='" +
                             Utilitaire.ReplaceChar(iddirection) + "'";
            var res = (Restriction[])CGenUtil.Rechercher(crt, null, null, c, apresWhere);
            if (res != null && res.Length != 0) return 1;
            return 0;
        }

        /// <summary>Noms de toutes les tables de la vue <c>matable</c>.</summary>
        public string[] GetAllTAble(ApjConnection c)
        {
            var liste = new List<string>();
            using (var rs = c.ExecuteQuery("SELECT table_name FROM matable"))
            {
                while (rs.Read()) liste.Add(rs.IsDBNull(0) ? null : Convert.ToString(rs.GetValue(0)));
            }
            return liste.ToArray();
        }

        /// <summary>Ajoute une restriction (idrole, idaction) sur chaque table ; historique au nom de l'utilisateur "1060" (codé en dur dans le Java).</summary>
        public void Ajoutrestriction(string[] tables, string idrole, string idaction, ApjConnection c)
        {
            try
            {
                for (int i = 0; i < tables.Length; i++)
                {
                    var r = new Restriction(idrole, idaction, tables[i]);
                    r.ConstruirePK(c);
                    r.InsertToTableWithHisto("1060", c);
                }
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e);
                throw;
            }
        }

        /// <summary>Idem, avec une direction.</summary>
        public void Ajoutrestriction(string[] tables, string idrole, string idaction, string iddirection, ApjConnection c)
        {
            try
            {
                for (int i = 0; i < tables.Length; i++)
                {
                    var r = new Restriction(idrole, idaction, tables[i], null, null, iddirection);
                    r.ConstruirePK(c);
                    r.InsertToTableWithHisto("1060", c);
                }
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e);
                throw;
            }
        }

        /// <summary>Vide dans le Java : ne fait rien.</summary>
        public void ModifRestriction(string[] tables, string idrole, string idaction, string iddirection, string a,
            string b, HttpRequest request, ApjConnection c)
        {
        }

        /// <summary>
        /// Supprime la restriction <paramref name="id"/> puis, si <paramref name="idaction"/> est renseignée,
        /// recrée une restriction (idrole, idaction, tablename). Comme en Java, ces écritures ouvrent leur
        /// propre connexion (la connexion <paramref name="c"/> n'est pas utilisée).
        /// </summary>
        public void UpdateRestriction(string tablename, string id, string idrole, string idaction, HttpRequest request, ApjConnection c)
        {
            try
            {
                var r = new Restriction();
                r.Id = id;
                r.DeleteToTable((ApjConnection)null);
                if (idaction != null)
                {
                    r = new Restriction(idrole, idaction, tablename);
                    r.InsertToTableWithHisto("UPDATE RESTRICTION");
                }
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e);
                throw;
            }
        }

        /// <summary>Tables sans restriction pour le rôle et la direction.</summary>
        public Table[] GetListeTable(string idrole, string iddirection)
        {
            // NOTE portage : valeurs échappées (Utilitaire.ReplaceChar) avant concaténation.
            var sql = "SELECT * FROM matable where 1<2 and  table_name not in(select r.tablename from restriction r where r.idrole='" +
                      Utilitaire.ReplaceChar(idrole) + "' and r.iddirection='" + Utilitaire.ReplaceChar(iddirection) + "')";
            return Table.Lire(sql);
        }
    }
}
