using bean;

namespace mg.cnaps.commun
{
    /// <summary>
    /// Équivalent de <c>mg.cnaps.commun.Constante</c> : constantes métier du projet CNAPS livrées dans le jar
    /// (identifiants de direction, types de carte, véhicules, services…). Conservées telles quelles.
    /// </summary>
    public class Constante
    {
        private const string dr_siege = "DR42";
        private const string dr_abrev = "42";
        private const string id_classe = "CLS0016";
        public const string idtype_carte_prepaye = "1";
        public const string idtype_carte_postpaye = "2";
        public const string idtype_carte_fille = "3";
        public const string idtype_carte_mere = "4";
        public const string ovModePaiementCheque = "MP12";
        public const string ovModePaiementEspece = "MP1";
        public static string idJovenna = "1";
        public const string idLiquidite = "1";
        public const string idBesoinFormation = "FTD2";
        public const string idDemandeIndividuelle = "FTD2";
        public const string listeIdArticleVehicule = "'TP000056','TP000024','TP000034','TP000044'";
        public const string idEntretienVehiculeInterne = "0";
        public const string libelleEntretienVehiculeInterne = "Interne";
        public const string idEntretienVehiculeExterne = "1";
        public const string libelleEntretienVehiculeExterne = "Externe";
        public const string CODE_SERVICE_FORMATION = "6030";
        public const string CODE_SERVICE_FORMATION2 = "6050";
        public const string CODE_SERVICE_PERSONNEL = "6000";
        public const string CODE_SERVICE_PERSONNEL2 = "6010";
        public const string ID_TYPE_MOUVEMENT_VEHICULE_CNAPS = "TYM001";
        public const string ID_ETAT_VEHICULE_DISPONIBLE = "0";
        public const string ID_ETAT_VEHICULE_EN_MAINTENANCE = "1";
        public const string ID_ETAT_VEHICULE_EN_DEPLACEMENT = "2";
        public const string ID_ETAT_VEHICULE_VENDU = "3";
        public const string ID_ETAT_VEHICULE_NON_DISPONIBLE = "4";
        public const string ID_IMMO_CATEGORIE_MATERIEL_ROULANT = "CAT000010";
        public const int diffJourRelance = 9;

        public static string GetId_classe() => id_classe;
        public static string GetDr_abrev() => dr_abrev;
        public static string GetDr_siege() => dr_siege;
        public static string GetIdJovenna() => idJovenna;
        public static void SetIdJovenna(string valeur) => idJovenna = valeur;

        /// <summary>Les 12 mois (id "1".."12", val "Janvier".."Decembre", desce "").</summary>
        public static TypeObjet[] GetMoisTous()
        {
            var noms = new[] { "Janvier", "Fevrier", "Mars", "Avril", "Mai", "Juin", "Juillet", "Aout",
                "Septembre", "Octobre", "Novembre", "Decembre" };
            var mois = new TypeObjet[12];
            for (int i = 0; i < 12; i++) mois[i] = new TypeObjet((i + 1).ToString(), noms[i], "");
            return mois;
        }
    }
}
