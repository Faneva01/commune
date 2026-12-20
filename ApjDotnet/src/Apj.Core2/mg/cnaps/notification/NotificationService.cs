using constante;
using historique;
using utilitaire;

namespace mg.cnaps.notification
{
    /// <summary>
    /// Équivalent de <c>mg.cnaps.notification.NotificationService</c> : création et mise à jour des notifications
    /// (<see cref="NotificationMessage"/>, état « créé »). Toutes les méthodes écrivent dans la connexion reçue :
    /// la transaction appartient à l'appelant.
    /// </summary>
    public class NotificationService
    {
        /// <summary>Heure au format de <c>java.sql.Time.toString()</c> : HH:mm:ss.</summary>
        private static string Heure(DateTime d) => d.ToString("HH:mm:ss");

        /// <summary>(iduser, objet, message, destinataire, service, direction, idobjet, lien, priorite, classee, c).</summary>
        public static void CreateNotification(string iduser, string objet, string message, string destinataire,
            string service, string direction, string idobjet, string lien, int priorite, int classee, ApjConnection c)
        {
            var maintenant = DateTime.Now;
            var n = new NotificationMessage
            {
                Daty = maintenant.Date,
                Heure = "" + Heure(maintenant)
            };
            n.Iduser = iduser;
            n.Objet = objet;
            n.Message = message;
            n.Destinataire = destinataire;
            n.Service = service;
            n.Direction = direction;
            n.Idobjet = idobjet;
            n.Lien = lien;
            n.Priorite = priorite;
            n.Classee = classee;
            n.Etat = ConstanteEtat.GetEtatCreer();
            n.ConstruirePK(c);
            n.InsertToTable(c);
        }

        /// <summary>(iduser, objet, message, destinataire, service, direction, idobjet, lien, c) → id de la notification.
        /// Le destinataire sert aussi d'<c>iduser_recevant</c>.</summary>
        public static string CreateNotification(string iduser, string objet, string message, string destinataire,
            string service, string direction, string idobjet, string lien, ApjConnection c)
        {
            var maintenant = DateTime.Now;
            var n = new NotificationMessage
            {
                Daty = maintenant.Date,
                Heure = "" + Heure(maintenant)
            };
            n.Iduser = iduser;
            n.Objet = objet;
            n.Message = message;
            n.Destinataire = destinataire;
            n.Iduser_recevant = destinataire;
            n.Service = service;
            n.Direction = direction;
            n.Idobjet = idobjet;
            n.Lien = lien;
            n.Etat = ConstanteEtat.GetEtatCreer();
            n.ConstruirePK(c);
            n.InsertToTable(c);
            return n.Id;
        }

        // NOTE portage : les surcharges suivantes lisent l'heure dans le paramètre date. En Java,
        // java.sql.Date.getHours() lève IllegalArgumentException : ces surcharges échouaient toujours.
        // Ici l'heure est la partie horaire de la date reçue.

        /// <summary>(daty, objet, message, destinataire, idobjet, lien, utilisateur, service, direction, c).</summary>
        public static void CreateNotification(DateTime? daty, string objet, string message, string destinataire,
            string idobjet, string lien, MapUtilisateur u, string service, string direction, ApjConnection c)
        {
            var n = new NotificationMessage
            {
                Daty = daty,
                Heure = "" + Heure(daty ?? DateTime.Now)
            };
            n.Objet = objet;
            n.Message = message;
            n.Idobjet = idobjet;
            n.Lien = lien;
            n.Etat = ConstanteEtat.GetEtatCreer();
            n.Iduser = u.GetTuppleID();
            n.Service = service;
            n.Direction = direction;
            n.Destinataire = destinataire;
            n.ConstruirePK(c);
            n.InsertToTable(c);
        }

        /// <summary>(daty, objet, message, destinataire, idobjet, lien, utilisateur, c) → id.</summary>
        public static string CreateNotification(DateTime? daty, string objet, string message, string destinataire,
            string idobjet, string lien, MapUtilisateur u, ApjConnection c)
        {
            var n = new NotificationMessage
            {
                Daty = daty,
                Heure = "" + Heure(daty ?? DateTime.Now)
            };
            n.Objet = objet;
            n.Message = message;
            n.Destinataire = destinataire;
            n.Idobjet = idobjet;
            n.Lien = lien;
            n.Etat = ConstanteEtat.GetEtatCreer();
            n.Iduser = u.GetTuppleID();
            n.ConstruirePK(c);
            n.InsertToTable(c);
            return n.Id;
        }

