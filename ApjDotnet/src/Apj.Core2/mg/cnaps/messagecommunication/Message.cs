using bean;
using utilitaire;

namespace mg.cnaps.messagecommunication
{
    /// <summary>
    /// Équivalent de <c>mg.cnaps.messagecommunication.Message</c> : message de la messagerie interne
    /// (table <c>message</c>). Les getters texte renvoient "" au lieu de null.
    /// </summary>
    public class Message : ClassMAPTable
    {
        private string idconversation;
        private string sender;
        private string receiver;
        private string msg;
        private string statut;

        public string Id { get; set; }
        public string Idconversation { get => Utilitaire.ChampNull(idconversation); set => idconversation = value; }
        public string Sender { get => Utilitaire.ChampNull(sender); set => sender = value; }
        public string Receiver { get => Utilitaire.ChampNull(receiver); set => receiver = value; }
        public string Msg { get => Utilitaire.ChampNull(msg); set => msg = value; }
        /// <summary>java.sql.Timestamp.</summary>
        public DateTime? Dateheure { get; set; }
        public string Statut { get => Utilitaire.ChampNull(statut); set => statut = value; }

        public Message()
        {
            SetNomTable("message");
        }

        public override string GetTuppleID() => Id;

        public override string GetAttributIDName() => "id";

        public override void ConstruirePK(ApjConnection c)
        {
            PreparePk("MSG", "getSeqmessage");
            Id = MakePK(c);
        }
    }
}
