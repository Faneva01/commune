using affichage;
using bean;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using utilitaire;

namespace web.servlet
{
    /// <summary>
    /// Équivalent de <c>web.servlet.AutoComplete</c> (URL <c>/autocomplete</c>) : suggestions JSON
    /// <c>{"valeure":[{"id":"…","valeur":"…","retour":"v1;v2"}]}</c>.
    /// <para>Paramètres : <c>libelle</c> (texte saisi), <c>nomTable</c>, <c>classe</c>, <c>colFiltre</c>, <c>valeur</c>
    /// (colonne de l'id), <c>affiche</c> (colonne affichée), <c>useMotcle</c> (« true » = recherche sur GetMotCles()),
    /// <c>champRetour</c> (colonnes séparées par « ; »), <c>ac_Where</c> (condition SQL ajoutée).
    /// Utilise le <c>UserEJB</c> de la session (clé « u ») : il faut être connecté.</para>
    /// </summary>
    public class AutoComplete
    {
        public static void Map(IEndpointRouteBuilder app)
        {
            var s = new AutoComplete();
            app.MapGet("/autocomplete", s.DoGet);
            app.MapPost("/autocomplete", s.DoPost);
        }

        /// <summary>Page HTML de démonstration générée par NetBeans (utilisée par le POST, comme en Java).</summary>
        protected async Task ProcessRequest(HttpContext contexte)
        {
            contexte.Response.ContentType = "text/html;charset=UTF-8";
            await contexte.Response.WriteAsync(
                "<!DOCTYPE html>\n<html>\n<head>\n<title>Servlet Autocomplete</title>\n</head>\n<body>\n" +
                "<h1>Servlet Autocomplete at " + RequeteApj.GetContextPath(contexte.Request) + "</h1>\n</body>\n</html>\n");
        }

        public async Task DoGet(HttpContext contexte)
        {
            var request = contexte.Request;
            contexte.Response.ContentType = "application/json";
            try
            {
                string libelle = RequeteApj.GetParameter(request, "libelle");
                string nomTable = RequeteApj.GetParameter(request, "nomTable");
                string classe = RequeteApj.GetParameter(request, "classe");
                string colFiltre = RequeteApj.GetParameter(request, "colFiltre");
                string valeur = RequeteApj.GetParameter(request, "valeur");
                string affiche = RequeteApj.GetParameter(request, "affiche");
                bool useMotcle = string.Equals(RequeteApj.GetParameter(request, "useMotcle"), "true", StringComparison.OrdinalIgnoreCase);
                string champRetour = RequeteApj.GetParameter(request, "champRetour");
                var u = SessionApj.GetUser(contexte);
                // NOTE portage : en Java, sans session le NullPointerException était simplement journalisé (réponse vide).
                if (u == null) throw new Exception("Session expiree : utilisateur non connecte");
                string contenu = GetContenu(u, libelle, nomTable, classe, colFiltre, valeur, affiche, useMotcle, champRetour,
                    RequeteApj.GetParameter(request, "ac_Where"));
                await contexte.Response.WriteAsync(contenu + "\n");
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e);
            }
        }

        /// <summary>
        /// Construit la réponse JSON. Requête : <c>SELECT * FROM table WHERE (mots-clés) acWhere</c> si
        /// <paramref name="useMotcle"/>, sinon <c>SELECT * FROM table WHERE UPPER(colFiltre) LIKE '%LIBELLE%' acWhere</c>.
        /// </summary>
        public static string GetContenu(user.UserEJB u, string libelle, string nomTable, string classe, string colFiltre,
            string valeur, string affiche, bool useMotcle, string champRetour, string acWhere)
        {
            // ⚠ classe vient de la requête : Reflexion.Instancier n'accepte que des ClassMAPTable.
            ClassMAPTable e = Reflexion.Instancier(classe);
            e.SetNomTable(nomTable);
            string requete = "";
            string aWhere = "";
            if (acWhere != null && acWhere != "" && !acWhere.Equals("null", StringComparison.OrdinalIgnoreCase))
            {
                // ⚠ ac_Where est concaténé tel quel (fragment SQL fourni par la page, comme en Java).
                aWhere = " " + acWhere;
            }
            if (useMotcle)
            {
                requete = "SELECT * FROM " + nomTable + " WHERE (" + CGenUtil.MakeWhereMotsCles(e, libelle) + ")" + aWhere;
            }
            else
            {
                // NOTE portage : libelle (saisie utilisateur) est échappé par Utilitaire.ReplaceChar (absent en Java).
                requete = "SELECT * FROM " + nomTable + " WHERE UPPER(" + colFiltre + ") LIKE '%" +
                          Utilitaire.ReplaceChar(libelle ?? "").ToUpperInvariant() + "%'" + aWhere;
            }
            Console.WriteLine("REQ AUTOCOMPLETE" + requete);
            var liste = (ClassMAPTable[])u.GetData(e, requete, null);
            string json = "[";
            for (int i = 0; i < liste.Length; i++)
            {
                var o = liste[i];
                string id = Texte(CGenUtil.GetValeurFieldByMethod(o, valeur));
                string val = "";
                string retour = "";
                if (useMotcle)
                {
                    val = CGenUtil.GetValeurFieldByMotCle(o);
                    if (champRetour != null && champRetour.Length > 0)
                        retour = CGenUtil.GetValeurFieldByMotCle(o, champRetour.Split(';'), ";");
                }
                else
                {
                    object v = CGenUtil.GetValeurFieldByMethod(o, affiche);
                    val = Texte(v).Replace("\n", " ");
                }
                // NOTE portage : les valeurs sont échappées pour JSON (concaténées brutes en Java).
                json = json + "{\"id\":\"" + Json(id) + "\",\"valeur\":\"" + Json(val) + "\",\"retour\":\"" + Json(retour) + "\"}";
                if (i < liste.Length - 1) json = json + ",";
            }
            json = json + "]";
            return "{\"valeure\":" + json + "}";
        }

        public Task DoPost(HttpContext contexte) => ProcessRequest(contexte);

        public string GetServletInfo() => "Short description";

        private static string Texte(object v) => v == null ? "null" : (string)ConversionValeur.DepuisBase(v, typeof(string));

        private static string Json(string s) => System.Text.Json.JsonEncodedText.Encode(s ?? "").ToString();
    }
}
