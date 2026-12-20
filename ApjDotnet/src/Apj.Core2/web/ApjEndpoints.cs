using Microsoft.AspNetCore.Routing;

namespace web
{
    /// <summary>
    /// Remplace le web-fragment <c>apjconfig</c> et les <c>@WebServlet</c> d'apj-core2 : enregistre les servlets
    /// génériques sous les mêmes URL que le Java.
    /// <code>
    /// builder.Services.AddSession();
    /// var app = builder.Build();
    /// app.UseSession();
    /// app.MapApj();
    /// </code>
    /// </summary>
    public static class ApjEndpoints
    {
        /// <summary>/autocomplete, /Deroulante, /download, /ImportUtilServlet.</summary>
        public static IEndpointRouteBuilder MapApj(this IEndpointRouteBuilder app)
        {
            servlet.AutoComplete.Map(app);
            servlet.Deroulante.Map(app);
            servlet.ServletDownload.Map(app);
            importController.ImportUtilServlet.Map(app);
            return app;
        }
    }
}
