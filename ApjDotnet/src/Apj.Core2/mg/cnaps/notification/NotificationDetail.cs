using bean;
using utilitaire;

namespace mg.cnaps.notification
{
    /// <summary>
    /// Équivalent de <c>mg.cnaps.notification.NotificationDetail</c> : destinataire d'une notification
    /// (table notif_detail), clé NFD + getSeqNOTIFDETAIL.
    /// </summary>
    public class NotificationDetail : ClassMAPTable
    {
        private string iduser;

        public string Id { get; set; }
        public string Idnotif { get; set; }
        public string Refuser { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Idobjet { get; set; }

        /// <summary>En mode "modif", "id/libelle" ne garde que la partie avant le "/".</summary>
        public string Iduser
        {
            get => iduser;
            set => iduser = NotificationMessage.PartieAvantSlash(this, value);
        }

        public NotificationDetail()
        {
            SetNomTable("notif_detail");
        }

        public override string GetTuppleID() => Id;
        public override string GetAttributIDName() => "id";

        public override void ConstruirePK(ApjConnection c)
        {
            PreparePk("NFD", "getSeqNOTIFDETAIL");
            Id = MakePK(c);
        }
    }
}
