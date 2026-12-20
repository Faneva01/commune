using System.Collections;
using reporting;

namespace web.servlet.etat
{
    /// <summary>
    /// Équivalent de <c>web.servlet.etat.Reporting</c> : description d'une impression à réaliser
    /// (modèle, données, paramètres, format, mode), consommée par
    /// <c>web.mg.cnaps.servlet.etat.UtilitaireImpression.ImprimerFichier</c>.
    /// </summary>
    public class Reporting
    {
        /// <summary>Équivalent de <c>web.servlet.etat.Reporting$TypeImpression</c>.</summary>
        public enum TypeImpression
        {
            SERVEUR,
            SIMPLE,
            DEFAUT,
            MULTIPLE,
            MULTIPLESERVEUR
        }

        public string NomJasper { get; set; }
        public ReportingCdn.Fonctionnalite Fonctionnalite { get; set; }
        public string ReportPath { get; set; }
        public IDictionary<string, object> Param { get; set; }
        public IList DataSource { get; set; }
        public ReportingUtils.ReportType ReportType { get; set; }
        public string IdFiltre { get; set; }
        /// <summary>Rapport déjà rempli (JasperPrint).</summary>
        public RapportRempli Jp { get; set; }
        public string FileName { get; set; }
        public TypeImpression? TypeImpressionChoisi { get; set; }

        public Reporting() { }

        public Reporting(string nomJasper, ReportingCdn.Fonctionnalite fonctionnalite, string reportPath,
            IDictionary<string, object> param, IList dataSource, ReportingUtils.ReportType reportType, string idFiltre,
            RapportRempli jp, string fileName)
        {
            NomJasper = nomJasper;
            Fonctionnalite = fonctionnalite;
            ReportPath = reportPath;
            Param = param;
            DataSource = dataSource;
            ReportType = reportType;
            IdFiltre = idFiltre;
            Jp = jp;
            FileName = fileName;
        }

        public void SetParametreJasper(string nomJasper, string fileName, IList dataSource,
            IDictionary<string, object> param, ReportingUtils.ReportType reportType, string idFiltre)
        {
            NomJasper = nomJasper;
            FileName = fileName;
            DataSource = dataSource;
            Param = param;
            ReportType = reportType;
            IdFiltre = idFiltre;
        }

        // NOTE portage : la propriété ne peut pas s'appeler TypeImpression (nom de l'enum imbriqué) ;
        // les accesseurs Java sont conservés sous forme de méthodes.
        public TypeImpression? GetTypeImpression() => TypeImpressionChoisi;
        public void SetTypeImpression(TypeImpression valeur) => TypeImpressionChoisi = valeur;
    }
}
