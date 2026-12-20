namespace constante
{
    /// <summary>Équivalent de <c>constante.ConstanteEtat</c> : valeurs de la colonne <c>etat</c>.</summary>
    public static class ConstanteEtat
    {
        public const int etatNotificationLue = 1;
        public const int etatNotificationNonLue = 0;
        public const int etatProforma = 8;
        public const int etatPlanifie = 17;

        private const int etatAnnuler = 0;
        private const int etatCreer = 1;
        private const int etatInterviewe = 7;
        private const int etatCloture = 9;
        private const int etatRejeter = 10;
        private const int etatValider = 11;
        private const int etatPayer = 19;
        private const int etatLivraison = 20;

        public static int GetEtatAnnuler() => etatAnnuler;
        public static int GetEtatCreer() => etatCreer;
        public static int GetEtatInterviewe() => etatInterviewe;
        public static int GetEtatProforma() => etatProforma;
        public static int GetEtatCloture() => etatCloture;
        public static int GetEtatRejeter() => etatRejeter;
        public static int GetEtatValider() => etatValider;
        public static int GetEtatPlanifie() => etatPlanifie;
        public static int GetEtatPayer() => etatPayer;
        public static int GetEtatLivraison() => etatLivraison;
    }
}
