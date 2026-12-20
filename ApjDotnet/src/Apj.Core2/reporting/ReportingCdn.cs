using configuration;

namespace reporting
{
    /// <summary>
    /// Équivalent de <c>reporting.ReportingCdn</c> : rangement des rapports générés sur le « serveur de fichiers »
    /// (dossier CDN). Racine = clé <c>cdnPDF</c> d'apj.properties, puis un sous-dossier par fonctionnalité
    /// (<c>cdnTresorerie</c>, <c>cdnDN</c>, <c>cdnPaie</c>, <c>cdnRecette</c>, "/" par défaut).
    /// </summary>
    public class ReportingCdn
    {
        /// <summary>Équivalent de <c>reporting.ReportingCdn$Fonctionnalite</c>.</summary>
        public enum Fonctionnalite
        {
            TRESORERIE,
            DN,
            PAIE,
            RECETTE,
            DEFAUT
        }

        internal static Dictionary<string, string> prop = CynthiaConf.Load();
        internal static string chemin = CynthiaConf.GetProperty("cdnPDF");

        /// <summary>.pdf, .xlsx ou .xls ; null pour les autres types (comme en Java).</summary>
        public static string GetExtension(ReportingUtils.ReportType type) => type switch
        {
            ReportingUtils.ReportType.PDF => ".pdf",
            ReportingUtils.ReportType.XLSX => ".xlsx",
            ReportingUtils.ReportType.XLS => ".xls",
            _ => null
        };

        /// <summary>Sous-dossier CDN de la fonctionnalité.</summary>
        public static string CheminFonct(Fonctionnalite f)
        {
            var p = CynthiaConf.Load();
            string Lire(string cle) => p.TryGetValue(cle, out var v) ? v : null;
            return f switch
            {
                Fonctionnalite.TRESORERIE => Lire("cdnTresorerie"),
                Fonctionnalite.DN => Lire("cdnDN"),
                Fonctionnalite.PAIE => Lire("cdnPaie"),
                Fonctionnalite.RECETTE => Lire("cdnRecette"),
                Fonctionnalite.DEFAUT => "/",
                _ => null
            };
        }

        /// <summary>cdnPDF + sous-dossier + "/".</summary>
        public static string CheminReport(Fonctionnalite f) => chemin + CheminFonct(f) + "/";

        public static FileInfo GetFile(string nom, Fonctionnalite f) => new FileInfo(CheminReport(f) + "/" + nom);

        private static void ExportFileServeurXLS(RapportRempli jp, Fonctionnalite f, string nom)
        {
            var dossier = CheminFonct(f);
            using var sortie = new FileStream(chemin + dossier + "/" + nom + ".xlsx", FileMode.Create, FileAccess.Write);
            new ReportingUtils().ExportReport(jp, ReportingUtils.ReportType.XLSX, sortie);
        }

        private static void ExportFileServeurPDF(RapportRempli jp, Fonctionnalite f, string nom)
        {
            var dossier = CheminFonct(f);
            using var sortie = new FileStream(chemin + dossier + "/" + nom + ".pdf", FileMode.Create, FileAccess.Write);
            // JasperExportManager.exportReportToPdfStream
            ReportingUtils.Moteur.Exporter(jp, ReportingUtils.ReportType.PDF, sortie);
        }

        /// <summary>Écrit le rapport sur le CDN : PDF ou XLSX ; les autres types sont ignorés (comme en Java).</summary>
        public static void ExportFile(RapportRempli jp, Fonctionnalite f, string nom, ReportingUtils.ReportType type)
        {
            switch (type)
            {
                case ReportingUtils.ReportType.XLSX:
                    ExportFileServeurXLS(jp, f, nom);
                    break;
                case ReportingUtils.ReportType.PDF:
                    ExportFileServeurPDF(jp, f, nom);
                    break;
            }
        }

        public static void ExportFile(RapportRempli jp, Fonctionnalite f, string nom) =>
            ExportFile(jp, f, nom, ReportingUtils.ReportType.PDF);

        public static void ExportFileXLS(RapportRempli jp, Fonctionnalite f, string nom) =>
            ExportFile(jp, f, nom, ReportingUtils.ReportType.XLSX);

        public static bool CheckExistingFile(Fonctionnalite f, string nom) => GetFile(nom, f).Exists;

        /// <summary>Supprime le fichier s'il existe, puis sa trace dans SERVEUR_PDF_CNAPS.</summary>
        public static void DeleteFiles(FileInfo fichier, string idObjet)
        {
            if (fichier.Exists)
            {
                fichier.Delete();
                UtilitaireServeurPDF.DeleteFromServeur(idObjet);
            }
        }
    }
}
