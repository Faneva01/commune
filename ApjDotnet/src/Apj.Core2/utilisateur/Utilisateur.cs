using bean;
using utilitaire;

namespace utilisateur
{
    /// <summary>
    /// Équivalent de <c>utilisateur.Utilisateur</c> : compte utilisateur (table <c>utilisateur</c>),
    /// avec <c>refuser</c> en texte (contrairement à <c>historique.MapUtilisateur</c> où c'est un entier).
    /// </summary>
    public class Utilisateur : ClassMAPTable
    {
        public string Refuser { get; set; }
        public string Loginuser { get; set; }
        public string Pwduser { get; set; }
        public string Idrole { get; set; }
        public string Nomuser { get; set; }
        public string Teluser { get; set; }

        public Utilisateur()
        {
            SetNomTable("utilisateur");
        }

        public Utilisateur(string loginuser, string pwduser, string idrole, string nomuser, string teluser)
        {
            // NOTE portage : le constructeur Java ne fixe pas la table ; ajouté pour la cohérence.
            SetNomTable("utilisateur");
            Loginuser = loginuser;
            Pwduser = pwduser;
            Idrole = idrole;
            Nomuser = nomuser;
            Teluser = teluser;
        }

        public override string GetTuppleID() => Refuser;

        public override string GetAttributIDName() => "refuser";

        /// <summary>
        /// Comme en Java : bascule sur la table <c>user_bo</c> avant de générer la clé (préfixe USER).
        /// </summary>
        public override void ConstruirePK(ApjConnection c)
        {
            SetNomTable("user_bo");
            PreparePk("USER", "getSeqUtilisateur");
            Refuser = MakePK(c);
        }
    }
}
