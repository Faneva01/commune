using bean;
using GestionCommune.Modeles;
using GestionCommune.Services;
using Microsoft.AspNetCore.Mvc;
using utilitaire;

namespace GestionCommune.Controllers
{
    /// <summary>Habitants : liste, fiche, ajout (avec son logement), modification, déménagement.</summary>
    public class PersonneController : BaseController
    {
        // GET /Personne?nom=...&prenom=...&actif=1
        public IActionResult Index(string nom, string prenom, string actif)
        {
            PersonneLib critere = new PersonneLib();
            critere.Nom = nom;
            critere.Prenom = prenom;

            string apresWhere = "";
            if (actif == "1")
            {
                apresWhere = " and actif = 1";
            }
            else if (actif == "0")
            {
                apresWhere = " and actif = 0";
            }
            apresWhere = apresWhere + " order by nom, prenom";

            PersonneLib[] liste = (PersonneLib[])GetUser().GetData(critere, null, null, null, apresWhere);
            ViewBag.Nom = nom;
            ViewBag.Prenom = prenom;
            ViewBag.Actif = actif;
            return View(liste);
        }

        // GET /Personne/Fiche/PRS000001
        public IActionResult Fiche(string id)
        {
            PersonneLib personne = (PersonneLib)new PersonneLib().GetById(id, null, null);
            if (personne == null)
            {
                return NotFound();
            }
            ViewBag.Historique = ServiceResidence.GetHistorique(id, null);
            ViewBag.Demandes = ServicePaiement.GetDemandesPersonne(id, null);
            ViewBag.Proches = ServiceEtatCivil.GetProches(id, null);
            if (personne.EstActif())
            {
                ViewBag.Logement = (LogementLib)new LogementLib().GetById(personne.IdLogement, null, null);
            }
            return View(personne);
        }

        [HttpGet]
        public IActionResult Ajouter()
        {
            ViewBag.ListeLogement = ListeLogement();
            ViewBag.DateEntree = DateTime.Today.ToString("yyyy-MM-dd");
            return View(new Personne());
        }

        /// <summary>
        /// Ajout d'une personne ET de son logement dans UNE transaction :
        /// si l'installation échoue, la personne n'est pas créée non plus.
        /// </summary>
        [HttpPost]
        public IActionResult Ajouter(Personne personne, string idLogement, DateTime? dateEntree, string motif)
        {
            ApjConnection c = null;
            try
            {
                if (idLogement == null || idLogement == "")
                {
                    throw new Exception("Chaque personne doit avoir un logement : choisissez-en un");
                }
                if (dateEntree == null)
                {
                    throw new Exception("La date d'entrée dans le logement est obligatoire");
                }

                c = new UtilDB().GetConn();
                c.SetAutoCommit(false);                       // début de la transaction

                personne.CreateObject(GetRefUser(), c);       // INSERT personne
                ServiceResidence.Emmenager(personne.Id, idLogement, dateEntree.Value, motif, GetRefUser(), c);

                c.Commit();                                   // tout est enregistré
                MessageSucces("Personne " + personne.NomComplet() + " ajoutée");
                return RedirectToAction("Fiche", new { id = personne.Id });
            }
            catch (Exception e)
            {
                if (c != null)
                {
                    c.Rollback();                             // rien n'est enregistré
                }
                personne.Id = null;
                ViewBag.Erreur = e.Message;
                ViewBag.ListeLogement = ListeLogement();
                ViewBag.IdLogement = idLogement;
                ViewBag.DateEntree = dateEntree == null ? "" : dateEntree.Value.ToString("yyyy-MM-dd");
                ViewBag.Motif = motif;
                return View(personne);
            }
            finally
            {
                if (c != null)
                {
                    c.Close();
                }
            }
        }

        [HttpGet]
        public IActionResult Modifier(string id)
        {
            Personne personne = (Personne)new Personne().GetById(id, null, null);
            if (personne == null)
            {
                return NotFound();
            }
            return View(personne);
        }

