using bean;
using constante;
using GestionCommune.Modeles;
using utilitaire;

namespace GestionCommune.Services
{
    /// <summary>
    /// Encaissement d'une demande d'acte.
    /// Payer = créer un PAIEMENT (la recette, avec son numéro de reçu)
    ///       + passer la demande à l'état 11 (payée).
    /// Les deux se font avec la même connexion "c", donc dans la même transaction.
    /// </summary>
    public class ServicePaiement
    {
        public static Paiement Payer(string idDemande, DateTime datePaiement, string modePaiement,
            string refUser, ApjConnection c)
        {
            DemandeActe demande = (DemandeActe)new DemandeActe().GetById(idDemande, null, c);
            if (demande == null)
            {
                throw new Exception("Demande introuvable : " + idDemande);
            }
            if (demande.Etat == ConstanteEtat.GetEtatAnnuler())
            {
                throw new Exception("Cette demande est annulée : elle ne peut pas être payée");
            }
            if (demande.Etat >= ConstanteEtat.GetEtatValider())
            {
                throw new Exception("Cette demande est déjà payée");
            }
            if (datePaiement < demande.DateDemande)
            {
                throw new Exception("La date de paiement est avant la date de la demande ("
                    + Utilitaire.FormatterDaty(demande.DateDemande) + ")");
            }

            // 1. la recette
            Paiement paiement = new Paiement();
            paiement.IdDemande = demande.Id;
            paiement.DatePaiement = datePaiement;
            paiement.Montant = demande.Montant;      // le montant fixé à la demande
            paiement.ModePaiement = modePaiement;
            paiement.Iduser = refUser;
            paiement.CreateObject(refUser, c);       // Controler + clé PAI000xxx + INSERT + historique

            // 2. la demande passe à l'état "payée" (visa APJ : état 11)
            demande.ValiderObject(refUser, c);

            return paiement;
        }

        /// <summary>Le paiement d'une demande, ou null si elle n'est pas payée.</summary>
        public static Paiement GetPaiement(string idDemande, ApjConnection c)
        {
            string apresWhere = " and iddemande = '" + Utilitaire.ReplaceChar(idDemande) + "'";
            Paiement[] liste = (Paiement[])CGenUtil.Rechercher(new Paiement(), null, null, c, apresWhere);
            if (liste.Length == 0)
            {
                return null;
            }
            return liste[0];
        }

        /// <summary>Demandes où la personne est demandeur OU bénéficiaire (fiche personne).</summary>
        public static DemandeActeLib[] GetDemandesPersonne(string idPersonne, ApjConnection c)
        {
            string id = Utilitaire.ReplaceChar(idPersonne);
            string apresWhere = " and (iddemandeur = '" + id + "' or idbeneficiaire = '" + id + "')"
                + " order by datedemande desc, id desc";
            return (DemandeActeLib[])CGenUtil.Rechercher(new DemandeActeLib(), null, null, c, apresWhere);
        }
    }
}
