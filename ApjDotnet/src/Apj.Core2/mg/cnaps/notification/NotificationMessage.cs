using bean;
using utilitaire;

namespace mg.cnaps.notification
{
    /// <summary>
    /// Équivalent de <c>mg.cnaps.notification.NotificationMessage</c> : une notification (table NOTIFICATION),
    /// clé NOTIF + getSeqNotification. Les colonnes <c>iduser</c>, <c>direction</c>, <c>service</c> et <c>etat</c>
    /// sont héritées de <see cref="ClassEtat"/>.
    /// </summary>
    public class NotificationMessage : ClassEtat
    {
        private string idobjet;
        private string iduser_recevant;

        public string Id { get; set; }
        public string Message { get; set; }
        public DateTime? Daty { get; set; }
        public string Objet { get; set; }
        public string Destinataire { get; set; }
        public string Lien { get; set; }
        public int Priorite { get; set; }
        public int Classee { get; set; }
        public string Heure { get; set; }
        public string Prestation { get; set; }

        /// <summary>En mode "modif", "id/libelle" ne garde que la partie avant le "/".</summary>
        public string Iduser_recevant
        {
            get => iduser_recevant;
            set => iduser_recevant = PartieAvantSlash(this, value);
        }

        /// <summary>Obligatoire : vide refusé, null refusé en mode "modif".</summary>
        public string Idobjet
        {
            get => idobjet;
            set
            {
                if ((GetMode() == "modif" && value == null) || (value != null && value.Length == 0))
                    throw new Exception("Le champ id objet ne doit pas etre vide");
                idobjet = value;
            }
        }

        public NotificationMessage()
        {
            SetNomTable("NOTIFICATION");
        }

        public override void ConstruirePK(ApjConnection c)
        {
            PreparePk("NOTIF", "getSeqNotification");
            Id = MakePK(c);
        }

        public override string GetTuppleID() => Id;
        public override string GetAttributIDName() => "id";

        /// <summary>
        /// Règle commune aux classes de notification : en mode "modif", une valeur "X/Y" (valeur d'autocomplete)
        /// est réduite à "X".
        /// </summary>
        internal static string PartieAvantSlash(ClassMAPTable o, string valeur)
        {
            if (o.GetMode() == "modif" && valeur != null && valeur.Contains('/'))
            {
                var morceaux = Utilitaire.Split(valeur, "/");
                // NOTE portage : Java lève ArrayIndexOutOfBounds si la valeur ne contient que des "/".
                return morceaux.Length > 0 ? morceaux[0] : "";
            }
            return valeur;
        }
    }
}
