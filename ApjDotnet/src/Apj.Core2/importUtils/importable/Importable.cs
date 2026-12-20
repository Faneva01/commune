using utilitaire;

namespace importUtils.importable
{
    /// <summary>
    /// Équivalent de l'interface <c>importUtils.importable.Importable</c> : une classe métier (une
    /// <c>bean.ClassMAPTable</c>) qui sait se construire depuis une ligne d'un fichier importé.
    /// Nom Java conservé (sans préfixe I).
    /// </summary>
    public interface Importable
    {
        /// <summary>Remplit l'objet depuis une ligne (colonne → valeur texte).</summary>
        void BuildSelf(Dictionary<string, string> ligne, ApjConnection c);

        /// <summary>Colonnes attendues dans le fichier (dans l'ordre si pas d'en-tête).</summary>
        string[] ImportedFields();

        /// <summary>Nouvelle instance vierge (une par ligne importée).</summary>
        Importable Duplicate();

        /// <summary>Vrai si la première ligne du fichier est un en-tête.</summary>
        bool WithHeader();
    }
}
