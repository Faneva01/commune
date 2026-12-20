using affichage;
using importUtils.inputStreamTranslater;

namespace importUtils.fileItemParser
{
    /// <summary>
    /// Équivalent de <c>importUtils.fileItemParser.FileItemParser</c> : choisit le traducteur selon
    /// l'extension du fichier envoyé (xls, xlsx) et renvoie ses lignes.
    /// </summary>
    public class FileItemParser
    {
        private static readonly Dictionary<string, InputStreamTranslater> CONTEXT = new();

        static FileItemParser()
        {
            foreach (var t in ISTtranslaterEnum.Values()) CONTEXT[t.Type()] = t.Parser();
        }

        public List<Dictionary<string, string>> Parse(FileItem fichier, string[] champs, bool avecEntete)
        {
            string nomFichier = fichier.GetName();
            Console.WriteLine("filename" + nomFichier);
            var morceaux = nomFichier.Split('.');
            string extension = morceaux[morceaux.Length - 1];
            Console.WriteLine("extension" + extension);
            // NOTE portage : en Java une extension inconnue (ou en majuscules) donnait un NullPointerException.
            if (!CONTEXT.TryGetValue(extension, out var traducteur))
                throw new Exception("Format de fichier non pris en charge : " + extension);
            return traducteur.Translate(fichier.GetInputStream(), champs, avecEntete);
        }
    }
}
