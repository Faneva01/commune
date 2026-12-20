using bean;
using GestionCommune.Modeles;
using utilitaire;

namespace GestionCommune.Services
{
    /// <summary>
    /// Règles sur les résidences :
    ///  - une personne a au plus UN logement actif (date de sortie vide) ;
    ///  - un déménagement ferme la résidence actuelle et en ouvre une nouvelle ;
    ///  - rien n'est supprimé : les anciennes résidences forment l'historique.
    ///
    /// Toutes les méthodes reçoivent la connexion "c" : c'est elle qui porte la transaction
    /// (règle APJ : une seule connexion par transaction, passée à toutes les méthodes).
    /// </summary>
    public class ServiceResidence
    {
        /// <summary>Résidence actuelle de la personne, ou null si elle n'habite pas la commune.</summary>
        public static Residence GetResidenceActive(string idPersonne, ApjConnection c)
        {
            Residence critere = new Residence();
            string apresWhere = " and idpersonne = '" + Utilitaire.ReplaceChar(idPersonne) + "' and datesortie is null";
            Residence[] liste = (Residence[])CGenUtil.Rechercher(critere, null, null, c, apresWhere);
            if (liste.Length == 0)
            {
                return null;
            }
            return liste[0];
        }

        /// <summary>Historique complet d'une personne (de la plus récente à la plus ancienne).</summary>
        public static ResidenceLib[] GetHistorique(string idPersonne, ApjConnection c)
        {
            ResidenceLib critere = new ResidenceLib();
            string apresWhere = " and idpersonne = '" + Utilitaire.ReplaceChar(idPersonne) + "' order by dateentree desc";
            return (ResidenceLib[])CGenUtil.Rechercher(critere, null, null, c, apresWhere);
        }

        /// <summary>Habitants actuels d'un logement.</summary>
        public static ResidenceLib[] GetHabitants(string idLogement, ApjConnection c)
        {
            ResidenceLib critere = new ResidenceLib();
            string apresWhere = " and idlogement = '" + Utilitaire.ReplaceChar(idLogement) + "' and datesortie is null order by nom, prenom";
            return (ResidenceLib[])CGenUtil.Rechercher(critere, null, null, c, apresWhere);
        }

        /// <summary>
        /// Installe une personne dans un logement (première installation ou retour dans la commune).
        /// Refusé si la personne a déjà un logement actif : il faut alors déménager.
        /// </summary>
        public static Residence Emmenager(string idPersonne, string idLogement, DateTime dateEntree, string motif,
            string refUser, ApjConnection c)
        {
            Residence actuelle = GetResidenceActive(idPersonne, c);
            if (actuelle != null)
            {
                throw new Exception("Cette personne a déjà un logement. Utilisez « Déménager ».");
            }
            Personne personne = (Personne)new Personne().GetById(idPersonne, null, c);
            if (personne != null && personne.EstDecede())
            {
                throw new Exception("Cette personne est décédée : elle ne peut pas emménager");
            }

            Residence nouvelle = new Residence();
            nouvelle.IdPersonne = idPersonne;
            nouvelle.IdLogement = idLogement;
            nouvelle.DateEntree = dateEntree;
            nouvelle.Motif = motif;
            nouvelle.CreateObject(refUser, c);   // Controler + clé RES000xxx + INSERT + historique APJ
            return nouvelle;
        }

        /// <summary>
        /// Déménagement : ferme la résidence actuelle à la date donnée.
        /// Si idNouveauLogement est vide, la personne quitte la commune (elle devient inactive).
        /// Sinon une nouvelle résidence commence le même jour.
        /// </summary>
        public static void Demenager(string idPersonne, string idNouveauLogement, DateTime date, string motif,
            string refUser, ApjConnection c)
        {
            Residence actuelle = GetResidenceActive(idPersonne, c);
            if (actuelle == null)
            {
                throw new Exception("Cette personne n'a pas de logement actuel dans la commune");
            }
            if (date < actuelle.DateEntree)
            {
                throw new Exception("La date de déménagement est avant la date d'entrée dans le logement actuel ("
                    + Utilitaire.FormatterDaty(actuelle.DateEntree) + ")");
            }
            if (actuelle.IdLogement == idNouveauLogement)
            {
                throw new Exception("La personne habite déjà ce logement");
            }

            // 1. fermer l'ancienne résidence
            actuelle.DateSortie = date;
            actuelle.UpdateToTableWithHisto(refUser, c);

            // 2. ouvrir la nouvelle (sauf départ de la commune)
            if (idNouveauLogement != null && idNouveauLogement != "")
            {
                Emmenager(idPersonne, idNouveauLogement, date, motif, refUser, c);
            }
        }
    }
}
