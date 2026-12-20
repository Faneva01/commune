using affichage;
using bean;
using importUtils.fileItemParser;
using importUtils.importable;
using utilitaire;

namespace importUtils
{
    /// <summary>
    /// Équivalent de <c>importUtils.Importer</c> : importe un fichier Excel ligne par ligne ; chaque ligne
    /// devient une copie de l'objet <see cref="Importable"/> (une <c>ClassMAPTable</c>) créée par <c>CreateObject</c>.
    /// Toutes les insertions utilisent la connexion fournie (la transaction est gérée par l'appelant).
    /// </summary>
    public class Importer
    {
        public void ImportFile(Importable modele, FileItem fichier, string refUser, ApjConnection c)
        {
            var parser = new FileItemParser();
            string[] champs = modele.ImportedFields();
            var lignes = parser.Parse(fichier, champs, modele.WithHeader());
            for (int i = 0; i < lignes.Count; i++)
            {
                Importable copie = modele.Duplicate();
                copie.BuildSelf(lignes[i], c);
                ((ClassMAPTable)copie).CreateObject(refUser, c);
            }
        }
    }
}
