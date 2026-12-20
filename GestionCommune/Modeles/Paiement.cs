using bean;
using utilitaire;

namespace GestionCommune.Modeles
{
    /// <summary>L'encaissement d'une demande d'acte : une recette de la commune. Table PAIEMENT.</summary>
    public class Paiement : ClassMAPTable
    {
        // modes de paiement acceptés
        public static readonly string[] Modes = { "ESPECES", "MOBILE MONEY", "CHEQUE" };

        public string Id { get; set; }              // sert aussi de numéro de reçu
        public string IdDemande { get; set; }
        public DateTime? DatePaiement { get; set; }
        public double Montant { get; set; }
        public string ModePaiement { get; set; }
        public string Iduser { get; set; }

        public Paiement()
        {
            SetNomTable("PAIEMENT");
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
            PreparePk("PAI", "getseqpaiement");
            Id = MakePK(c);
        }

        public override void Controler(ApjConnection c)
        {
            if (DatePaiement == null)
            {
                throw new Exception("La date de paiement est obligatoire");
            }
            if (DatePaiement > DateTime.Today)
            {
                throw new Exception("La date de paiement ne peut pas être dans le futur");
            }
            if (Montant <= 0)
            {
                throw new Exception("Le montant doit être supérieur à 0");
            }
            bool modeValide = false;
            foreach (string mode in Modes)
            {
                if (mode == ModePaiement)
                {
                    modeValide = true;
                }
            }
            if (!modeValide)
            {
                throw new Exception("Mode de paiement invalide");
            }
        }
    }

    /// <summary>
    /// Une ligne de statistique du tableau de bord (résultat d'un GROUP BY).
    /// Ce n'est pas une table : on la remplit avec une requête SQL libre (CGenUtil.Rechercher).
    /// </summary>
    public class StatRecette : ClassMAPTable
    {
        public string Libelle { get; set; }
        public double Montant { get; set; }
        public int Nombre { get; set; }

        public StatRecette()
        {
            SetNomTable("RECETTE_LIB");
        }

        public override string GetAttributIDName()
        {
            return "libelle";
        }

        public override string GetTuppleID()
        {
            return Libelle;
        }
    }
}
