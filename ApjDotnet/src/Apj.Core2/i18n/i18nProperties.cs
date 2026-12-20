using System.Globalization;
using System.Reflection;
using System.Resources;

namespace i18n
{
    /// <summary>
    /// Équivalent de <c>i18n.i18nProperties</c> : porte une langue et un jeu de traductions.
    /// <c>ResourceBundle</c> devient <see cref="ResourceManager"/> (fichiers .resx de l'application) ;
    /// la langue (<see cref="CultureInfo"/>) se passe à <c>GetString(cle, GetLocale())</c>.
    /// </summary>
    public class i18nProperties
    {
#pragma warning disable CS0649 // fidèle au Java : setLocale ne fait rien, locale reste null
        private CultureInfo locale;
#pragma warning restore CS0649
        private ResourceManager resourceBundle;

        public i18nProperties() { }

        public CultureInfo GetLocale() => locale;

        /// <summary>Comme en Java, cette méthode ne fait rien (la langue n'est jamais affectée).</summary>
        public void SetLocale(string langue) { }

        public ResourceManager GetResourceBundle() => resourceBundle;

        /// <summary>Charge les ressources <paramref name="nom"/> (nom de base .resx) de l'application en cours.</summary>
        public void SetResourceBundle(string nom)
        {
            var assemblage = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
            resourceBundle = new ResourceManager(nom, assemblage);
        }
    }
}
