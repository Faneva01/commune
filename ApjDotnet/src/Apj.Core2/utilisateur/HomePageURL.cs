using bean;
using utilitaire;

namespace utilisateur
{
    /// <summary>
    /// Équivalent de <c>utilisateur.HomePageURL</c> : page d'accueil par rôle / service / direction
    /// (table <c>USERHOMEPAGE</c>).
    /// </summary>
    public class HomePageURL : ClassMAPTable
    {
        public string Id { get; set; }
        public string Codeservice { get; set; }
        public string Urlpage { get; set; }
        public string Idrole { get; set; }
        public string Codedir { get; set; }

        public HomePageURL()
        {
            SetNomTable("USERHOMEPAGE");
        }

        public override string GetTuppleID() => Id;

        public override string GetAttributIDName() => "id";

        public override void ConstruirePK(ApjConnection c)
        {
            PreparePk("UHP", "getSeqHomePageURL");
            Id = MakePK(c);
        }
    }
}
