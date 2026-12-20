using bean;
using utilitaire;

namespace GestionCommune.Modeles
{
    /// <summary>Un acte délivré par la commune et son prix. Table TYPEACTE.</summary>
    public class TypeActe : ClassMAPTable
    {
        public string Id { get; set; }
        public string Code { get; set; }
        public string Libelle { get; set; }
        public double Prix { get; set; }
        public string Description { get; set; }

        public TypeActe()
        {
            SetNomTable("TYPEACTE");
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
            PreparePk("TAC", "getseqtypeacte");
            Id = MakePK(c);
        }

        public override void Controler(ApjConnection c)
        {
            if (Code == null || Code.Trim() == "")
            {
                throw new Exception("Le code de l'acte est obligatoire");
            }
            if (Libelle == null || Libelle.Trim() == "")
            {
                throw new Exception("Le libellé de l'acte est obligatoire");
            }
            if (Prix <= 0)
            {
                throw new Exception("Chaque acte est payant : le prix doit être supérieur à 0");
            }
            Code = Code.Trim().ToUpper();
        }

        public override void ControlerUpdate(ApjConnection c)
        {
            Controler(c);
        }
    }
}
