using bean;
using GestionCommune.Modeles;
using GestionCommune.Services;
using Microsoft.AspNetCore.Mvc;
using utilitaire;

namespace GestionCommune.Controllers
{
    /// <summary>Liste, fiche, ajout et modification des logements.</summary>
    public class LogementController : BaseController
    {
        // GET /Logement?lot=...&idFokontany=...
        public IActionResult Index(string lot, string idFokontany)
        {
            LogementLib critere = new LogementLib();
            critere.Lot = lot;
            critere.IdFokontany = idFokontany;
            LogementLib[] liste = (LogementLib[])GetUser().GetData(critere, null, null, null, " order by nomfokontany, lot");

            ViewBag.Lot = lot;
            ViewBag.IdFokontany = idFokontany;
            ViewBag.ListeFokontany = ListeFokontany();
            return View(liste);
        }

        // GET /Logement/Fiche/LOG000001
        public IActionResult Fiche(string id)
        {
            LogementLib logement = (LogementLib)new LogementLib().GetById(id, null, null);
            if (logement == null)
            {
                return NotFound();
            }
            ViewBag.Habitants = ServiceResidence.GetHabitants(id, null);
            return View(logement);
        }

        [HttpGet]
        public IActionResult Ajouter()
        {
            ViewBag.ListeFokontany = ListeFokontany();
            return View("Formulaire", new Logement());
        }

        [HttpPost]
        public IActionResult Ajouter(Logement logement)
        {
            try
            {
                GetUser().CreateObject(logement);
                MessageSucces("Logement " + logement.Lot + " ajouté");
                return RedirectToAction("Fiche", new { id = logement.Id });
            }
            catch (Exception e)
            {
                ViewBag.Erreur = MessageErreur(e);
                ViewBag.ListeFokontany = ListeFokontany();
                return View("Formulaire", logement);
            }
        }

        [HttpGet]
        public IActionResult Modifier(string id)
        {
            Logement logement = (Logement)new Logement().GetById(id, null, null);
            if (logement == null)
            {
                return NotFound();
            }
            ViewBag.ListeFokontany = ListeFokontany();
            return View("Formulaire", logement);
        }

        [HttpPost]
        public IActionResult Modifier(Logement logement)
        {
            try
            {
                GetUser().UpdateObject(logement);
                MessageSucces("Logement modifié");
                return RedirectToAction("Fiche", new { id = logement.Id });
            }
            catch (Exception e)
            {
                ViewBag.Erreur = MessageErreur(e);
                ViewBag.ListeFokontany = ListeFokontany();
                return View("Formulaire", logement);
            }
        }

        private Fokontany[] ListeFokontany()
        {
            return (Fokontany[])CGenUtil.Rechercher(new Fokontany(), null, null, null, " order by nom");
        }

        private string MessageErreur(Exception e)
        {
            // ORA-00001 : contrainte d'unicité (le LOT existe déjà)
            if (e.Message.Contains("ORA-00001"))
            {
                return "Ce LOT existe déjà";
            }
            return e.Message;
        }
    }
}
