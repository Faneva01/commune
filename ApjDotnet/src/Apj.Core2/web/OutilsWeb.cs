using System.Collections.Concurrent;
using affichage;
using Microsoft.AspNetCore.Http;

namespace web
{
    /// <summary>
    /// Remplace <c>HttpSession.getAttribute / setAttribute</c> pour des objets .NET quelconques.
    /// <para>La session ASP.NET Core ne stocke que des octets : les objets (le <c>UserEJB</c> sous la clé "u",
    /// le menu sous "MENU", "lien"…) sont gardés en mémoire, indexés par l'identifiant de session.
    /// Nécessite <c>builder.Services.AddSession()</c> et <c>app.UseSession()</c>.</para>
    /// </summary>
    public static class SessionApj
    {
        private static readonly ConcurrentDictionary<string, ConcurrentDictionary<string, object>> stockage = new();
        private const string Marqueur = "__apj";

        private static ConcurrentDictionary<string, object> Attributs(HttpContext contexte)
        {
            var session = contexte.Session;
            // écrire une valeur force ASP.NET Core à conserver le cookie et l'identifiant de session
            if (session.GetString(Marqueur) == null) session.SetString(Marqueur, "1");
            return stockage.GetOrAdd(session.Id, _ => new ConcurrentDictionary<string, object>());
        }

        public static object GetAttribute(HttpContext contexte, string nom) =>
            Attributs(contexte).TryGetValue(nom, out var v) ? v : null;

        public static T GetAttribute<T>(HttpContext contexte, string nom) where T : class => GetAttribute(contexte, nom) as T;

        public static void SetAttribute(HttpContext contexte, string nom, object valeur)
        {
            if (valeur == null) Attributs(contexte).TryRemove(nom, out _);
            else Attributs(contexte)[nom] = valeur;
        }

        public static void RemoveAttribute(HttpContext contexte, string nom) => Attributs(contexte).TryRemove(nom, out _);

        /// <summary>Équivalent de <c>session.invalidate()</c>.</summary>
        public static void Invalidate(HttpContext contexte)
        {
            stockage.TryRemove(contexte.Session.Id, out _);
            contexte.Session.Clear();
        }

        /// <summary>Le <c>UserEJB</c> de la session (clé "u"), ou null si non connecté.</summary>
        public static user.UserEJB GetUser(HttpContext contexte) => GetAttribute(contexte, "u") as user.UserEJB;
    }

    /// <summary>Remplace <c>request.getParameter / getParameterValues</c> (query string puis formulaire).</summary>
    public static class RequeteApj
    {
        public static string GetParameter(HttpRequest r, string nom)
        {
            if (r.Query.TryGetValue(nom, out var q) && q.Count > 0) return q[0];
            if (r.HasFormContentType && r.Form.TryGetValue(nom, out var f) && f.Count > 0) return f[0];
            return null;
        }

        public static string[] GetParameterValues(HttpRequest r, string nom)
        {
            if (r.Query.TryGetValue(nom, out var q) && q.Count > 0) return q.ToArray();
            if (r.HasFormContentType && r.Form.TryGetValue(nom, out var f) && f.Count > 0) return f.ToArray();
            return null;
        }

        /// <summary>Adresse de l'application (<c>request.getContextPath()</c>).</summary>
        public static string GetContextPath(HttpRequest r) => r.PathBase.HasValue ? r.PathBase.Value : "";
    }

    /// <summary>
    /// Remplace <c>ServletFileUpload.parseRequest(request)</c> (commons-fileupload) :
    /// convertit un formulaire multipart ASP.NET Core en <see cref="FileItem"/>.
    /// </summary>
    public static class FormulaireMultipart
    {
        public static async Task<FileItem[]> ParseRequestAsync(HttpRequest r)
        {
            var formulaire = await r.ReadFormAsync();
            var items = new List<FileItem>();
            foreach (var champ in formulaire)
                foreach (var valeur in champ.Value)
                    items.Add(FileItem.Champ(champ.Key, valeur));
            foreach (var fichier in formulaire.Files)
            {
                using var ms = new MemoryStream();
                await fichier.CopyToAsync(ms);
                items.Add(FileItem.Fichier(fichier.Name, fichier.FileName, fichier.ContentType, ms.ToArray()));
            }
            return items.ToArray();
        }

        public static FileItem[] ParseRequest(HttpRequest r) => ParseRequestAsync(r).GetAwaiter().GetResult();
    }
}
