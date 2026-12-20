using bean;
using utilitaire;

namespace mg.cnaps.utilisateur
{
    /// <summary>
    /// Équivalent de <c>mg.cnaps.utilisateur.CNAPSUser</c> : rattachement d'un utilisateur à un service et à une
    /// direction régionale (table <c>cnaps_user</c>). Requis par le menu dynamique (<c>menu.MenuDynamique.GetElementMenu</c>).
    /// Les getters renvoient "" au lieu de null (<c>Utilitaire.champNull</c>), comme en Java.
    /// </summary>
    public class CNAPSUser : ClassMAPTable
    {
        private string code_dr;
        private string user_init;
        private string agent_mo;
        private string agent_disponible;
        private string username;
        private string code_service;
        private string id_utilisateur;

        public string Id { get; set; }
        public string Code_dr { get => Utilitaire.ChampNull(code_dr); set => code_dr = value; }
        public string User_init { get => Utilitaire.ChampNull(user_init); set => user_init = value; }
        public string Agent_mo { get => Utilitaire.ChampNull(agent_mo); set => agent_mo = value; }
        public string Agent_disponible { get => Utilitaire.ChampNull(agent_disponible); set => agent_disponible = value; }
        public string Username { get => Utilitaire.ChampNull(username); set => username = value; }
        public string Code_service { get => Utilitaire.ChampNull(code_service); set => code_service = value; }
        public string Id_utilisateur { get => Utilitaire.ChampNull(id_utilisateur); set => id_utilisateur = value; }

        public CNAPSUser(string code_dr, string user_init, string agent_mo, string agent_disponible, string username,
            string code_service, string id_utilisateur)
        {
            this.code_dr = code_dr;
            this.user_init = user_init;
            this.agent_mo = agent_mo;
            this.agent_disponible = agent_disponible;
            this.username = username;
            this.code_service = code_service;
            this.id_utilisateur = id_utilisateur;
            SetNomTable("cnaps_user");
        }

        public CNAPSUser(string id, string code_dr, string user_init, string agent_mo, string agent_disponible,
            string username, string code_service, string id_utilisateur)
        {
            SetNomTable("cnaps_user");
            Id = id;
            this.code_dr = code_dr;
            this.user_init = user_init;
            this.agent_mo = agent_mo;
            this.agent_disponible = agent_disponible;
            this.username = username;
            this.code_service = code_service;
            this.id_utilisateur = id_utilisateur;
        }

        public CNAPSUser()
        {
            SetNomTable("cnaps_user");
        }

        public override string GetTuppleID() => Id;

        public override string GetAttributIDName() => "id";

        public override void ConstruirePK(ApjConnection c)
        {
            PreparePk("CNP", "getSeqcnapsuser");
            Id = MakePK(c);
        }
    }
}
