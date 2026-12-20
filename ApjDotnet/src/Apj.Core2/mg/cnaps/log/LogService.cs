using bean;
using utilitaire;

namespace mg.cnaps.log
{
    /// <summary>
    /// Équivalent de <c>mg.cnaps.log.LogService</c> : référentiel des services (table <c>log_service</c>)
    /// avec leur direction régionale de rattachement.
    /// </summary>
    public class LogService : ClassMAPTable
    {
        private string libelle;
        private string code_dr;
        private string dr_rattache;

        public string Id { get; set; }
        public string Libelle { get => Utilitaire.ChampNull(libelle); set => libelle = value; }

        /// <summary>En mode "modif", une chaîne vide lève « Champ Code Direction Regionale manquant ».</summary>
        public string Code_dr
        {
            get => Utilitaire.ChampNull(code_dr);
            set
            {
                if (GetMode() != "modif") { code_dr = value; return; }
                // NOTE portage : Java compare les références (valeur == ""), donc seule la chaîne vide littérale
                // déclenchait l'erreur ; ici toute chaîne vide est refusée. null reste accepté, comme en Java.
                if (value == "") throw new Exception("Champ Code Direction Regionale manquant");
                code_dr = value;
            }
        }

        public string Dr_rattache { get => Utilitaire.ChampNull(dr_rattache); set => dr_rattache = value; }
        public string Code_service { get; set; }

        public LogService()
        {
            SetNomTable("log_service");
        }

        public LogService(string libelle, string code_dr, string dr_rattache)
        {
            SetNomTable("log_service");
            Libelle = libelle;
            Code_dr = code_dr;
            Dr_rattache = dr_rattache;
        }

        public LogService(string id, string libelle, string code_dr, string dr_rattache)
        {
            SetNomTable("log_service");
            Id = id;
            Libelle = libelle;
            Code_dr = code_dr;
            Dr_rattache = dr_rattache;
        }

        public LogService(string id, string libelle, string code_dr, string dr_rattache, string code_service)
        {
            SetNomTable("log_service");
            Id = id;
            Libelle = libelle;
            Code_dr = code_dr;
            Dr_rattache = dr_rattache;
            Code_service = code_service;
        }

        public override string GetTuppleID() => Id;

        public override string GetAttributIDName() => "id";

        public override void ConstruirePK(ApjConnection c)
        {
            PreparePk("SERV", "GETSEQLOGSERVICE");
            Id = MakePK(c);
        }

        public override string GetValColLibelle() => libelle;
    }
}
