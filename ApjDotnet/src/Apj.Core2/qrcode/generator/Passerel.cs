namespace qrcode.generator
{
    /// <summary>
    /// Équivalent de <c>qrcode.generator.Passerel</c> : choisit le générateur (chiffré ou simple) et renvoie l'image PNG
    /// (null si le texte est vide).
    /// </summary>
    public class Passerel
    {
        private bool isCrypt = false;
        private GeneratorQrCode g;
        private SimpleGenerator sg;

        public string Texte { get; set; } = "";

        public Passerel() { }

        public Passerel(string texte, bool crypte)
        {
            Texte = texte;
            isCrypt = crypte;
        }

        public bool GetCrypt() => isCrypt;
        public void SetCrypt(bool valeur) => isCrypt = valeur;

        public byte[] Generate()
        {
            if (Texte.Equals("")) return null;
            if (!isCrypt)
            {
                sg = new SimpleGenerator(Texte);
                return sg.CreateImages();
            }
            g = new GeneratorQrCode(Texte);
            return g.CreateImages();
        }
    }
}
