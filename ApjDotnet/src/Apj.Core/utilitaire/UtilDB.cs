using System.Data.Common;
using Oracle.ManagedDataAccess.Client;

namespace utilitaire
{
    /// <summary>
    /// Équivalent de <c>utilitaire.UtilDB</c> : <c>new UtilDB().GetConn()</c> ouvre une connexion
    /// à partir de <c>apj.properties</c>.
    /// <para>Clés reconnues :</para>
    /// <list type="bullet">
    /// <item><c>apj.connection.string</c> : chaîne ADO.NET complète (prioritaire) ;</item>
    /// <item><c>apj.connection.url</c> (URL JDBC Oracle, convertie), <c>apj.connection.user</c>, <c>apj.connection.password</c>.</item>
    /// </list>
    /// </summary>
    public class UtilDB
    {
        /// <summary>Fabrique ADO.NET utilisée (Oracle par défaut). Remplaçable pour les tests.</summary>
        public static DbProviderFactory Fabrique { get; set; } = OracleClientFactory.Instance;

        /// <summary>Dialecte SQL utilisé par tout le framework.</summary>
        public static Dialecte Dialecte { get; set; } = new DialecteOracle();

        /// <summary>Chaîne de connexion explicite ; si null, elle est construite depuis apj.properties.</summary>
        public static string ChaineConnexion { get; set; }

        public UtilDB() { }

        public ApjConnection GetConn()
        {
            var cnx = Fabrique.CreateConnection() ?? throw new InvalidOperationException("Fabrique ADO.NET invalide");
            cnx.ConnectionString = ChaineConnexion ?? ConstruireChaine(PropertiesLoader.GetInstance());
            cnx.Open();
            var c = new ApjConnection(cnx, Dialecte);
            foreach (var sql in Dialecte.InitialisationSession()) c.ExecuteUpdate(sql);
            return c;
        }

        /// <summary>Variante de compatibilité : APJ Java a aussi <c>GetConn(user, pwd)</c>.</summary>
        public ApjConnection GetConn(string utilisateur, string motDePasse)
        {
            var b = new DbConnectionStringBuilder { ConnectionString = ConstruireChaine(PropertiesLoader.GetInstance()) };
            b["User Id"] = utilisateur;
            b["Password"] = motDePasse;
            var ancienne = ChaineConnexion;
            try
            {
                ChaineConnexion = b.ConnectionString;
                return GetConn();
            }
            finally { ChaineConnexion = ancienne; }
        }

        public static string ConstruireChaine(PropertiesLoader p)
        {
            var directe = p.GetProperty("apj.connection.string");
            if (!string.IsNullOrWhiteSpace(directe)) return directe;

            var url = p.GetProperty("apj.connection.url")
                ?? throw new InvalidOperationException("apj.properties : clé apj.connection.url ou apj.connection.string manquante");
            return "Data Source=" + JdbcVersDataSource(url) +
                   ";User Id=" + p.GetProperty("apj.connection.user") +
                   ";Password=" + p.GetProperty("apj.connection.password") + ";";
        }

        /// <summary>
        /// Convertit une URL JDBC Oracle en Data Source ODP.NET :
        /// <c>jdbc:oracle:thin:@//hote:1521/SERVICE</c> → <c>//hote:1521/SERVICE</c> ;
        /// <c>jdbc:oracle:thin:@hote:1521:SID</c> → descripteur avec SID.
        /// </summary>
        public static string JdbcVersDataSource(string url)
        {
            var s = url.Trim();
            int arobase = s.IndexOf('@');
            if (s.StartsWith("jdbc:", StringComparison.OrdinalIgnoreCase) && arobase >= 0) s = s.Substring(arobase + 1);
            if (s.StartsWith("//") || s.StartsWith("(")) return s;
            var morceaux = s.Split(':');
            if (morceaux.Length == 3)
            {
                return "(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=" + morceaux[0] + ")(PORT=" + morceaux[1] +
                       "))(CONNECT_DATA=(SID=" + morceaux[2] + ")))";
            }
            return s;
        }
    }
}
