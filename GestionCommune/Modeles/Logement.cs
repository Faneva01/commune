using bean;
using utilitaire;

namespace GestionCommune.Modeles
{
    /// <summary>Un logement (identifié par son LOT). Table LOGEMENT.</summary>
    public class Logement : ClassMAPTable
    {
        public string Id { get; set; }
        public string Lot { get; set; }
        public string IdFokontany { get; set; }
        public string Adresse { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public Logement()
        {
            SetNomTable("LOGEMENT");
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
            PreparePk("LOG", "getseqlogement");
            Id = MakePK(c);
        }

        public override void Controler(ApjConnection c)
        {
            if (Lot == null || Lot.Trim() == "")
            {
                throw new Exception("Le LOT est obligatoire");
            }
            if (IdFokontany == null || IdFokontany == "")
            {
                throw new Exception("Choisissez le fokontany du logement");
            }
        }

        public override void ControlerUpdate(ApjConnection c)
        {
            Controler(c);
        }

        public bool AUneLocalisation()
        {
            return Latitude != null && Longitude != null;
        }
    }

    /// <summary>
    /// Logement avec les libellés pour l'affichage (vue LOGEMENT_LIB).
    /// Hérite de Logement : on garde toutes les colonnes et on ajoute celles de la vue.
    /// </summary>
    public class LogementLib : Logement
    {
        public string NomFokontany { get; set; }
        public int NbHabitants { get; set; }

        public LogementLib()
        {
            SetNomTable("LOGEMENT_LIB");
        }
    }
}
