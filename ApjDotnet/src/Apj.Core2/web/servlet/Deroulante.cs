using affichage;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace web.servlet
{
    /// <summary>
    /// Équivalent de <c>web.servlet.Deroulante</c> (URL <c>/Deroulante</c>) : options JSON d'une liste
    /// déroulante dépendante, <c>{"valeure":[{"id":"…","valeur":"…"}]}</c>.
    /// <para>Paramètres (valeur par défaut) : <c>nomClasse</c> (bean.TypeObjet), <c>nomTable</c> (place),
    /// <c>nomColoneFiltre</c> (desce), <c>valeurFiltre</c> (sinon le paramètre <c>desce</c>), <c>nomColvaleur</c> (id),
    /// <c>nomColAffiche</c> (val), <c>action</c> (« wittiret » = première option vide « - »).</para>
    /// </summary>
    public class Deroulante
    {
        public static void Map(IEndpointRouteBuilder app)
        {
            var s = new Deroulante();
            app.MapGet("/Deroulante", s.DoGet);
            app.MapPost("/Deroulante", s.DoPost);
        }

        protected void ProcessRequest(HttpContext contexte)
        {
            contexte.Response.ContentType = "text/html;charset=UTF-8";
        }

        public async Task DoGet(HttpContext contexte)
        {
            var request = contexte.Request;
            try
            {
                ProcessRequest(contexte);
                string nomClasse = Defaut(RequeteApj.GetParameter(request, "nomClasse"), "bean.TypeObjet");
                string nomTable = Defaut(RequeteApj.GetParameter(request, "nomTable"), "place");
                string nomColoneFiltre = Defaut(RequeteApj.GetParameter(request, "nomColoneFiltre"), "desce");
                string valeurFiltre = RequeteApj.GetParameter(request, "valeurFiltre");
                if (valeurFiltre == null || valeurFiltre == "") valeurFiltre = RequeteApj.GetParameter(request, "desce");
                string nomColvaleur = Defaut(RequeteApj.GetParameter(request, "nomColvaleur"), "id");
                string nomColAffiche = Defaut(RequeteApj.GetParameter(request, "nomColAffiche"), "val");
                string action = RequeteApj.GetParameter(request, "action");

                // ⚠ nomClasse, nomTable et les noms de colonnes viennent de la requête et sont concaténés dans le SQL
                // (comme en Java). Page.GetContenuServlet n'instancie que des ClassMAPTable (affichage.Reflexion) et
                // échappe la valeur du filtre ; les noms de table/colonnes restent sous la responsabilité de l'appelant.
                string resultat = action != null && action.Equals("wittiret", StringComparison.OrdinalIgnoreCase)
                    ? Page.GetContenuServletWithTiret(nomClasse: nomClasse, nomTable: nomTable, nomColoneFiltre: nomColoneFiltre,
                        valeurFiltre: valeurFiltre, nomColvaleur: nomColvaleur, nomColAffiche: nomColAffiche, avecTiret: true)
                    : Page.GetContenuServlet(nomClasse: nomClasse, nomTable: nomTable, nomColoneFiltre: nomColoneFiltre,
                        valeurFiltre: valeurFiltre, nomColvaleur: nomColvaleur, nomColAffiche: nomColAffiche);
                await contexte.Response.WriteAsync(resultat + "\n");
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e);
            }
        }

        /// <summary>POST : se contente de fixer le Content-Type (réponse vide), comme en Java.</summary>
        public Task DoPost(HttpContext contexte)
        {
            ProcessRequest(contexte);
            return Task.CompletedTask;
        }

        public string GetServletInfo() => "Short description";

        private static string Defaut(string valeur, string defaut) =>
            valeur == null || valeur.Equals("", StringComparison.OrdinalIgnoreCase) ? defaut : valeur;
    }
}
