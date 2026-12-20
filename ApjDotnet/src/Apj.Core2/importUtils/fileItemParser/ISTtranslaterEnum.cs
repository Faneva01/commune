using importUtils.inputStreamTranslater;
using importUtils.inputStreamTranslater.imp;

namespace importUtils.fileItemParser
{
    /// <summary>
    /// Équivalent de l'énumération Java <c>importUtils.fileItemParser.ISTtranslaterEnum</c> :
    /// extension de fichier → traducteur. Un enum C# ne porte pas de données : classe à instances fixes.
    /// </summary>
    public sealed class ISTtranslaterEnum
    {
        public static readonly ISTtranslaterEnum XLS = new ISTtranslaterEnum("XLS", "xls", new XlsTranslater());
        public static readonly ISTtranslaterEnum XLSX = new ISTtranslaterEnum("XLSX", "xlsx", new XlsTranslater());

        private static readonly ISTtranslaterEnum[] valeurs = { XLS, XLSX };

        private readonly string nom;
        private readonly string type;
        private readonly InputStreamTranslater parser;

        private ISTtranslaterEnum(string nom, string type, InputStreamTranslater parser)
        {
            this.nom = nom;
            this.type = type;
            this.parser = parser;
        }

        public static ISTtranslaterEnum[] Values() => (ISTtranslaterEnum[])valeurs.Clone();

        public static ISTtranslaterEnum ValueOf(string nom) =>
            valeurs.FirstOrDefault(v => v.nom == nom) ?? throw new ArgumentException("No enum constant " + nom);

        public InputStreamTranslater Parser() => parser;

        public string Type() => type;

        public override string ToString() => nom;
    }
}
