using bean;
using utilitaire;

namespace utilisateur
{
    /// <summary>
    /// Équivalent de <c>utilisateur.Action</c> : action pouvant faire l'objet d'une restriction
    /// (table <c>action</c> : id, val, desce).
    /// </summary>
    public class Action : ClassMAPTable
    {
        public string Id { get; set; }
        public string Val { get; set; }
        public string Desce { get; set; }

        public Action()
        {
            // NOTE portage : le constructeur Java ne fixe pas la table (seul construirePK le fait) ;
            // sans cela une recherche viserait la table "utilisateur.Action".
            SetNomTable("action");
        }

        public override void ConstruirePK(ApjConnection c)
        {
            SetNomTable("action");
            PreparePk("ACT", "SEQ_ACT");
            Id = MakePK(c);
        }

        public override string GetTuppleID() => Id;

        public override string GetAttributIDName() => "id";
    }
}
