using bean;
using utilitaire;

namespace responsable
{
    /// <summary>Équivalent de <c>responsable.Responsable</c> : table de référence <c>RESPONSABLE</c> (id, nom).</summary>
    public class Responsable : ClassMAPTable
    {
        public string Id { get; set; }
        public string Nom { get; set; }

        public Responsable()
        {
            SetNomTable("RESPONSABLE");
        }

        public override void ConstruirePK(ApjConnection c)
        {
            SetNomTable("RESPONSABLE");
            PreparePk("RESP", "getseqresponsable");
            Id = MakePK(c);
        }

        public override string GetTuppleID() => Id;

        public override string GetAttributIDName() => "id";
    }
}
