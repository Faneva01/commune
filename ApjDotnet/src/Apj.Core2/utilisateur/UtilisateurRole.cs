using bean;

namespace utilisateur
{
    /// <summary>
    /// Équivalent de <c>utilisateur.UtilisateurRole</c> : vue <c>utilisateurrole</c>, l'utilisateur avec son rang,
    /// son service, sa direction et son établissement.
    /// </summary>
    public class UtilisateurRole : ClassMAPTable
    {
        public int Rang { get; set; }
        public int Refuser { get; set; }
        public string Loginuser { get; set; }
        public string Pwduser { get; set; }
        public string Direction { get; set; }
        public string Service { get; set; }
        public string CodeEtablissement { get; set; }
        public string Idrole { get; set; }
        public string Nomuser { get; set; }
        public string Teluser { get; set; }
        public string Adruser { get; set; }

        public UtilisateurRole()
        {
            SetNomTable("utilisateurrole");
        }

        public override string GetTuppleID() => Refuser + "";

        public override string GetAttributIDName() => "refuser";
    }
}
