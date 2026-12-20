using utilitaire;

namespace configuration
{
    /// <summary>
    /// Équivalent de <c>configuration.CynthiaConf</c> : charge une seule fois <c>apj.properties</c>
    /// (chemins CDN : cdnPDF, cdnQrCode, cdnPaie…). En Java le fichier est lu via le ClassLoader ;
    /// ici via <see cref="PropertiesLoader"/> (même fichier que la connexion).
    /// </summary>
    public class CynthiaConf
    {
        public static Dictionary<string, string> properties;

        public static Dictionary<string, string> Load()
        {
            if (properties == null || properties.Count == 0)
                properties = PropertiesLoader.GetInstance().GetProperties();
            return properties;
        }

        /// <summary>Raccourci : <c>CynthiaConf.load().getProperty(cle)</c> (null si absente).</summary>
        public static string GetProperty(string cle) => Load().TryGetValue(cle, out var v) ? v : null;
    }
}
