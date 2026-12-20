using bean;
using utilitaire;

namespace GestionCommune.Modeles
{
    /// <summary>Un fokontany (quartier) de la commune. Table FOKONTANY.</summary>
    public class Fokontany : ClassMAPTable
    {
        // chaque propriété = une colonne de la table
        public string Id { get; set; }
        public string Code { get; set; }
        public string Nom { get; set; }
        public string Chef { get; set; }

        public Fokontany()
        {
            SetNomTable("FOKONTANY");
        }

        public override string GetAttributIDName()
        {
            return "id";
        }

        public override string GetTuppleID()
        {
            return Id;
        }

        // génère un identifiant du type FKT000001
        public override void ConstruirePK(ApjConnection c)
        {
            PreparePk("FKT", "getseqfokontany");
            Id = MakePK(c);
        }

        // règles vérifiées avant l'insertion
        public override void Controler(ApjConnection c)
        {
            if (Nom == null || Nom.Trim() == "")
            {
                throw new Exception("Le nom du fokontany est obligatoire");
            }
        }

        public override void ControlerUpdate(ApjConnection c)
        {
            Controler(c);
        }
    }
}
