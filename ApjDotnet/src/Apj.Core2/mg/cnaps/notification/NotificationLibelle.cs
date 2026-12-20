using bean;

namespace mg.cnaps.notification
{
    /// <summary>
    /// Équivalent de <c>mg.cnaps.notification.NotificationLibelle</c> : vue de lecture des notifications
    /// avec libellés (NOTIFICATION_LIBELLE2). Lecture seule : pas de construirePK.
    /// </summary>
    public class NotificationLibelle : ClassEtat
    {
        private string iduser_recevant;

        public string Id { get; set; }
        public string Objet { get; set; }
        public string Message { get; set; }
        public string Expediteur { get; set; }
        public string Idobjet { get; set; }
        public string Idpers { get; set; }
        public string Idservice { get; set; }
        public string Iddirection { get; set; }
        public int Priorite { get; set; }
        public int Classee { get; set; }
        public string Lien { get; set; }
        public DateTime? Daty { get; set; }
        public string Destinataire { get; set; }

        /// <summary>En mode "modif", "id/libelle" ne garde que la partie avant le "/".</summary>
        public string Iduser_recevant
        {
            get => iduser_recevant;
            set => iduser_recevant = NotificationMessage.PartieAvantSlash(this, value);
        }

        public NotificationLibelle()
        {
            SetNomTable("NOTIFICATION_LIBELLE2");
        }

        public override string GetTuppleID() => Id;
        public override string GetAttributIDName() => "id";
    }
}
