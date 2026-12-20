using System.Collections;

namespace reporting
{
    /// <summary>
    /// Équivalent de <c>reporting.ReportingUtils</c> : remplit un modèle de rapport puis l'exporte
    /// (PDF, DOCX, XLSX, ODT, PPT) dans un flux. Le remplissage et l'export sont délégués au
    /// <see cref="IMoteurRapport"/> enregistré dans <see cref="Moteur"/> (JasperReports en Java).
    /// </summary>
    public class ReportingUtils
    {
        /// <summary>Équivalent de <c>reporting.ReportingUtils$ReportType</c> (même ordre).</summary>
        public enum ReportType
        {
            PDF,
            DOCX,
            XLSX,
            ODT,
            PPT,
            XLS
        }

        private static IMoteurRapport moteur;

        /// <summary>Moteur de rapport de l'application. Lève une exception claire s'il n'a pas été configuré.</summary>
        public static IMoteurRapport Moteur
        {
            get => moteur ?? throw new InvalidOperationException(
                "Aucun moteur de rapport configure : JasperReports n'existe pas en .NET. " +
                "Affectez reporting.ReportingUtils.Moteur (implementation de reporting.IMoteurRapport) au demarrage.");
            set => moteur = value;
        }

        private RapportRempli jasperPrint;

        public ReportingUtils()
        {
            jasperPrint = null;
        }

        public void PDF(string cheminModele, IList donnees, IDictionary<string, object> parametres, Stream sortie)
        {
            jasperPrint = FillReport(cheminModele, donnees, parametres);
            ExportReport(jasperPrint, ReportType.PDF, sortie);
        }

        public void DOCX(string cheminModele, IList donnees, IDictionary<string, object> parametres, Stream sortie)
        {
            jasperPrint = FillReport(cheminModele, donnees, parametres);
            ExportReport(jasperPrint, ReportType.DOCX, sortie);
        }

        public void XLSX(string cheminModele, IList donnees, IDictionary<string, object> parametres, Stream sortie)
        {
            jasperPrint = FillReport(cheminModele, donnees, parametres);
            ExportReport(jasperPrint, ReportType.XLSX, sortie);
        }

        public void ODT(string cheminModele, IList donnees, IDictionary<string, object> parametres, Stream sortie)
        {
            jasperPrint = FillReport(cheminModele, donnees, parametres);
            ExportReport(jasperPrint, ReportType.ODT, sortie);
        }

        public void PPT(string cheminModele, IList donnees, IDictionary<string, object> parametres, Stream sortie)
        {
            jasperPrint = FillReport(cheminModele, donnees, parametres);
            ExportReport(jasperPrint, ReportType.PPT, sortie);
        }

        public void Export(string cheminModele, IList donnees, IDictionary<string, object> parametres, Stream sortie, ReportType type)
        {
            jasperPrint = FillReport(cheminModele, donnees, parametres);
            ExportReport(jasperPrint, type, sortie);
        }

        /// <summary>Export PDF à partir de la page <paramref name="pageDebut"/>.</summary>
        public void Export(string cheminModele, IList donnees, IDictionary<string, object> parametres, Stream sortie, int pageDebut)
        {
            jasperPrint = FillReport(cheminModele, donnees, parametres);
            ExportReportSpecPageStart(jasperPrint, sortie, pageDebut);
        }

        /// <summary>Liste null ou vide ⇒ source vide (JREmptyDataSource), sinon une ligne par objet.</summary>
        public RapportRempli FillReport(string cheminModele, IList donnees, IDictionary<string, object> parametres)
        {
            if (donnees == null || donnees.Count == 0) return Moteur.Remplir(cheminModele, null, parametres);
            return Moteur.Remplir(cheminModele, donnees, parametres);
        }

        public void ExportReport(RapportRempli rapport, ReportType type, Stream sortie)
        {
            // NOTE portage : en Java, le type XLS n'a pas d'exporteur dans ce switch (NullPointerException).
            if (type == ReportType.XLS)
                throw new NotSupportedException("Export XLS non gere par ReportingUtils.exportReport (utilisez XLSX)");
            Moteur.Exporter(rapport, type, sortie);
        }

        /// <summary>Export PDF en commençant à la page <paramref name="pageDebut"/>.</summary>
        public void ExportReportSpecPageStart(RapportRempli rapport, Stream sortie, int pageDebut)
        {
            Moteur.Exporter(rapport, ReportType.PDF, sortie, pageDebut);
        }

        public RapportRempli GetJasperPrint() => jasperPrint;
    }
}
