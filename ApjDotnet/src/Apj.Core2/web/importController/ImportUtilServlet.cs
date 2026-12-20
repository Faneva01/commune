using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace web.importController
{
    /// <summary>
    /// Équivalent de <c>web.importController.ImportUtilServlet</c> (URL <c>/ImportUtilServlet</c>) : import générique
    /// d'un fichier Excel via <c>importUtils.Importer</c>. Identique à <see cref="global::importController.ImportUtilServlet"/>
    /// sauf la redirection finale : <c>pages/{lien}?but={bute}</c>.
    /// </summary>
    public class ImportUtilServlet : global::importController.ImportUtilServlet
    {
        public static void Map(IEndpointRouteBuilder app)
        {
            var s = new ImportUtilServlet();
            app.MapPost("/ImportUtilServlet", s.DoPost);
        }

        protected override string UrlRedirection(string lien, string bute) => "pages/" + lien + "?but=" + bute;
    }
}
