using Microsoft.AspNetCore.Mvc;
using user;
using web;

namespace GestionCommune.Controllers
{
    /// <summary>Connexion / déconnexion (équivalent de index.jsp + testLogin.jsp en APJ).</summary>
    public class LoginController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string identifiant, string motDePasse)
        {
            try
            {
                UserEJBBean u = new UserEJBBean();
                u.TestLogin(identifiant, motDePasse);
                SessionApj.SetAttribute(HttpContext, "u", u);
                return RedirectToAction("Index", "Accueil");
            }
            catch (Exception e)
            {
                ViewBag.Erreur = e.Message;
                ViewBag.Identifiant = identifiant;
                return View();
            }
        }

        public IActionResult Deconnexion()
        {
            SessionApj.Invalidate(HttpContext);
            return RedirectToAction("Index");
        }
    }
}