        /// <summary>(daty, objet, message, destinataire, idobjet, lien, priorite, utilisateur, c) → id.</summary>
        public static string CreateNotification(DateTime? daty, string objet, string message, string destinataire,
            string idobjet, string lien, int priorite, MapUtilisateur u, ApjConnection c)
        {
            var n = new NotificationMessage
            {
                Daty = daty,
                Heure = "" + Heure(daty ?? DateTime.Now)
            };
            n.Objet = objet;
            n.Message = message;
            n.Destinataire = destinataire;
            n.Idobjet = idobjet;
            n.Lien = lien;
            n.Priorite = priorite;
            n.Etat = ConstanteEtat.GetEtatCreer();
            n.Iduser = u.GetTuppleID();
            n.ConstruirePK(c);
            n.InsertToTable(c);
            return n.Id;
        }

        /// <summary>
        /// (daty, objet, message, destinataire, idobjet, lien, priorite, iduser, direction, service, utilisateur, c) → id.
        /// Comme en Java, <c>iduser</c> reçu écrase celui de l'utilisateur connecté.
        /// </summary>
        public static string CreateNotification(DateTime? daty, string objet, string message, string destinataire,
            string idobjet, string lien, int priorite, string iduser, string direction, string service,
            MapUtilisateur u, ApjConnection c)
        {
            var n = new NotificationMessage
            {
                Daty = daty,
                Heure = "" + Heure(daty ?? DateTime.Now)
            };
            n.Objet = objet;
            n.Message = message;
            n.Destinataire = destinataire;
            n.Idobjet = idobjet;
            n.Lien = lien;
            n.Priorite = priorite;
            n.Etat = ConstanteEtat.GetEtatCreer();
            n.Iduser = u.GetTuppleID();
            n.Iduser = iduser;
            n.Direction = direction;
            n.Service = service;
            n.ConstruirePK(c);
            n.InsertToTable(c);
            return n.Id;
        }

        /// <summary>
        /// UPDATE NOTIFICATION SET daty = aujourd'hui [, service] [, direction] [, destinataire] WHERE id = …
        /// (les valeurs vides ou null sont ignorées).
        /// </summary>
        public static void UpdateNotif(string id, string service, string direction, string destinataire, ApjConnection c)
        {
            // NOTE portage : valeurs échappées par Utilitaire.ReplaceChar (concaténées telles quelles en Java).
            var requete = " daty ='" + Utilitaire.DateDuJour() + "'";
            if (service != null && !string.Equals(service, "", StringComparison.OrdinalIgnoreCase))
                requete = requete + " , service = '" + Utilitaire.ReplaceChar(service) + "'";
            if (direction != null && !string.Equals(direction, "", StringComparison.OrdinalIgnoreCase))
                requete = requete + " , direction = '" + Utilitaire.ReplaceChar(direction) + "'";
            if (destinataire != null && !string.Equals(destinataire, "", StringComparison.OrdinalIgnoreCase))
                requete = requete + " , destinataire = '" + Utilitaire.ReplaceChar(destinataire) + "'";
            var n = new NotificationMessage();
            requete = requete + " where id = '" + Utilitaire.ReplaceChar(id) + "'";
            n.UpdateToTable(requete, c);
        }

        /// <summary>Condition de lecture des notifications : vide dans cette version du jar (aucune restriction).</summary>
        public static string ConditionLectureNotification(MapUtilisateurServiceDirection u) => "";

        /// <summary>(prestation, iduser, objet, message, destinataire, service, direction, idobjet, lien, c) → id.</summary>
        public static string CreateNotificationAccueil(string prestation, string iduser, string objet, string message,
            string destinataire, string service, string direction, string idobjet, string lien, ApjConnection c)
        {
            var n = new NotificationMessage { Daty = Utilitaire.DateDuJourSql() };
            n.Iduser = iduser;
            n.Objet = objet;
            n.Message = message;
            n.Destinataire = destinataire;
            n.Service = service;
            n.Direction = direction;
            n.Idobjet = idobjet;
            n.Lien = lien;
            n.Prestation = prestation;
            n.Etat = ConstanteEtat.GetEtatCreer();
            n.ConstruirePK(c);
            n.InsertToTable(c);
            return n.Id;
        }
    }
}
