using bean;
using Microsoft.AspNetCore.Mvc;

namespace GestionCommune.Controllers
{
    /// <summary>Page d'accueil : quelques chiffres sur la commune.</summary>
    public class AccueilController : BaseController
    {
        public IActionResult Index()
        {
            ViewBag.NbFokontany = Compter("select count(*) from fokontany");
            ViewBag.NbLogements = Compter("select count(*) from logement");
            ViewBag.NbHabitants = Compter("select count(*) from residence where datesortie is null");
            ViewBag.NbPersonnes = Compter("select count(*) from personne");
            ViewBag.NbAPayer = Compter("select count(*) from demandeacte where etat = 1");
            ViewBag.RecetteMois = Compter("select nvl(sum(montant), 0) from paiement"
                + " where datepaiement >= trunc(sysdate, 'MM')");
            ViewBag.RecetteJour = Compter("select nvl(sum(montant), 0) from paiement"
                + " where datepaiement = trunc(sysdate)");
            return View();
        }

        private int Compter(string requete)
        {
            object resultat = CGenUtil.RechercherSimple(requete, null);
            return Convert.ToInt32(resultat);
        }
    }
}
