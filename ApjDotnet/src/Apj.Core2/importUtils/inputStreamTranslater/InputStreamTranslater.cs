namespace importUtils.inputStreamTranslater
{
    /// <summary>
    /// Équivalent de l'interface <c>importUtils.inputStreamTranslater.InputStreamTranslater</c> :
    /// convertit le contenu d'un fichier en lignes (nom de colonne → valeur). Nom Java conservé.
    /// </summary>
    public interface InputStreamTranslater
    {
        List<Dictionary<string, string>> Translate(Stream flux, string[] champs, bool avecEntete);
    }
}
