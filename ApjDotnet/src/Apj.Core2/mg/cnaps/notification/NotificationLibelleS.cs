namespace mg.cnaps.notification
{
    /// <summary>
    /// Équivalent de <c>mg.cnaps.notification.NotificationLibelleS</c> : variante de <see cref="NotificationLibelle"/>
    /// sur la vue NOTIFICATION_LIBELLE3 (libellé de sous-prestation + heure).
    /// </summary>
    public class NotificationLibelleS : NotificationLibelle
    {
        public string Sous_prestation_libelle { get; set; }
        public string Heure { get; set; }

        public NotificationLibelleS()
        {
            SetNomTable("NOTIFICATION_LIBELLE3");
        }
    }
}
