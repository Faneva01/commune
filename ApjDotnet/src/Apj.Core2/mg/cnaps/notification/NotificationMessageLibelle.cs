using bean;

namespace mg.cnaps.notification
{
    /// <summary>
    /// Équivalent de <c>mg.cnaps.notification.NotificationMessageLibelle</c> : vue notification_libelle
    /// (notification + expéditeur, services, direction). Lecture seule.
    /// </summary>
    public class NotificationMessageLibelle : ClassMAPTable
    {
        private string iduserRecevant;
        private string iduser;

        public string Id { get; set; }
        public string Objet_message { get; set; }
        public string Message { get; set; }
        public string Expediteur { get; set; }
        public string Direction_expediteur { get; set; }
        public string Service { get; set; }
        public string Service_destinataire { get; set; }
        public string Idobjet { get; set; }
        public int Etat { get; set; }
        public int Priorite { get; set; }
        public int Classee { get; set; }
        public string Lien { get; set; }
        public DateTime? Daty { get; set; }

        /// <summary>En mode "modif", "id/libelle" ne garde que la partie avant le "/".</summary>
        public string IDUSER_RECEVANT
        {
            get => iduserRecevant;
            set => iduserRecevant = NotificationMessage.PartieAvantSlash(this, value);
        }

        /// <summary>En mode "modif", "id/libelle" ne garde que la partie avant le "/".</summary>
        public string Iduser
        {
            get => iduser;
            set => iduser = NotificationMessage.PartieAvantSlash(this, value);
        }

        public NotificationMessageLibelle()
        {
            SetNomTable("notification_libelle");
        }

        public override string GetTuppleID() => Id;
        public override string GetAttributIDName() => "id";
    }
}
