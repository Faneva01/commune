using bean;
using constante;
using GestionCommune.Services;
using utilitaire;

namespace GestionCommune.Modeles
{
    /// <summary>
    /// Une demande d'acte. Table DEMANDEACTE.
    /// Hérite de ClassEtat (APJ) : la colonne ETAT donne le cycle de vie
    ///   1  = créée, à payer
    ///   11 = payée (le "visa" APJ)
    ///   0  = annulée
    /// </summary>
    public class DemandeActe : ClassEtat
    {
        public string Id { get; set; }
        public string IdTypeActe { get; set; }
        public string IdDemandeur { get; set; }
        public string IdBeneficiaire { get; set; }
        public DateTime? DateDemande { get; set; }
        public double Montant { get; set; }
        public string IdLogement { get; set; }
        public string Remarque { get; set; }
        // Etat et Iduser sont hérités de ClassEtat / ClassUser

        public DemandeActe()
        {
            SetNomTable("DEMANDEACTE");
        }

        public override string GetAttributIDName()
        {
            return "id";
        }

        public override string GetTuppleID()
        {
            return Id;
        }

        public override void ConstruirePK(ApjConnection c)
        {
            PreparePk("DAC", "getseqdemandeacte");
            Id = MakePK(c);
        }

        /// <summary>
        /// Contrôles avant l'enregistrement de la demande, et valeurs calculées :
        ///  - le montant = prix actuel de l'acte ;
        ///  - le logement = logement actuel du bénéficiaire (vide s'il n'habite pas la commune).
        /// </summary>
        public override void Controler(ApjConnection c)
        {
            if (IdTypeActe == null || IdTypeActe == "")
            {
                throw new Exception("Choisissez l'acte demandé");
            }
            if (IdDemandeur == null || IdDemandeur == "")
            {
                throw new Exception("Le demandeur est obligatoire");
            }
            if (IdBeneficiaire == null || IdBeneficiaire == "")
            {
                throw new Exception("Le bénéficiaire est obligatoire");
            }
            if (DateDemande == null)
            {
                DateDemande = DateTime.Today;
            }
            if (DateDemande > DateTime.Today)
            {
                throw new Exception("La date de demande ne peut pas être dans le futur");
            }

            // prix de l'acte au moment de la demande
            TypeActe type = (TypeActe)new TypeActe().GetById(IdTypeActe, null, c);
            if (type == null)
            {
                throw new Exception("Acte inconnu : " + IdTypeActe);
            }
            Montant = type.Prix;

            // logement retenu pour les recettes : s'il n'est pas imposé (cas d'un déménagement),
            // c'est le logement du bénéficiaire au moment de la demande
            if (IdLogement == null || IdLogement == "")
            {
                Residence residence = ServiceResidence.GetResidenceActive(IdBeneficiaire, c);
                if (residence != null)
                {
                    IdLogement = residence.IdLogement;
                }
                else
                {
                    IdLogement = null;
                }
            }
        }

        /// <summary>On ne peut plus annuler une demande déjà payée.</summary>
        public override void ControleAnnule(ApjConnection c)
        {
            if (Etat >= ConstanteEtat.GetEtatValider())
            {
                throw new Exception("Cette demande est déjà payée : impossible de l'annuler");
            }
            if (Etat == ConstanteEtat.GetEtatAnnuler())
            {
                throw new Exception("Cette demande est déjà annulée");
            }
            // un acte qui a déjà changé l'état civil (naissance, décès, mariage…) n'est pas annulable
            TypeActe type = (TypeActe)new TypeActe().GetById(IdTypeActe, null, c);
            if (type != null && ServiceActe.AUnEffet(type.Code))
            {
                throw new Exception("« " + type.Libelle + " » a déjà été appliqué à l'état civil : cette demande ne peut pas être annulée");
            }
        }

        public bool EstAPayer()
        {
            return Etat == ConstanteEtat.GetEtatCreer();
        }

        public bool EstPayee()
        {
            return Etat == ConstanteEtat.GetEtatValider();
        }
    }

    /// <summary>Demande avec tous les libellés (vue DEMANDEACTE_LIB).</summary>
    public class DemandeActeLib : DemandeActe
    {
        public string CodeActe { get; set; }
        public string LibelleActe { get; set; }
        public string NomDemandeur { get; set; }
        public string NomBeneficiaire { get; set; }
        public string Lot { get; set; }
        public string IdFokontany { get; set; }
        public string NomFokontany { get; set; }
        public string IdPaiement { get; set; }
        public DateTime? DatePaiement { get; set; }
        public string ModePaiement { get; set; }
        public string EtatLib { get; set; }

        public DemandeActeLib()
        {
            SetNomTable("DEMANDEACTE_LIB");
        }
    }
}
