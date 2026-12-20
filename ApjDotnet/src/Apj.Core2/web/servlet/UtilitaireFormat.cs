using utilitaire;

namespace web.servlet
{
    /// <summary>
    /// Équivalent de <c>web.servlet.UtilitaireFormat</c> : fragments HTML d'en-tête (logo + titre)
    /// et de bas de page (« Arrêté le nombre à … ») des exports PDF de <see cref="ServletDownload"/>.
    /// </summary>
    public class UtilitaireFormat
    {
        /// <param name="titre">titre affiché en &lt;h3&gt;</param>
        /// <param name="cheminLogo">attribut src de l'image</param>
        /// <param name="largeur">largeur du logo (et max-width du bloc)</param>
        /// <param name="hauteur">hauteur du logo</param>
        public static string GenerateEntete(string titre, string cheminLogo, string largeur, string hauteur)
        {
            string s = "<html><head><title></title><style>td{ font-size: 10%;}</style></head><body>";
            s = s + "<div align='center' style='max-width:" + largeur + ";float:left'>";
            s = s + "<img width='" + largeur + "' height='" + hauteur + "' src='" + cheminLogo + "'/>";
            s = s + "</div>";
            s = s + "<div align='right' style='margin-left:120px;float:left'>";
            s = s + "<br/>";
            s = s + "</div>";
            s = s + "<div align='center'>";
            s = s + "<h3><b>" + Utilitaire.ChampNull(titre) + "</b></h3>";
            s = s + "</div>";
            s = s + "<br/>";
            return s;
        }

        /// <summary>Logo en 50px × 50px.</summary>
        public static string GenerateEntete(string titre, string cheminLogo) => GenerateEntete(titre, cheminLogo, "50px", "50px");

        /// <summary>Bas de page : nombre de lignes, et somme en lettres si elle est positive.</summary>
        public static string GenerateBasPage(int nombre, double somme)
        {
            // NOTE portage : en Java les accents étaient corrompus à la compilation (« Arrï¿½tï¿½ ») ; texte rétabli.
            string s = "<div align='left'><h5>Arrêté le nombre à " + Utilitaire.FormaterSansVirgule(nombre) + "</h5>";
            if (somme > 0)
            {
                // NOTE portage : comme en Java, le <div> n'est refermé que dans cette branche.
                s = s + "<h5>Arrêté le présent état à la somme de " + ChiffreLettre.ConvertRealToString(somme) + " Ariary</h5></div>";
            }
            return s;
        }
    }
}
