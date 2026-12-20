using System.Text;
using affichage;
using bean;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using utilitaire;

namespace web.servlet
{
    /// <summary>
    /// Convertisseur HTML → PDF utilisé par <see cref="ServletDownload"/>.
    /// En Java : iText 5 (<c>HTMLWorker</c>, licence AGPL), non embarqué ici. Enregistrez une implémentation
    /// (iText7 pdfHTML, wkhtmltopdf, Playwright…) via <see cref="ServletDownload.ConvertisseurPdf"/>.
    /// </summary>
    public interface IConvertisseurHtmlPdf
    {
        /// <param name="fragmentsHtml">fragments analysés successivement dans le même document (corps puis bas de page)</param>
        /// <param name="paysage">A4 paysage si vrai, sinon format par défaut (A4 portrait)</param>
        /// <returns>le document PDF</returns>
        byte[] Convertir(IReadOnlyList<string> fragmentsHtml, bool paysage);
    }

    /// <summary>
    /// Équivalent de <c>web.servlet.ServletDownload</c> (URL <c>/download</c>) : export d'une liste en
    /// Excel (HTML servi en application/vnd.ms-excel), PDF, CSV ou XML.
    /// <para>Paramètres : <c>ext</c> (xls, pdf, csv, xml), <c>titre</c>, <c>donnee</c> (« 0 » = le tableau HTML est
    /// posté dans le paramètre <c>table</c> ou dans le paramètre nommé comme <c>ext</c> ; « 1 » = relance la recherche
    /// avec le critère de session <c>critere</c> + <c>awhere</c>, colonnes <c>entete</c> / <c>entetelibelle</c> séparées par « ; »),
    /// <c>recap</c> (somme), <c>nombreEncours</c>, <c>landscape</c> (« 1 » = paysage).</para>
    /// </summary>
    public class ServletDownload
    {
        /// <summary>Convertisseur PDF à enregistrer au démarrage de l'application (null = export PDF indisponible).</summary>
        public static IConvertisseurHtmlPdf ConvertisseurPdf { get; set; }

        public static void Map(IEndpointRouteBuilder app)
        {
            var s = new ServletDownload();
            app.MapPost("/download", s.DoPost);
            app.MapGet("/download", s.DoGet);
        }

        /// <summary>GET : ne fait rien (comme en Java).</summary>
        public Task DoGet(HttpContext contexte) => Task.CompletedTask;

