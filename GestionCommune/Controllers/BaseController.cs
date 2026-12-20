using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using user;
using web;

namespace GestionCommune.Controllers
{
    /// <summary>
    /// Contrôleur parent de toutes les pages protégées.
    /// Si personne n'est connecté, on renvoie vers la page de connexion
    /// (équivalent de security-login.jsp en APJ).
    /// </summary>
    public class BaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (GetUser() == null)
            {
                context.Result = RedirectToAction("Index", "Login");
                return;
            }
            ViewBag.NomUtilisateur = GetUser().GetUser().Nomuser;
            base.OnActionExecuting(context);
        }

        /// <summary>Le bean UserEJB de la session (null si non connecté).</summary>
        protected UserEJBBean GetUser()
        {
            return (UserEJBBean)SessionApj.GetUser(HttpContext);
        }

        /// <summary>Identifiant de l'utilisateur connecté, utilisé pour l'historique APJ.</summary>
        protected string GetRefUser()
        {
            return GetUser().GetUser().GetTuppleID();
        }

        /// <summary>Message affiché en vert sur la page suivante.</summary>
        protected void MessageSucces(string message)
        {
            TempData["Succes"] = message;
        }
    }
}
