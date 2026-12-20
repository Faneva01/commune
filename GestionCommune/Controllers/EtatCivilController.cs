using bean;
using GestionCommune.Modeles;
using GestionCommune.Services;
using Microsoft.AspNetCore.Mvc;
using utilitaire;

namespace GestionCommune.Controllers
{
    /// <summary>
    /// Déclarations d'état civil : naissance, décès, mariage, divorce.
    /// Chaque déclaration applique ses conséquences ET crée la demande d'acte à payer,
    /// le tout dans UNE transaction (méthode Executer plus bas).
    /// </summary>
    public class EtatCivilController : BaseController
    {
        public IActionResult Index()
        {
            return View();
        }

        // ============================================================ naissance

        [HttpGet]
        public IActionResult Naissance(string idPere, string idMere)
        {
            ViewBag.IdPere = idPere;
            ViewBag.IdMere = idMere;
            PreparerListes();
            return View(new Personne());
        }

        [HttpPost]
        public IActionResult Naissance(Personne enfant, string idPere, string idMere, string idDeclarant)
        {
            string erreur = Executer(c =>
                ServiceEtatCivil.DeclarerNaissance(enfant, idPere, idMere, idDeclarant, GetRefUser(), c));
            if (erreur == null)
            {
                return RedirectToAction("Fiche", "Personne", new { id = enfant.Id });
            }
            enfant.Id = null;
            ViewBag.Erreur = erreur;
            ViewBag.IdPere = idPere;
            ViewBag.IdMere = idMere;
            ViewBag.IdDeclarant = idDeclarant;
            PreparerListes();
            return View(enfant);
        }

        // ============================================================ décès

        [HttpGet]
        public IActionResult Deces(string idDefunt)
        {
            ViewBag.IdDefunt = idDefunt;
            ViewBag.DateDeces = DateTime.Today.ToString("yyyy-MM-dd");
            PreparerListes();
            return View();
        }

        [HttpPost]
        public IActionResult Deces(string idDefunt, DateTime? dateDeces, string idDeclarant)
        {
            string erreur = Executer(c =>
            {
                if (dateDeces == null)
                {
                    throw new Exception("La date de décès est obligatoire");
                }
                return ServiceEtatCivil.DeclarerDeces(idDefunt, dateDeces.Value, idDeclarant, GetRefUser(), c);
            });
            if (erreur == null)
            {
                return RedirectToAction("Fiche", "Personne", new { id = idDefunt });
            }
            ViewBag.Erreur = erreur;
            ViewBag.IdDefunt = idDefunt;
            ViewBag.IdDeclarant = idDeclarant;
            ViewBag.DateDeces = dateDeces == null ? "" : dateDeces.Value.ToString("yyyy-MM-dd");
            PreparerListes();
            return View();
        }

        // ============================================================ mariage

        [HttpGet]
        public IActionResult Mariage(string idEpoux1)
        {
            ViewBag.IdEpoux1 = idEpoux1;
            ViewBag.DateMariage = DateTime.Today.ToString("yyyy-MM-dd");
            PreparerListes();
            return View(new Personne());
        }

        /// <summary>
        /// nouveauConjoint : champs préfixés "Nouveau." du formulaire,
        /// utilisés seulement si aucun conjoint n'est choisi dans la liste (personne venue de l'extérieur).
        /// </summary>
        [HttpPost]
        public IActionResult Mariage(string idEpoux1, string idEpoux2, [Bind(Prefix = "Nouveau")] Personne nouveauConjoint,
            DateTime? dateMariage, string idDemandeur)
        {
            string idConjoint = idEpoux2;
            string erreur = Executer(c =>
            {
                if (dateMariage == null)
                {
                    throw new Exception("La date du mariage est obligatoire");
                }
                return ServiceEtatCivil.Marier(idEpoux1, idEpoux2, nouveauConjoint, dateMariage.Value,
                    idDemandeur, GetRefUser(), c);
            });
            if (erreur == null)
            {
                return RedirectToAction("Fiche", "Personne", new { id = idEpoux1 });
            }
            nouveauConjoint.Id = null;
            ViewBag.Erreur = erreur;
            ViewBag.IdEpoux1 = idEpoux1;
            ViewBag.IdEpoux2 = idConjoint;
            ViewBag.IdDemandeur = idDemandeur;
            ViewBag.DateMariage = dateMariage == null ? "" : dateMariage.Value.ToString("yyyy-MM-dd");
            PreparerListes();
            return View(nouveauConjoint);
        }

        // ============================================================ divorce

        [HttpGet]
        public IActionResult Divorce(string idLien)
        {
            ViewBag.IdLien = idLien;
            ViewBag.DateDivorce = DateTime.Today.ToString("yyyy-MM-dd");
            PreparerListes();
            return View();
        }

        [HttpPost]
        public IActionResult Divorce(string idLien, DateTime? dateDivorce, string idDemandeur)
        {
            string idEpoux = null;
            string erreur = Executer(c =>
            {
                if (dateDivorce == null)
                {
                    throw new Exception("La date du divorce est obligatoire");
                }
                DemandeActe demande = ServiceEtatCivil.Divorcer(idLien, dateDivorce.Value, idDemandeur, GetRefUser(), c);
                idEpoux = demande.IdBeneficiaire;
                return demande;
            });
            if (erreur == null)
            {
                return RedirectToAction("Fiche", "Personne", new { id = idEpoux });
            }
            ViewBag.Erreur = erreur;
            ViewBag.IdLien = idLien;
            ViewBag.IdDemandeur = idDemandeur;
            ViewBag.DateDivorce = dateDivorce == null ? "" : dateDivorce.Value.ToString("yyyy-MM-dd");
            PreparerListes();
            return View();
        }

        // ============================================================ outils

        /// <summary>
        /// Exécute une déclaration dans une transaction : commit si tout va bien, rollback sinon.
        /// Renvoie null si c'est réussi, sinon le message d'erreur à afficher.
        /// </summary>
        private string Executer(Func<ApjConnection, DemandeActe> declaration)
        {
            ApjConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.SetAutoCommit(false);
                DemandeActe demande = declaration(c);
                c.Commit();
                MessageSucces("Déclaration enregistrée. Acte " + demande.Id + " à payer : "
                    + Utilitaire.FormaterSansVirgule(demande.Montant) + " Ar");
                return null;
            }
            catch (Exception e)
            {
                if (c != null)
                {
                    c.Rollback();
                }
                return e.Message;
            }
            finally
            {
                if (c != null)
                {
                    c.Close();
                }
            }
        }

        private void PreparerListes()
        {
            PersonneLib[] toutes = (PersonneLib[])CGenUtil.Rechercher(new PersonneLib(), null, null, null, " order by nom, prenom");
            List<PersonneLib> vivantes = new List<PersonneLib>();
            List<PersonneLib> habitants = new List<PersonneLib>();
            foreach (PersonneLib p in toutes)
            {
                if (!p.EstDecede())
                {
                    vivantes.Add(p);
                    if (p.EstActif())
                    {
                        habitants.Add(p);
                    }
                }
            }
            ViewBag.Vivantes = vivantes.ToArray();     // déclarant, demandeur, conjoint, parents…
            ViewBag.Habitants = habitants.ToArray();   // époux qui habite la commune, défunt
            ViewBag.Mariages = ServiceEtatCivil.GetMariagesActifs(null);
        }
    }
}
