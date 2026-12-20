using System.Collections;
using Microsoft.AspNetCore.Http;
using reporting;
using Reporting = web.servlet.etat.Reporting;

namespace web.mg.cnaps.servlet.etat
{
    /// <summary>
    /// Équivalent de <c>web.mg.cnaps.servlet.etat.UtilitaireImpression</c> : envoi des rapports au navigateur
    /// (en pièce jointe), directement ou via le serveur de fichiers CDN (<see cref="ReportingCdn"/>).
    /// <para>NOTE portage : ASP.NET Core interdit les écritures synchrones dans la réponse ; les méthodes qui
    /// écrivent la réponse renvoient donc une <see cref="Task"/> à attendre (<c>await</c>). Les rapports sont
    /// produits en mémoire puis copiés dans <c>Response.Body</c>.</para>
    /// </summary>
    public class UtilitaireImpression
    {
        /// <summary>Envoie le fichier CDN "nom-idFiltre.ext" (en-tête Content-Disposition: attachment).</summary>
        public static async Task LoadFileFromServeur(HttpRequest request, HttpResponse response, string nom, string idFiltre,
            ReportingCdn.Fonctionnalite f, ReportingUtils.ReportType type)
        {
            var nomFichier = nom + "-" + idFiltre + ReportingCdn.GetExtension(type);
            var fichier = ReportingCdn.GetFile(nomFichier, f);
            response.Headers["Content-Disposition"] = "attachment;filename=" + nomFichier;
            await using (var entree = new FileStream(fichier.FullName, FileMode.Open, FileAccess.Read))
            {
                await entree.CopyToAsync(response.Body, 4096);
            }
            await response.Body.FlushAsync();
        }

        /// <summary>Génère le rapport dans <paramref name="dossier"/>/<paramref name="nom"/>.ext (dossier créé si besoin).</summary>
        /// <param name="inutilise">paramètre présent dans la signature Java mais jamais lu.</param>
        public static void GenererServeur(string dossier, string nom, IDictionary<string, object> param, IList donnees,
            string inutilise, ReportingUtils.ReportType type, string cheminModele)
        {
            var ru = new ReportingUtils();
            if (!Directory.Exists(dossier)) Directory.CreateDirectory(dossier);
            using var sortie = new FileStream(dossier + Path.DirectorySeparatorChar + nom + ReportingCdn.GetExtension(type),
                FileMode.Create, FileAccess.Write);
            ru.Export(cheminModele, donnees, param, sortie, type);
        }

        public static Task LoadFileFromServeur(HttpRequest request, HttpResponse response, string nom, string idFiltre,
            ReportingCdn.Fonctionnalite f) =>
            LoadFileFromServeur(request, response, nom, idFiltre, f, ReportingUtils.ReportType.PDF);

        /// <summary>Remplit le rapport, l'enregistre sur le CDN sous "nom-idFiltre", puis l'envoie au navigateur.</summary>
        public static Task ImprimerServeur(HttpRequest request, HttpResponse response, string nom,
            IDictionary<string, object> param, IList donnees, string idFiltre, ReportingUtils.ReportType type,
            string cheminModele, ReportingCdn.Fonctionnalite f)
        {
            var ru = new ReportingUtils();
            var nomComplet = nom + "-" + idFiltre;
            var jp = ru.FillReport(cheminModele, donnees, param);
            ReportingCdn.ExportFile(jp, f, nomComplet, type);
            response.Headers.Append("Content-disposition", "attachment; filename=" + nom + ReportingCdn.GetExtension(type));
            return LoadFileFromServeur(request, response, nom, idFiltre, f, type);
        }

        public static Task ImprimerServeur(HttpRequest request, HttpResponse response, string nom,
            IDictionary<string, object> param, IList donnees, string idFiltre, string cheminModele,
            ReportingCdn.Fonctionnalite f) =>
            ImprimerServeur(request, response, nom, param, donnees, idFiltre, ReportingUtils.ReportType.PDF, cheminModele, f);

        /// <summary>NOTE portage : comme en Java, <paramref name="nomFichier"/> n'est pas utilisé.</summary>
        public static Task ImprimerServeurWithFileName(HttpRequest request, HttpResponse response, string nom,
            IDictionary<string, object> param, IList donnees, string idFiltre, string cheminModele,
            ReportingCdn.Fonctionnalite f, string nomFichier) =>
            ImprimerServeur(request, response, nom, param, donnees, idFiltre, ReportingUtils.ReportType.PDF, cheminModele, f);

        /// <summary>
        /// Enregistre un rapport déjà rempli sur le CDN puis l'envoie.
        /// NOTE portage : fidèle au Java, le fichier est écrit sous "nom.ext" mais relu sous "nom-idFiltre.ext".
        /// </summary>
        public static Task ImprimerEnUnServeur(HttpRequest request, HttpResponse response, RapportRempli jp, string nom,
            string idFiltre, ReportingCdn.Fonctionnalite f, ReportingUtils.ReportType type)
        {
            ReportingCdn.ExportFile(jp, f, nom, type);
            response.Headers.Append("Content-disposition", "attachment; filename=" + nom + ReportingCdn.GetExtension(type));
            return LoadFileFromServeur(request, response, nom, idFiltre, f, type);
        }

        /// <summary>Exporte un rapport déjà rempli directement dans la réponse.</summary>
        public static async Task ImprimerEnUn(HttpRequest request, HttpResponse response, RapportRempli jp, string nom,
            ReportingUtils.ReportType type)
        {
            var ru = new ReportingUtils();
            response.Headers.Append("Content-disposition", "attachment; filename=" + nom + ReportingCdn.GetExtension(type));
            using var tampon = new MemoryStream();
            ru.ExportReport(jp, type, tampon);
            await EcrireAsync(response, tampon);
        }

