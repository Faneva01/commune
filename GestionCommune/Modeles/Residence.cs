using bean;
using utilitaire;

namespace GestionCommune.Modeles
{
    /// <summary>
    /// Une période pendant laquelle une personne habite un logement. Table RESIDENCE.
    /// DateSortie vide = la personne y habite encore (résidence active).
    /// Toutes les lignes sont gardées : c'est l'historique de la personne.
    /// </summary>
    public class Residence : ClassMAPTable
    {
        public string Id { get; set; }
        public string IdPersonne { get; set; }
        public string IdLogement { get; set; }
        public DateTime? DateEntree { get; set; }
        public DateTime? DateSortie { get; set; }
        public string Motif { get; set; }

        public Residence()
        {
            SetNomTable("RESIDENCE");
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
            PreparePk("RES", "getseqresidence");
            Id = MakePK(c);
        }

        public override void Controler(ApjConnection c)
        {
            if (IdPersonne == null || IdPersonne == "")
            {
                throw new Exception("La personne est obligatoire");
            }
            if (IdLogement == null || IdLogement == "")
            {
                throw new Exception("Le logement est obligatoire");
            }
            if (DateEntree == null)
            {
                throw new Exception("La date d'entrée est obligatoire");
            }
            if (DateSortie != null && DateSortie < DateEntree)
            {
                throw new Exception("La date de sortie doit être après la date d'entrée");
            }
        }

        public bool EstActive()
        {
            return DateSortie == null;
        }
    }

    /// <summary>Résidence avec nom de la personne, lot et fokontany (vue RESIDENCE_LIB).</summary>
    public class ResidenceLib : Residence
    {
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Lot { get; set; }
        public string IdFokontany { get; set; }
        public string NomFokontany { get; set; }

        public ResidenceLib()
        {
            SetNomTable("RESIDENCE_LIB");
        }
    }
}