        [HttpPost]
        public IActionResult Modifier(Personne personne)
        {
            try
            {
                // le formulaire ne contient pas la date de décès : on garde celle de la base
                // (elle ne change que par une déclaration de décès)
                Personne enBase = (Personne)new Personne().GetById(personne.Id, null, null);
                personne.DateDeces = enBase.DateDeces;
                GetUser().UpdateObject(personne);
                MessageSucces("Informations modifiées");
                return RedirectToAction("Fiche", new { id = personne.Id });
            }
            catch (Exception e)
            {
                ViewBag.Erreur = e.Message;
                return View(personne);
            }
        }

        /// <summary>Formulaire de déménagement (ou de retour dans la commune si la personne est inactive).</summary>
        [HttpGet]
        public IActionResult ChangerLogement(string id)
        {
            PersonneLib personne = (PersonneLib)new PersonneLib().GetById(id, null, null);
            if (personne == null)
            {
                return NotFound();
            }
            ViewBag.ListeLogement = ListeLogement();
            ViewBag.Date = DateTime.Today.ToString("yyyy-MM-dd");
            return View(personne);
        }

        [HttpPost]
        public IActionResult ChangerLogement(string id, string idLogement, DateTime? date, string motif, bool creerActe)
        {
            ApjConnection c = null;
            try
            {
                if (date == null)
                {
                    throw new Exception("La date est obligatoire");
                }

                c = new UtilDB().GetConn();
                c.SetAutoCommit(false);

                Residence actuelle = ServiceResidence.GetResidenceActive(id, c);
                string code = CodeActeChangement(actuelle, idLogement, c);
                if (actuelle == null)
                {
                    // personne inactive : elle revient habiter dans la commune
                    if (idLogement == null || idLogement == "")
                    {
                        throw new Exception("Choisissez le logement");
                    }
                    ServiceResidence.Emmenager(id, idLogement, date.Value, motif, GetRefUser(), c);
                }
                else
                {
                    // personne active : déménagement (ou départ si aucun logement choisi)
                    ServiceResidence.Demenager(id, idLogement, date.Value, motif, GetRefUser(), c);
                }

                // l'acte de changement de résidence, à payer (la personne est demandeur et bénéficiaire)
                string message = "Changement de logement enregistré";
                if (creerActe)
                {
                    string logementRecette = idLogement;          // la recette va au nouveau logement,
                    if (logementRecette == null || logementRecette == "")
                    {
                        logementRecette = actuelle.IdLogement;    // ou à l'ancien si la personne quitte la commune
                    }
                    DemandeActe demande = ServiceActe.CreerDemande(code, id, id, logementRecette, motif, GetRefUser(), c);
                    message = message + ". Acte " + demande.Id + " à payer : "
                        + Utilitaire.FormaterSansVirgule(demande.Montant) + " Ar";
                }

                c.Commit();
                MessageSucces(message);
                return RedirectToAction("Fiche", new { id = id });
            }
            catch (Exception e)
            {
                if (c != null)
                {
                    c.Rollback();
                }
                TempData["Erreur"] = e.Message;
                return RedirectToAction("ChangerLogement", new { id = id });
            }
            finally
            {
                if (c != null)
                {
                    c.Close();
                }
            }
        }

        /// <summary>
        /// Quel acte pour ce changement ?
        ///   même fokontany                       → CHG_LOG (inter-logement)
        ///   autre fokontany, arrivée ou départ   → CHG_RES (inter-fokontany / inter-commune)
        /// </summary>
        private string CodeActeChangement(Residence actuelle, string idNouveauLogement, ApjConnection c)
        {
            if (actuelle == null || idNouveauLogement == null || idNouveauLogement == "")
            {
                return ServiceActe.CodeChangementResidence;
            }
            Logement ancien = (Logement)new Logement().GetById(actuelle.IdLogement, null, c);
            Logement nouveau = (Logement)new Logement().GetById(idNouveauLogement, null, c);
            if (nouveau != null && ancien.IdFokontany == nouveau.IdFokontany)
            {
                return ServiceActe.CodeChangementLogement;
            }
            return ServiceActe.CodeChangementResidence;
        }

        private LogementLib[] ListeLogement()
        {
            return (LogementLib[])CGenUtil.Rechercher(new LogementLib(), null, null, null, " order by nomfokontany, lot");
        }
    }
}