        public static Task ImprimerEnUn(HttpRequest request, HttpResponse response, RapportRempli jp, string nom) =>
            ImprimerEnUn(request, response, jp, nom, ReportingUtils.ReportType.PDF);

        /// <summary>Format "xls" (casse ignorée) ⇒ XLSX, sinon PDF.</summary>
        public static Task ImprimerEnUn(HttpRequest request, HttpResponse response, RapportRempli jp, string nom, string format)
        {
            if (format != null && format.Equals("xls", StringComparison.OrdinalIgnoreCase))
                return ImprimerEnUn(request, response, jp, nom, ReportingUtils.ReportType.XLSX);
            return ImprimerEnUn(request, response, jp, nom, ReportingUtils.ReportType.PDF);
        }

        /// <summary>Remplit puis exporte directement dans la réponse.</summary>
        public static async Task Imprimer(HttpRequest request, HttpResponse response, string nom,
            IDictionary<string, object> param, IList donnees, string cheminModele, ReportingUtils.ReportType type)
        {
            var ru = new ReportingUtils();
            response.Headers.Append("Content-disposition", "attachment; filename=" + nom + ReportingCdn.GetExtension(type));
            using var tampon = new MemoryStream();
            ru.Export(cheminModele, donnees, param, tampon, type);
            await EcrireAsync(response, tampon);
        }

        /// <summary>Comme <see cref="Imprimer(HttpRequest,HttpResponse,string,IDictionary{string,object},IList,string,ReportingUtils.ReportType)"/>
        /// mais l'export PDF commence à la page <paramref name="pageDebut"/>.</summary>
        public static async Task ImprimerPageIndex(HttpRequest request, HttpResponse response, string nom,
            IDictionary<string, object> param, IList donnees, string cheminModele, ReportingUtils.ReportType type, int pageDebut)
        {
            var ru = new ReportingUtils();
            response.Headers.Append("Content-disposition", "attachment; filename=" + nom + ReportingCdn.GetExtension(type));
            using var tampon = new MemoryStream();
            ru.Export(cheminModele, donnees, param, tampon, pageDebut);
            await EcrireAsync(response, tampon);
        }

        public static Task Imprimer(HttpRequest request, HttpResponse response, string nom,
            IDictionary<string, object> param, IList donnees, string cheminModele) =>
            Imprimer(request, response, nom, param, donnees, cheminModele, ReportingUtils.ReportType.PDF);

        /// <summary>Ajoute les pages de <paramref name="suite"/> à la fin de <paramref name="principal"/>.</summary>
        public static RapportRempli MultipageLink(RapportRempli principal, RapportRempli suite)
        {
            var pages = suite.GetPages();
            for (int i = 0; i < pages.Count; i++) principal.AddPage(pages[i]);
            return principal;
        }

        /// <summary>Remplit un rapport (liste null ou vide ⇒ source vide).</summary>
        public static RapportRempli FillReport(HttpResponse response, IList donnees, IDictionary<string, object> param,
            string cheminModele)
        {
            if (donnees == null || donnees.Count == 0) return ReportingUtils.Moteur.Remplir(cheminModele, null, param);
            return ReportingUtils.Moteur.Remplir(cheminModele, donnees, param);
        }

        /// <summary>Envoie le fichier par défaut du CDN : "NO_RESULT-.pdf" (fonctionnalité DEFAUT).</summary>
        public static Task ImpressionDefault(HttpRequest request, HttpResponse response) =>
            LoadFileFromServeur(request, response, "NO_RESULT", "", ReportingCdn.Fonctionnalite.DEFAUT, ReportingUtils.ReportType.PDF);

        /// <summary>Construit la table des paramètres du rapport (clés et valeurs de même longueur).</summary>
        public static IDictionary<string, object> SetParam(string[] cles, object[] valeurs)
        {
            if (cles.Length != valeurs.Length) throw new Exception("Donnée incohérent");
            var param = new Dictionary<string, object>();
            for (int i = 0; i < cles.Length; i++) param[cles[i]] = valeurs[i];
            return param;
        }

        /// <summary>Aiguille selon <c>Reporting.GetTypeImpression()</c>.</summary>
        public static Task ImprimerFichier(HttpRequest request, HttpResponse response, Reporting r)
        {
            // NOTE portage : en Java un type null provoque une NullPointerException ; ici une exception explicite.
            var type = r.GetTypeImpression() ?? throw new ArgumentException("Type d'impression non renseigne");
            switch (type)
            {
                case Reporting.TypeImpression.DEFAUT:
                    return ImpressionDefault(request, response);
                case Reporting.TypeImpression.SERVEUR:
                    return ImprimerServeur(request, response, r.FileName, r.Param, r.DataSource, r.IdFiltre, r.ReportPath,
                        r.Fonctionnalite);
                case Reporting.TypeImpression.MULTIPLE:
                    return ImprimerEnUn(request, response, r.Jp, r.FileName, r.ReportType);
                case Reporting.TypeImpression.SIMPLE:
                    return Imprimer(request, response, r.FileName, r.Param, r.DataSource, r.ReportPath, r.ReportType);
                case Reporting.TypeImpression.MULTIPLESERVEUR:
                    return ImprimerEnUnServeur(request, response, r.Jp, r.FileName, r.IdFiltre, r.Fonctionnalite, r.ReportType);
                default:
                    return Task.CompletedTask;
            }
        }

        private static async Task EcrireAsync(HttpResponse response, MemoryStream tampon)
        {
            tampon.Position = 0;
            await tampon.CopyToAsync(response.Body);
        }
    }
}
