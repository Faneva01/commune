using affichage;
using bean;
using importUtils;
using importUtils.importable;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using utilitaire;
using web;

namespace importController
{
    /// <summary>
    /// Équivalent de <c>importController.ImportUtilServlet</c> : import générique d'un fichier Excel.
    /// <para>Formulaire multipart : <c>classe</c> (classe métier implémentant <see cref="Importable"/>), <c>bute</c>
    /// (page de retour), le fichier. Toutes les lignes sont insérées dans une seule transaction, puis redirection vers
    /// <c>{lien}?but={bute}</c> (lien = attribut de session « lien »).</para>
    /// Version plus ancienne de <see cref="web.importController.ImportUtilServlet"/> (seule l'URL de redirection diffère).
    /// Aucune URL connue côté Java : à mapper explicitement avec <see cref="Map(IEndpointRouteBuilder, string)"/>.
    /// </summary>
    public class ImportUtilServlet
    {
        public static void Map(IEndpointRouteBuilder app, string url)
        {
            var s = new ImportUtilServlet();
            app.MapPost(url, s.DoPost);
        }

        /// <summary>URL de redirection après un import réussi.</summary>
        protected virtual string UrlRedirection(string lien, string bute) => lien + "?but=" + bute;

        protected async Task ProcessRequest(HttpContext contexte)
        {
            var importer = new Importer();
            ApjConnection c = null;
            bool estOuvert = false;
            var response = contexte.Response;
            try
            {
                if (c == null)
                {
                    c = new UtilDB().GetConn();
                    c.SetAutoCommit(false);
                    estOuvert = true;
                }
                var u = SessionApj.GetUser(contexte);
                string bute = "";
                string lien = SessionApj.GetAttribute(contexte, "lien") as string;
                FileItem[] items = await FormulaireMultipart.ParseRequestAsync(contexte.Request);
                var page = new PageUpload(items);
                // ⚠ la classe vient du champ « classe » du formulaire (Reflexion.Instancier : ClassMAPTable seulement).
                ClassMAPTable o = page.GetObjectAvecValeur();
                var importable = (Importable)o;
                bute = page.GetValeur("bute");
                FileItem fichier = page.GetFileItems()[0];
                importer.ImportFile(importable, fichier, u.GetUser().Refuser.ToString(), c);
                c.Commit();
                response.Redirect(UrlRedirection(lien, bute));
            }
            catch (Exception e)
            {
                if (estOuvert)
                {
                    try { c.Rollback(); }
                    catch (Exception e2)
                    {
                        Console.Error.WriteLine(e2);
                        await response.WriteAsync(Alerte(e2.Message) + "\n");
                    }
                }
                Console.Error.WriteLine(e);
                await response.WriteAsync(Alerte(e.Message) + "\n");
                await response.WriteAsync("<script language=\"JavaScript\">history.back()</script>\n");
            }
            finally
            {
                if (estOuvert && c != null)
                {
                    try { c.Close(); }
                    catch (Exception e3) { await response.WriteAsync(Alerte(e3.Message) + "\n"); }
                }
            }
        }

        public async Task DoPost(HttpContext contexte)
        {
            try
            {
                await ProcessRequest(contexte);
            }
            catch (Exception e)
            {
                Console.WriteLine("OOOO");
                await contexte.Response.WriteAsync("<script language=\"JavaScript\">alert('" + EchapperJs(e.Message) + "')</script>\n");
                await contexte.Response.WriteAsync("<script language=\"JavaScript\">history.back()</script>\n");
            }
        }

        public string GetServletInfo() => "Short description";

        // NOTE portage : les apostrophes du message sont échappées (en Java elles cassaient le alert()).
        private static string Alerte(string message) =>
            "<script language='JavaScript'> alert('" + EchapperJs(message) + "');history.back(); </script>";

        private static string EchapperJs(string s) =>
            (s ?? "").Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ");
    }
}
