using bean;

namespace mg.cnaps.notification
{
    /// <summary>
    /// Équivalent de <c>mg.cnaps.notification.NotifRecu</c> : notification reçue, lue dans la vue NOTIF_COMPLET
    /// (notification + destinataire).
    /// </summary>
    public class NotifRecu : ClassEtat
    {
        public DateTime? Daty { get; set; }
        public string Objet { get; set; }
        public string Message { get; set; }
        public string Direction_initiale { get; set; }
        public string Service_initiale { get; set; }
        public string Destinataire { get; set; }
        public string Lien { get; set; }
        public string Id { get; set; }
        public string Idnotif { get; set; }
        public string Refuser { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Idobjet { get; set; }

        /// <summary>
        /// Redéfinit l'<c>iduser</c> de ClassUser (comme le champ Java homonyme) :
        /// en mode "modif", "id/libelle" ne garde que la partie avant le "/".
        /// </summary>
        public new string Iduser
        {
            get => base.Iduser;
            set => base.Iduser = NotificationMessage.PartieAvantSlash(this, value);
        }

        public NotifRecu()
        {
            SetNomTable("NOTIF_COMPLET");
        }

        // NOTE portage : comme en Java, ce constructeur ne fixe pas la table (nomTable = nom de la classe).
        public NotifRecu(DateTime? daty, string objet, string message, string direction_initiale, string service_initiale,
            string destinataire, string lien, string id, string idnotif, string refuser, string nom, string prenom,
            string iduser, string idobjet)
        {
            Daty = daty;
            Objet = objet;
            Message = message;
            Direction_initiale = direction_initiale;
            Service_initiale = service_initiale;
            Destinataire = destinataire;
            Lien = lien;
            Id = id;
            Idnotif = idnotif;
            Refuser = refuser;
            Nom = nom;
            Prenom = prenom;
            Iduser = iduser;
            Idobjet = idobjet;
        }

        public override string GetTuppleID() => Id;
        public override string GetAttributIDName() => "id";
    }
}
