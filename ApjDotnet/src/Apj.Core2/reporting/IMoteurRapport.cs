using System.Collections;

namespace reporting
{
    /// <summary>
    /// Abstraction qui remplace JasperReports (absent en .NET). APJ Java appelle
    /// <c>JasperFillManager.fillReport(modele, parametres, source)</c> puis un exporteur (PDF, DOCX, XLSX…).
    /// Un projet branche ici son moteur (RDLC, FastReport, QuestPDF, gabarits HTML + convertisseur…) via
    /// <c>ReportingUtils.Moteur = new MonMoteur();</c> au démarrage.
    /// </summary>
    public interface IMoteurRapport
    {
        /// <summary>
        /// Équivalent de <c>JasperFillManager.fillReport</c>. <paramref name="donnees"/> null ou vide
        /// = source vide (JREmptyDataSource) ; sinon une ligne par objet (JRBeanCollectionDataSource).
        /// </summary>
        RapportRempli Remplir(string cheminModele, IList donnees, IDictionary<string, object> parametres);

        /// <summary>
        /// Écrit le rapport dans le flux au format demandé, à partir de la page <paramref name="pageDebut"/>
        /// (0 = toutes les pages ; équivalent de <c>SimplePdfReportConfiguration.setStartPageIndex</c>).
        /// </summary>
        void Exporter(RapportRempli rapport, ReportingUtils.ReportType type, Stream sortie, int pageDebut = 0);
    }

    /// <summary>
    /// Équivalent de <c>net.sf.jasperreports.engine.JasperPrint</c> : un rapport rempli, prêt à exporter.
    /// Les pages sont des objets propres au moteur ; <see cref="AddPage"/> permet la fusion
    /// (<c>UtilitaireImpression.MultipageLink</c>).
    /// </summary>
    public class RapportRempli
    {
        private readonly List<object> pages = new();

        public RapportRempli() { }

        public RapportRempli(string nom, IEnumerable<object> pages)
        {
            Nom = nom;
            if (pages != null) this.pages.AddRange(pages);
        }

        /// <summary>Nom du rapport (nom du modèle).</summary>
        public string Nom { get; set; }

        /// <summary>Données propres au moteur (document intermédiaire, contexte…).</summary>
        public object Contenu { get; set; }

        public IList<object> GetPages() => pages;

        public void AddPage(object page) => pages.Add(page);
    }
}
