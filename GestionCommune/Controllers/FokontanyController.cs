using bean;
using GestionCommune.Modeles;
using Microsoft.AspNetCore.Mvc;
using utilitaire;

namespace GestionCommune.Controllers
{
    /// <summary>Liste, ajout, modification et suppression des fokontany.</summary>
    public class FokontanyController : BaseController
    {
        // GET /Fokontany?nom=...
        public IActionResult Index(string nom)
        {
            Fokontany critere = new Fokontany();
            critere.Nom = nom;   // recherche "par l'exemple" : nom contient ...
            Fokontany[] liste = (Fokontany[])GetUser().GetData(critere, null, null, null, " order by nom");
            ViewBag.Nom = nom;
            return View(liste);
        }

        [HttpGet]
        public IActionResult Ajouter()
        {
            return View("Formulaire", new Fokontany());
        }

        [HttpPost]
        public IActionResult Ajouter(Fokontany fokontany)
        {
            try
            {
                GetUser().CreateObject(fokontany);
                MessageSucces("Fokontany " + fokontany.Nom + " ajouté");
                return RedirectToAction("Index");
            }
            catch (Exception e)
            {
                ViewBag.Erreur = e.Message;
                return View("Formulaire", fokontany);
            }
        }

        [HttpGet]
        public IActionResult Modifier(string id)
        {
            Fokontany fokontany = Charger(id);
            if (fokontany == null)
            {
                return NotFound();
            }
            return View("Formulaire", fokontany);
        }

        [HttpPost]
        public IActionResult Modifier(Fokontany fokontany)
        {
            try
            {
                GetUser().UpdateObject(fokontany);
                MessageSucces("Fokontany modifié");
                return RedirectToAction("Index");
            }
            catch (Exception e)
            {
                ViewBag.Erreur = e.Message;
                return View("Formulaire", fokontany);
            }
        }

        [HttpPost]
        public IActionResult Supprimer(string id)
        {
            try
            {
                Fokontany fokontany = new Fokontany();
                fokontany.Id = id;
                GetUser().DeleteObject(fokontany);
                MessageSucces("Fokontany supprimé");
            }
            catch (Exception e)
            {
                if (e.Message.Contains("ORA-02292"))
                {
                    TempData["Erreur"] = "Impossible de supprimer : ce fokontany contient des logements";
                }
                else
                {
                    TempData["Erreur"] = e.Message;
                }
            }
            return RedirectToAction("Index");
        }

        private Fokontany Charger(string id)
        {
            Fokontany critere = new Fokontany();
            return (Fokontany)critere.GetById(id, null, null);
        }
    }
}
