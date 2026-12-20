using bean;
using utilitaire;

namespace mg.spat
{
    /// <summary>
    /// Équivalent de <c>mg.spat.AttacherFichier</c> : fichier joint à un objet (table ATTACHER_FICHIER :
    /// id, chemin, libelle, mere). Clé ATT + séquence GETSEQ_ATTACHER_FICHIER.
    /// </summary>
    public class AttacherFichier : ClassMAPTable
    {
        public string Id { get; set; }
        public string Chemin { get; set; }
        public string Libelle { get; set; }
        public string Mere { get; set; }

        public AttacherFichier()
        {
            SetNomTable("ATTACHER_FICHIER");
        }

        public override void ConstruirePK(ApjConnection c)
        {
            PreparePk("ATT", "GETSEQ_ATTACHER_FICHIER");
            Id = MakePK(c);
        }

        public override string GetTuppleID() => Id;
        public override string GetAttributIDName() => "id";
    }
}
