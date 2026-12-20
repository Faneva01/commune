using GestionCommune.Modeles;
using Microsoft.AspNetCore.Mvc;

namespace GestionCommune.Controllers
{
    /// <summary>Catalogue des actes délivrés par la commune et de leurs prix.</summary>
    public class TypeActeController : BaseController
    {
        // GET /TypeActe
        public IActionResult Index(string libelle)
        {
            TypeActe critere = new TypeActe();
            critere.Libelle = libelle;
            TypeActe[] liste = (TypeActe[])GetUser().GetData(critere, null, null, null, " order by libelle");
            ViewBag.Libelle = libelle;
            return View(liste);
        }

        [HttpGet]
        public IActionResult Ajouter()
        {
            return View("Formulaire", new TypeActe());
        }

        [HttpPost]
        public IActionResult Ajouter(TypeActe typeActe)
        {
            try
            {
                GetUser().CreateObject(typeActe);
                MessageSucces("Acte « " + typeActe.Libelle + " » ajouté");
                return RedirectToAction("Index");
            }
            catch (Exception e)
            {
                ViewBag.Erreur = TraduireErreur(e);
                return View("Formulaire", typeActe);
            }
        }

        [HttpGet]
        public IActionResult Modifier(string id)
        {
            TypeActe typeActe = (TypeActe)new TypeActe().GetById(id, null, null);
            if (typeActe == null)
            {
                return NotFound();
            }
            return View("Formulaire", typeActe);
        }

        /// <summary>
        /// Changer le prix ne touche pas aux demandes déjà faites :
        /// chaque demande garde le montant du jour où elle a été faite.
        /// </summary>
        [HttpPost]
        public IActionResult Modifier(TypeActe typeActe)
        {
            try
            {
                GetUser().UpdateObject(typeActe);
                MessageSucces("Acte modifié");
                return RedirectToAction("Index");
            }
            catch (Exception e)
            {
                ViewBag.Erreur = TraduireErreur(e);
                return View("Formulaire", typeActe);
            }
        }

        private string TraduireErreur(Exception e)
        {
            if (e.Message.Contains("ORA-00001"))
            {
                return "Ce code d'acte existe déjà";
            }
            return e.Message;
        }
    }
}