        public async Task DoPost(HttpContext contexte)
        {
            var request = contexte.Request;
            var response = contexte.Response;
            if (request.HasFormContentType) await request.ReadFormAsync();
            var os = new MemoryStream();
            try
            {
                string ext = RequeteApj.GetParameter(request, "ext");
                Console.WriteLine("****** ext" + ext);
                string awhere = RequeteApj.GetParameter(request, "awhere");
                if (awhere == null)
                {
                    awhere = "";
                }
                else
                {
                    Console.WriteLine("================Tonga ato ilay awhere");
                    Console.WriteLine("awhere = " + awhere);
                }
                response.ContentType = "text/plain";
                string date = DateTime.Now.ToString("yyyy-MM-dd");
                string titreFichier = "export";
                if (RequeteApj.GetParameter(request, "titre") != null) titreFichier = RequeteApj.GetParameter(request, "titre");
                string nomFichier = titreFichier + "-" + date + "." + ext;
                response.Headers["Content-Disposition"] = "attachment;filename=" + nomFichier;

                string donnee = RequeteApj.GetParameter(request, "donnee");
                // NOTE portage : getServletContext().getRealPath("/assets/img/logo-spat-p.png") → dossier wwwroot.
                string logo = CheminWeb(contexte, "assets", "img", "logo-spat-p.png");

                if (donnee == "0")
                {
                    Console.WriteLine("0 : ");
                    string basPage = "";
                    if (RequeteApj.GetParameter(request, "recap") != null && RequeteApj.GetParameter(request, "nombreEncours") != null)
                    {
                        int nombre = Utilitaire.StringToInt(RequeteApj.GetParameter(request, "nombreEncours"));
                        double somme = Utilitaire.StringToDouble(RequeteApj.GetParameter(request, "recap"));
                        basPage = UtilitaireFormat.GenerateBasPage(nombre, somme);
                    }
                    if (ext == "xls")
                    {
                        response.ContentType = "application/vnd.ms-excel";
                        string entete = UtilitaireFormat.GenerateEntete(RequeteApj.GetParameter(request, "titre"), logo);
                        Ecrire(os, entete + "" + Nettoyer(RequeteApj.GetParameter(request, "table")) + "" + basPage);
                    }
                    else if (ext == "pdf")
                    {
                        bool paysage = RequeteApj.GetParameter(request, "landscape") == "1";
                        response.ContentType = "application/pdf";
                        string html = UtilitaireFormat.GenerateEntete(RequeteApj.GetParameter(request, "titre"), logo)
                                      + (RequeteApj.GetParameter(request, "table") ?? "").Replace('*', '"') + "</body></html>";
                        // NOTE portage : en Java le PDF passait par un fichier temporaire du dossier web ; ici tout est en mémoire.
                        Ecrire(os, GenererPdf(new[] { html, basPage }, paysage));
                        Console.WriteLine("PDF Created!");
                    }
                    else
                    {
                        // le contenu est posté dans un paramètre nommé comme l'extension (ex. csv=...)
                        Ecrire(os, Nettoyer(RequeteApj.GetParameter(request, ext)));
                    }
                }
                else if (donnee == "1")
                {
                    Console.WriteLine("1 : ");
                    string[] entete = Utilitaire.Split(RequeteApj.GetParameter(request, "entete"), ";");
                    string[] enteteLibelle = Utilitaire.Split(RequeteApj.GetParameter(request, "entetelibelle"), ";");
                    var critere = SessionApj.GetAttribute(contexte, "critere") as ClassMAPTable
                                  ?? throw new Exception("Aucun critere de recherche en session");
                    // NOTE portage : awhere est concaténé tel quel dans le SQL (comme en Java) : il provient du
                    // formulaire généré par PageRecherche ; ne pas exposer cette URL sans authentification.
                    var data = (ClassMAPTable[])CGenUtil.Rechercher(critere, null, null, awhere);
                    var tableau = new TableauRecherche(data, entete);
                    tableau.SetLibelleAffiche(enteteLibelle);
                    tableau.MakeHtml();
                    string basPage = "";
                    if (RequeteApj.GetParameter(request, "recap") != null)
                    {
                        int nombre = tableau.GetData().Length;
                        double somme = Utilitaire.StringToDouble(RequeteApj.GetParameter(request, "recap"));
                        basPage = UtilitaireFormat.GenerateBasPage(nombre, somme);
                        // NOTE portage : en Java, un « else » mal placé faisait qu'aucun fichier n'était écrit
                        // quand recap était renseigné ; ici l'export continue normalement avec le bas de page.
                    }
                    if (string.Equals(ext, "xml", StringComparison.OrdinalIgnoreCase))
                    {
                        Ecrire(os, tableau.GetExpxml());
                    }
                    else if (string.Equals(ext, "pdf", StringComparison.OrdinalIgnoreCase))
                    {
                        tableau.MakeHtmlPDF();
                        bool paysage = RequeteApj.GetParameter(request, "landscape") == "1";
                        response.ContentType = "application/pdf";
                        string html = UtilitaireFormat.GenerateEntete(RequeteApj.GetParameter(request, "titre"), logo) + tableau.GetHtmlPDF();
                        Ecrire(os, GenererPdf(new[] { html, basPage }, paysage));
                        Console.WriteLine("PDF Created!");
                    }
                    else if (string.Equals(ext, "csv", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine(tableau.GetExpcsv());
                        Ecrire(os, tableau.GetExpcsv());
                    }
                    else if (string.Equals(ext, "xls", StringComparison.OrdinalIgnoreCase))
                    {
                        response.ContentType = "application/vnd.ms-excel";
                        string enteteHtml = UtilitaireFormat.GenerateEntete(RequeteApj.GetParameter(request, "titre"), logo);
                        Ecrire(os, enteteHtml + "" + tableau.GetHtml() + "" + basPage);
                    }
                }
            }
            catch (Exception e)
            {
                // comme en Java : l'erreur est journalisée, la réponse reste ce qui a déjà été produit
                Console.Error.WriteLine(e);
                if (os.Length == 0 && !response.HasStarted)
                {
                    // NOTE portage : en Java la réponse restait vide ; ici l'erreur est renvoyée en texte (500).
                    response.StatusCode = StatusCodes.Status500InternalServerError;
                    response.ContentType = "text/plain; charset=utf-8";
                    response.Headers.Remove("Content-Disposition");
                    Ecrire(os, e.Message);
                }
            }
            os.Position = 0;
            await os.CopyToAsync(response.Body);
        }

        /// <summary>'*' → '"' et espace insécable → espace (le formulaire remplace les guillemets par des étoiles).</summary>
        private static string Nettoyer(string table) => (table ?? "null").Replace('*', '"').Replace(" ", " ");

        private static void Ecrire(Stream os, string texte) => Ecrire(os, Encoding.UTF8.GetBytes(texte ?? ""));

        private static void Ecrire(Stream os, byte[] octets) => os.Write(octets, 0, octets.Length);

        private static byte[] GenererPdf(string[] fragments, bool paysage)
        {
            if (ConvertisseurPdf == null)
                throw new InvalidOperationException(
                    "Export PDF indisponible : aucun convertisseur HTML→PDF enregistré (ServletDownload.ConvertisseurPdf).");
            return ConvertisseurPdf.Convertir(fragments, paysage);
        }

        private static string CheminWeb(HttpContext contexte, params string[] morceaux)
        {
            var env = contexte.RequestServices?.GetService<IWebHostEnvironment>();
            var racine = env?.WebRootPath ?? env?.ContentRootPath ?? AppContext.BaseDirectory;
            return Path.Combine(new[] { racine }.Concat(morceaux).ToArray());
        }
    }
}
