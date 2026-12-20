using bean;

namespace notification
{
    /// <summary>
    /// Équivalent de <c>notification.NotificationLibelle</c> : lecture des notifications dans la table NOTIFICATION
    /// (version simple, sans le préfixe mg.cnaps). Les colonnes <c>iduser</c>, <c>direction</c>, <c>service</c>
    /// (champs redéclarés en Java) sont ici celles héritées de <see cref="ClassUser"/>.
    /// </summary>
    public class NotificationLibelle : ClassEtat
    {
        public string Id { get; set; }
        public string Objet { get; set; }
        public string Message { get; set; }
        public string Destinataire { get; set; }
        public string Idobjet { get; set; }
        public string Lien { get; set; }
        public string Iduser_recevant { get; set; }
        public string Prestation { get; set; }
        public string Heure { get; set; }
        public DateTime? Daty { get; set; }
        public int Priorite { get; set; }
        public int Classee { get; set; }

        public NotificationLibelle()
        {
            SetNomTable("NOTIFICATION");
        }

        public override string GetTuppleID() => Id;
        public override string GetAttributIDName() => "id";
    }
}
