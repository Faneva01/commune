using bean;
using utilitaire;

namespace utilisateur
{
    /// <summary>
    /// Équivalent de <c>utilisateur.Role</c> : rôle applicatif (table <c>roles</c> : idrole, descrole, rang).
    /// Le rang pilote les droits du framework (voir doc 19).
    /// </summary>
    public class Role : ClassMAPTable
    {
        public string Idrole { get; set; }
        public string Descrole { get; set; }
        public int Rang { get; set; }

        public Role()
        {
            SetNomTable("roles");
        }

        public override void ConstruirePK(ApjConnection c)
        {
            SetNomTable("roles");
            PreparePk("ROL", "getSeqRoles");
            Idrole = MakePK(c);
        }

        public override string GetTuppleID() => Idrole;

        public override string GetAttributIDName() => "idrole";
    }
}
