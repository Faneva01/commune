using bean;
using GestionCommune.Modeles;
using utilitaire;

namespace GestionCommune.Services
{
    /// <summary>
    /// Outils communs aux actes.
    /// Certains actes changent l'état civil ou l'adresse d'une personne : ils ne se font pas
    /// avec le formulaire général « Nouvelle demande » mais avec leur propre page.
    /// On les reconnaît à leur CODE (colonne typeacte.code).
    /// </summary>
    public class ServiceActe
    {
        public const string CodeNaissance = "NAIS_DECL";
        public const string CodeDeces = "DECES";
        public const string CodeMariage = "MARIAGE";
        public const string CodeDivorce = "DIVORCE";
        public const string CodeChangementResidence = "CHG_RES";   // arrivée, départ, ou autre fokontany
        public const string CodeChangementLogement = "CHG_LOG";    // autre logement du même fokontany

        /// <summary>
        /// Page à utiliser pour un acte qui a des conséquences, ou null pour un acte "simple"
        /// (certificat, copie, légalisation…) qui passe par le formulaire général.
        /// </summary>
        public static string PageSpeciale(string code)
        {
            if (code == CodeNaissance)
            {
                return "/EtatCivil/Naissance";
            }
            if (code == CodeDeces)
            {
                return "/EtatCivil/Deces";
            }
            if (code == CodeMariage)
            {
                return "/EtatCivil/Mariage";
            }
            if (code == CodeDivorce)
            {
                return "/EtatCivil/Divorce";
            }
            if (code == CodeChangementResidence || code == CodeChangementLogement)
            {
                return "/Personne";   // bouton « Déménager » de la fiche de la personne
            }
            return null;
        }

        public static bool AUnEffet(string code)
        {
            return PageSpeciale(code) != null;
        }

        /// <summary>Le type d'acte qui a ce code (erreur claire s'il a été supprimé du catalogue).</summary>
        public static TypeActe GetTypeActe(string code, ApjConnection c)
        {
            string apresWhere = " and code = '" + Utilitaire.ReplaceChar(code) + "'";
            TypeActe[] liste = (TypeActe[])CGenUtil.Rechercher(new TypeActe(), null, null, c, apresWhere);
            if (liste.Length == 0)
            {
                throw new Exception("L'acte de code " + code + " n'existe pas dans les tarifs");
            }
            return liste[0];
        }

        /// <summary>
        /// Crée la demande (à payer) d'un acte à partir de son code, dans la transaction "c".
        /// idLogement : logement à retenir pour les recettes ; null = logement actuel du bénéficiaire.
        /// </summary>
        public static DemandeActe CreerDemande(string code, string idDemandeur, string idBeneficiaire,
            string idLogement, string remarque, string refUser, ApjConnection c)
        {
            DemandeActe demande = new DemandeActe();
            demande.IdTypeActe = GetTypeActe(code, c).Id;
            demande.IdDemandeur = idDemandeur;
            demande.IdBeneficiaire = idBeneficiaire;
            demande.DateDemande = DateTime.Today;
            demande.IdLogement = idLogement;
            demande.Remarque = remarque;
            demande.Etat = 1;
            demande.Iduser = refUser;
            demande.CreateObject(refUser, c);   // Controler : montant = prix de l'acte
            return demande;
        }

        /// <summary>Personne obligatoire : la charge ou lève une erreur avec le rôle ("le père", "le défunt"…).</summary>
        public static Personne GetPersonne(string id, string role, ApjConnection c)
        {
            if (id == null || id == "")
            {
                throw new Exception("Choisissez " + role);
            }
            Personne personne = (Personne)new Personne().GetById(id, null, c);
            if (personne == null)
            {
                throw new Exception("Personne introuvable pour " + role + " : " + id);
            }
            return personne;
        }
    }
}
