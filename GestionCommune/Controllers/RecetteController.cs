using bean;
using GestionCommune.Modeles;
using Microsoft.AspNetCore.Mvc;

namespace GestionCommune.Controllers
{
    /// <summary>
    /// Tableau de bord des recettes (paiements d'actes) sur une période :
    /// total, par jour, par fokontany, par logement, par acte, par mode de paiement.
    /// Les chiffres viennent de la vue RECETTE_LIB avec des GROUP BY (SQL libre APJ).
    /// </summary>
    public class RecetteController : BaseController
    {
        // GET /Recette?dateDebut=2026-12-01&dateFin=2026-12-31
        public IActionResult Index(DateTime? dateDebut, DateTime? dateFin)
        {
            // par défaut : du 1er du mois jusqu'à aujourd'hui
            if (dateDebut == null)
            {
                dateDebut = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            }
            if (dateFin == null)
            {
                dateFin = DateTime.Today;
            }
            if (dateFin < dateDebut)
            {
                ViewBag.Erreur = "La date de fin est avant la date de début";
                dateFin = dateDebut;
            }

            string where = " where datepaiement >= to_date('" + dateDebut.Value.ToString("dd/MM/yyyy") + "','DD/MM/YYYY')"
                         + " and datepaiement <= to_date('" + dateFin.Value.ToString("dd/MM/yyyy") + "','DD/MM/YYYY')";

            StatRecette[] total = Stat("select 'Total' libelle, nvl(sum(montant), 0) montant, count(*) nombre"
                + " from recette_lib" + where);
            ViewBag.Total = total[0];

            ViewBag.ParJour = Stat("select to_char(datepaiement, 'DD/MM/YYYY') libelle, sum(montant) montant, count(*) nombre"
                + " from recette_lib" + where + " group by datepaiement order by datepaiement");

            ViewBag.ParFokontany = Stat("select nomfokontany libelle, sum(montant) montant, count(*) nombre"
                + " from recette_lib" + where + " group by nomfokontany order by montant desc");

            ViewBag.ParLogement = Stat("select case when idlogement is null then 'Hors commune'"
                + " else lot || ' - ' || nomfokontany end libelle, sum(montant) montant, count(*) nombre"
                + " from recette_lib" + where + " group by idlogement, lot, nomfokontany order by montant desc");

            ViewBag.ParActe = Stat("select libelleacte libelle, sum(montant) montant, count(*) nombre"
                + " from recette_lib" + where + " group by libelleacte order by montant desc");

            ViewBag.ParMode = Stat("select modepaiement libelle, sum(montant) montant, count(*) nombre"
                + " from recette_lib" + where + " group by modepaiement order by montant desc");

            ViewBag.DateDebut = dateDebut.Value.ToString("yyyy-MM-dd");
            ViewBag.DateFin = dateFin.Value.ToString("yyyy-MM-dd");
            ViewBag.Periode = dateDebut.Value.ToString("dd/MM/yyyy") + " au " + dateFin.Value.ToString("dd/MM/yyyy");
            return View();
        }

        /// <summary>Exécute une requête de statistique (colonnes libelle, montant, nombre).</summary>
        private StatRecette[] Stat(string requete)
        {
            return (StatRecette[])CGenUtil.Rechercher(new StatRecette(), requete);
        }
    }
}
