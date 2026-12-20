using bean;
using utilitaire;

namespace reporting
{
    /// <summary>
    /// Équivalent de <c>reporting.ServeurPDF</c> : suivi des documents générés sur le serveur de fichiers
    /// (table SERVEUR_PDF_CNAPS). <c>nom_objet</c> = type de document, <c>idobjet</c> = objet source,
    /// <c>etat</c> = état/année selon l'usage, <c>remarque</c> = compteur (numéro séquentiel) en texte.
    /// Clé PEX + getSeqServeurPdfCnaps.
    /// </summary>
    public class ServeurPDF : ClassEtat
    {
        public string Id { get; set; }
        public string Nom_objet { get; set; }
        public string Idobjet { get; set; }
        public string Remarque { get; set; }

        public ServeurPDF()
        {
            SetNomTable("SERVEUR_PDF_CNAPS");
        }

        public ServeurPDF(string id, string nom_objet, string idobjet)
        {
            Id = id;
            Nom_objet = nom_objet;
            Idobjet = idobjet;
            SetNomTable("SERVEUR_PDF_CNAPS");
        }

        public ServeurPDF(string nom_objet, string idobjet)
        {
            Nom_objet = nom_objet;
            Idobjet = idobjet;
            SetNomTable("SERVEUR_PDF_CNAPS");
        }

        public ServeurPDF(string id, string nom_objet, string idobjet, string remarque)
        {
            Id = id;
            Nom_objet = nom_objet;
            Idobjet = idobjet;
            Remarque = remarque;
            SetNomTable("SERVEUR_PDF_CNAPS");
        }

        public override string GetTuppleID() => Id;
        public override string GetAttributIDName() => "id";

        public override void ConstruirePK(ApjConnection c)
        {
            PreparePk("PEX", "getSeqServeurPdfCnaps");
            Id = MakePK(c);
        }
    }
}
