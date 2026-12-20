using bean;
using utilitaire;

namespace utilisateur
{
    /// <summary>
    /// Équivalent de <c>utilisateur.UtilisateurInterim</c> : intérim d'un utilisateur par un autre sur une période
    /// (table <c>UTILISATEUR_INTERIM</c>). Les setters valident les champs obligatoires en mode "modif".
    /// </summary>
    public class UtilisateurInterim : ClassEtat
    {
        private string iduser_interim;
        private string iduser_a_remplacer;
        private DateTime? daty;
        private DateTime? date_debut;

        public string Id { get; set; }

        /// <summary>
        /// Obligatoire en mode "modif". Une valeur "id/libellé" (venant d'un autocomplete) est réduite à l'id.
        /// </summary>
        public string Iduser_interim
        {
            get => iduser_interim;
            set => iduser_interim = ValiderUtilisateur(value, "Le Champs interim est obligatoire");
        }

        public string Iduser_a_remplacer
        {
            get => iduser_a_remplacer;
            set => iduser_a_remplacer = ValiderUtilisateur(value, "Le Champ a remplacer est obligatoire");
        }

        public DateTime? Daty
        {
            get => daty;
            set
            {
                if (GetMode() != "modif") { daty = value; return; }
                if (value == null) throw new Exception("Le Champs date est obligatoire");
                daty = value;
            }
        }

        public DateTime? Date_debut
        {
            get => date_debut;
            set
            {
                if (GetMode() != "modif") { date_debut = value; return; }
                if (value == null) throw new Exception("Le Champs date debut est obligatoire");
                date_debut = value;
            }
        }

        public DateTime? Date_fin { get; set; }

        public UtilisateurInterim()
        {
            SetNomTable("UTILISATEUR_INTERIM");
        }

        private string ValiderUtilisateur(string valeur, string message)
        {
            if (GetMode() != "modif") return valeur;
            if (valeur == null || valeur.Equals("", StringComparison.OrdinalIgnoreCase)) throw new Exception(message);
            if (valeur.Contains('/')) return Utilitaire.Split(valeur, "/")[0];
            return valeur;
        }

        public override void ConstruirePK(ApjConnection c)
        {
            PreparePk("UI", "getSeqUtilisateurInterim");
            Id = MakePK(c);
        }

        public override string GetTuppleID() => Id;

        public override string GetAttributIDName() => "id";
    }
}
