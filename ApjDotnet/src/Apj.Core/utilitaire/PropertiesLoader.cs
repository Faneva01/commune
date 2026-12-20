using System.Text;

namespace utilitaire
{
    /// <summary>
    /// Équivalent de <c>utilitaire.PropertiesLoader</c> : lit le fichier <c>apj.properties</c>
    /// (format Java .properties : <c>cle=valeur</c>, commentaires # ou !).
    /// Ordre de recherche : variable d'environnement <c>APJ_PROPERTIES</c>, dossier de l'application,
    /// dossier courant.
    /// </summary>
    public sealed class PropertiesLoader
    {
        private static PropertiesLoader instance;
        private static readonly object verrou = new object();

        public const string NomFichier = "apj.properties";

        private readonly Dictionary<string, string> properties;

        private PropertiesLoader(Dictionary<string, string> properties)
        {
            this.properties = properties;
        }

        public static PropertiesLoader GetInstance()
        {
            if (instance == null)
            {
                lock (verrou)
                {
                    if (instance == null) instance = new PropertiesLoader(Charger(TrouverFichier()));
                }
            }
            return instance;
        }

        /// <summary>Remplace la configuration (tests, configuration par code).</summary>
        public static void Initialiser(IDictionary<string, string> valeurs)
        {
            lock (verrou)
            {
                instance = new PropertiesLoader(new Dictionary<string, string>(valeurs, StringComparer.OrdinalIgnoreCase));
            }
        }

        public Dictionary<string, string> GetProperties() => properties;

        public string GetProperty(string cle) => properties.TryGetValue(cle, out var v) ? v : null;

        public string GetProperty(string cle, string defaut) => GetProperty(cle) ?? defaut;

        private static string TrouverFichier()
        {
            var env = Environment.GetEnvironmentVariable("APJ_PROPERTIES");
            if (!string.IsNullOrEmpty(env) && File.Exists(env)) return env;
            foreach (var dossier in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
            {
                var chemin = Path.Combine(dossier, NomFichier);
                if (File.Exists(chemin)) return chemin;
            }
            return null;
        }

        /// <summary>Lit un fichier .properties (sous-ensemble suffisant du format Java).</summary>
        public static Dictionary<string, string> Charger(string chemin)
        {
            var resultat = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (chemin == null || !File.Exists(chemin)) return resultat;
            foreach (var brute in File.ReadAllLines(chemin, Encoding.UTF8))
            {
                var ligne = brute.Trim();
                if (ligne.Length == 0 || ligne.StartsWith("#") || ligne.StartsWith("!")) continue;
                int i = ligne.IndexOfAny(new[] { '=', ':' });
                if (i < 0) { resultat[ligne] = ""; continue; }
                resultat[ligne.Substring(0, i).Trim()] = ligne.Substring(i + 1).Trim();
            }
            return resultat;
        }
    }
}
