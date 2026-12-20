using bean;
using utilitaire;

namespace mg.cnaps.configuration
{
    /// <summary>
    /// Équivalent de <c>mg.cnaps.configuration.Configuration</c> : paramètre applicatif (table <c>configuration</c>)
    /// lu au login. En mode "modif", valmin, valmax, desce et daty sont obligatoires.
    /// </summary>
    public class Configuration : ClassMAPTable
    {
        private string valmin;
        private string valmax;
        private string desce;
        private string remarque;
        private DateTime? daty;
        private string typeconfig;

        public string Id { get; set; }
        public string Compte_credit { get; set; }

        public string Valmin
        {
            get => Utilitaire.ChampNull(valmin);
            set => valmin = Obligatoire(value, "Valeur minimale vide");
        }

        public string Valmax
        {
            get => Utilitaire.ChampNull(valmax);
            set => valmax = Obligatoire(value, "Valeur maximale vide");
        }

        public string Desce
        {
            get => Utilitaire.ChampNull(desce);
            set => desce = Obligatoire(value, "Description vide");
        }

        public string Remarque { get => Utilitaire.ChampNull(remarque); set => remarque = value; }

        public DateTime? Daty
        {
            get => daty;
            set
            {
                if (GetMode() != "modif") { daty = value; return; }
                if (value == null) throw new Exception("Date vide");
                daty = value;
            }
        }

        public string Typeconfig { get => Utilitaire.ChampNull(typeconfig); set => typeconfig = value; }

        public Configuration()
        {
            SetNomTable("configuration");
        }

        public Configuration(string valmin, string valmax, string desce, string remarque, DateTime? daty, string typeconfig)
        {
            SetNomTable("configuration");
            Valmin = valmin;
            Valmax = valmax;
            Desce = desce;
            Remarque = remarque;
            Daty = daty;
            Typeconfig = typeconfig;
        }

        private string Obligatoire(string valeur, string message)
        {
            if (GetMode() != "modif") return valeur;
            if (valeur == null || valeur.Equals("", StringComparison.OrdinalIgnoreCase)) throw new Exception(message);
            return valeur;
        }

        public override void ConstruirePK(ApjConnection c)
        {
            PreparePk("CONF", "getSeqConfiguration");
            Id = MakePK(c);
        }

        public override string GetTuppleID() => Id;

        public override string GetAttributIDName() => "id";
    }
}
