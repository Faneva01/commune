using System.Text;

namespace fichiers
{
    /// <summary>Équivalent de <c>fichiers.Lecture</c> : lit un fichier texte ISO-8859-1 ligne par ligne.</summary>
    public class Lecture
    {
        public Lecture() { }

        public static List<string> LireFichier(string chemin)
        {
            if (chemin == null || chemin == "") throw new Exception("Chemin invalide");
            // NOTE portage : Java garde le flux dans des champs statiques (non thread-safe) ; ici flux local.
            return new List<string>(File.ReadAllLines(chemin, Encoding.Latin1));
        }
    }
}
