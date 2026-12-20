using bean;
using GestionCommune.Modeles;
using GestionCommune.Services;
using Microsoft.AspNetCore.Mvc;
using utilitaire;

namespace GestionCommune.Controllers
{
    /// <summary>
    /// Demandes d'actes : liste, nouvelle demande, fiche, paiement, annulation, reçu.
    /// Cycle : créée (1, à payer) → payée (11) ; ou annulée (0) tant qu'elle n'est pas payée.
    /// </summary>
    public class DemandeActeController : BaseController
    {
        // GET /DemandeActe?idTypeActe=...&etat=1&nom=...&dateDebut=...&dateFin=...
        public IActionResult Index(string idTypeActe, string etat, string nom, string dateDebut, string dateFin)
        {
            DemandeActeLib critere = new DemandeActeLib();
            critere.IdTypeActe = idTypeActe;

            // intervalle de dates de demande (colInt / valInt comme en APJ)
            string[] colInt = { "datedemande" };
            string[] valInt = { dateDebut, dateFin };

            string apresWhere = "";
            if (etat == "1" || etat == "11" || etat == "0")
            {
                apresWhere = apresWhere + " and etat = " + etat;
            }
            if (nom != null && nom.Trim() != "")
            {
                string n = Utilitaire.ReplaceChar(nom.Trim().ToUpper());
                apresWhere = apresWhere + " and (upper(nomdemandeur) like '%" + n + "%' or upper(nombeneficiaire) like '%" + n + "%')";
            }
            apresWhere = apresWhere + " order by datedemande desc, id desc";

            DemandeActeLib[] liste = (DemandeActeLib[])GetUser().GetData(critere, colInt, valInt, null, apresWhere);

            ViewBag.ListeTypeActe = ListeTypeActe();
            ViewBag.IdTypeActe = idTypeActe;
            ViewBag.Etat = etat;
            ViewBag.Nom = nom;
            ViewBag.DateDebut = dateDebut;
            ViewBag.DateFin = dateFin;
            return View(liste);
        }

        // GET /DemandeActe/Ajouter?idPersonne=PRS000001  (idPersonne : pré-remplit le demandeur et le bénéficiaire)
        [HttpGet]
        public IActionResult Ajouter(string idPersonne)
        {
            DemandeActe demande = new DemandeActe();
            demande.IdDemandeur = idPersonne;
            demande.IdBeneficiaire = idPersonne;
            demande.DateDemande = DateTime.Today;
            PreparerFormulaire();
            return View(demande);
        }

        [HttpPost]
        public IActionResult Ajouter(DemandeActe demande)
        {
            try
            {
                // les actes qui changent l'état civil ont leur propre page
                TypeActe type = (TypeActe)new TypeActe().GetById(demande.IdTypeActe, null, null);
                if (type != null && ServiceActe.AUnEffet(type.Code))
                {
                    throw new Exception("« " + type.Libelle + " » se fait depuis sa propre page : " + ServiceActe.PageSpeciale(type.Code));
                }
                demande.IdLogement = null;   // calculé par Controler() : logement actuel du bénéficiaire

                // Controler() calcule le montant (prix de l'acte) et le logement du bénéficiaire
                GetUser().CreateObject(demande);
                MessageSucces("Demande " + demande.Id + " enregistrée : " + Utilitaire.FormaterSansVirgule(demande.Montant) + " Ar à payer");
                return RedirectToAction("Fiche", new { id = demande.Id });
            }
            catch (Exception e)
            {
                demande.Id = null;
                ViewBag.Erreur = e.Message;
                PreparerFormulaire();
                return View(demande);
            }
        }

        // GET /DemandeActe/Fiche/DAC000001
        public IActionResult Fiche(string id)
        {
            DemandeActeLib demande = (DemandeActeLib)new DemandeActeLib().GetById(id, null, null);
            if (demande == null)
            {
                return NotFound();
            }
            ViewBag.ModesPaiement = Paiement.Modes;
            ViewBag.Date = DateTime.Today.ToString("yyyy-MM-dd");
            return View(demande);
        }

        /// <summary>Encaissement : création du paiement + demande payée, dans une seule transaction.</summary>
        [HttpPost]
        public IActionResult Payer(string id, DateTime? datePaiement, string modePaiement)
        {
            ApjConnection c = null;
            try
            {
                if (datePaiement == null)
                {
                    throw new Exception("La date de paiement est obligatoire");
                }

                c = new UtilDB().GetConn();
                c.SetAutoCommit(false);

                Paiement paiement = ServicePaiement.Payer(id, datePaiement.Value, modePaiement, GetRefUser(), c);

                c.Commit();
                MessageSucces("Paiement enregistré. Reçu n° " + paiement.Id);
                return RedirectToAction("Recu", new { id = id });
            }
            catch (Exception e)
            {
                if (c != null)
                {
                    c.Rollback();
                }
                TempData["Erreur"] = e.Message;
                return RedirectToAction("Fiche", new { id = id });
            }
            finally
            {
                if (c != null)
                {
                    c.Close();
                }
            }
        }

        [HttpPost]
        public IActionResult Annuler(string id)
        {
            try
            {
                DemandeActe demande = new DemandeActe();
                demande.Id = id;
                GetUser().AnnulerObject(demande);   // ControleAnnule refuse si déjà payée
                MessageSucces("Demande annulée");
            }
            catch (Exception e)
            {
                TempData["Erreur"] = e.Message;
            }
            return RedirectToAction("Fiche", new { id = id });
        }

        /// <summary>Reçu imprimable (seulement pour une demande payée).</summary>
        public IActionResult Recu(string id)
        {
            DemandeActeLib demande = (DemandeActeLib)new DemandeActeLib().GetById(id, null, null);
            if (demande == null)
            {
                return NotFound();
            }
            if (!demande.EstPayee())
            {
                TempData["Erreur"] = "Pas de reçu : cette demande n'est pas payée";
                return RedirectToAction("Fiche", new { id = id });
            }
            ViewBag.MontantLettre = ChiffreLettre.ConvertRealToString(demande.Montant);
            return View(demande);
        }

        private void PreparerFormulaire()
        {
            // le formulaire général ne propose que les actes "simples" (certificats, copies…)
            List<TypeActe> simples = new List<TypeActe>();
            foreach (TypeActe t in ListeTypeActe())
            {
                if (!ServiceActe.AUnEffet(t.Code))
                {
                    simples.Add(t);
                }
            }
            ViewBag.ListeTypeActe = simples.ToArray();
            ViewBag.ListePersonne = (PersonneLib[])CGenUtil.Rechercher(new PersonneLib(), null, null, null, " order by nom, prenom");
        }

        private TypeActe[] ListeTypeActe()
        {
            return (TypeActe[])CGenUtil.Rechercher(new TypeActe(), null, null, null, " order by libelle");
        }
    }
}
