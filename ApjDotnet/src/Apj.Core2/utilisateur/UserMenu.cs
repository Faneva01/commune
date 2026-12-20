using bean;
using utilitaire;

namespace utilisateur
{
    /// <summary>
    /// Équivalent de <c>utilisateur.UserMenu</c> : droit d'accès à une entrée de menu (table <c>usermenu</c>)
    /// pour un utilisateur (<c>refuser</c>, "*" = tous), un rôle, un service ou une direction.
    /// <c>interdit</c> : 0/NULL = autorisé, 1 = interdit.
    /// </summary>
    public class UserMenu : ClassMAPTable
    {
        public string Id { get; set; }
        public string Idrole { get; set; }
        public string Idmenu { get; set; }
        public string Codeservice { get; set; }
        public string Codedir { get; set; }
        public int Interdit { get; set; }
        public string Refuser { get; set; }

        public UserMenu(string idrole, string idmenu, string codeservice, string codedir, int interdit, string refuser)
        {
            // NOTE portage : ce constructeur Java ne fixe pas la table (seul construirePK le fait).
            SetNomTable("usermenu");
            Idrole = idrole;
            Idmenu = idmenu;
            Codeservice = codeservice;
            Codedir = codedir;
            Interdit = interdit;
            Refuser = refuser;
        }

        public UserMenu()
        {
            SetNomTable("usermenu");
        }

        public override void ConstruirePK(ApjConnection c)
        {
            SetNomTable("usermenu");
            PreparePk("MEN", "getSeqUserMenu");
            Id = MakePK(c);
        }

        public override string GetTuppleID() => Id;

        public override string GetAttributIDName() => "id";
    }
}
