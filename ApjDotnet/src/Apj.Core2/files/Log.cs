namespace files
{
    /// <summary>
    /// Équivalent de <c>files.Log</c> : journal console activable (<c>Afficher</c> / <c>Masquer</c>).
    /// Comportement Java conservé : <c>Log_</c> n'écrit que si l'affichage est actif, <c>SetLog</c> seulement s'il est masqué,
    /// <c>LogFile</c> ne fait rien.
    /// </summary>
    public sealed class Log
    {
        internal int numero = 0;

        /// <summary>1 = affiché (valeur initiale), 0 = masqué.</summary>
        public static byte afficherTemoin = 1;

        public Log() { }

        /// <summary>Équivalent de <c>log(String)</c> (renommé : un membre ne peut pas porter le nom de sa classe en C#).</summary>
        public static void Log_(string message)
        {
            if (afficherTemoin == 1) Console.WriteLine(" Log :" + message);
        }

        public static void SetLog(string message)
        {
            if (afficherTemoin != 1) Console.WriteLine(" -" + message);
        }

        public static void Afficher() => afficherTemoin = 1;

        public static void Masquer() => afficherTemoin = 0;

        public static void LogFile(string message) { }
    }
}
