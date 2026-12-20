using configuration;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;

namespace qrcode.generator
{
    /// <summary>
    /// Équivalent de <c>qrcode.generator.GeneratorQrCode</c> : QR code au texte <b>chiffré</b> (chaque caractère c devient (c - \x27A\x27)^13 mod 899, valeurs séparées par des virgules), image 300×300.
    /// <para>NOTE portage : en Java la classe hérite de <c>javax.swing.JPanel</c> et dessine dans <c>paint(Graphics)</c> ;
    /// Swing n'existe pas en .NET : l'image est produite directement en PNG (byte[]) par <see cref="EncodeurPng"/>.
    /// Le fond est blanc (en Java : couleur par défaut du JPanel au premier dessin).</para>
    /// </summary>
    public class GeneratorQrCode
    {
        private const int Taille = 300;
        private string text = "";
        /// <summary>
        /// Octets de {cdnQrCode}logo.jpg. NOTE portage : en Java le logo est lu (erreur s'il manque) mais n'est jamais
        /// dessiné ; même comportement ici (aucun décodeur JPEG nécessaire).
        /// </summary>
        private byte[] image;
        internal Dictionary<string, string> prop;

        /// <summary>Dossier CDN des QR codes (clé cdnQrCode d'apj.properties).</summary>
        public string Qrcode { get; set; }

        public GeneratorQrCode()
        {
            prop = CynthiaConf.Load();
            Qrcode = CynthiaConf.GetProperty("cdnQrCode");
        }

        public GeneratorQrCode(string texte)
        {
            prop = CynthiaConf.Load();
            Qrcode = CynthiaConf.GetProperty("cdnQrCode");
            text = Cryptee(texte);
            try
            {
                image = File.ReadAllBytes(Qrcode + "logo.jpg");
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e);
                throw new Exception(e.Message);
            }
        }

        public int GetWidth() => Taille;
        public int GetHeight() => Taille;

        public BitMatrix GenerationQR(string texte, int taille) =>
            new QRCodeWriter().encode(texte, BarcodeFormat.QR_CODE, taille, taille);

        /// <summary>Chiffre chaque caractère : Cryptage(c - 'A', 13, 899), résultats séparés par « , ».</summary>
        public string Cryptee(string texte)
        {
            string resultat = "";
            for (int i = 0; i < texte.Length; i++)
            {
                var c = new Cryptage(texte[i] - 65, 13, 899);
                if (i == texte.Length - 1) resultat = resultat + "" + c.Calculate();
                else resultat = resultat + "" + c.Calculate() + ",";
            }
            return resultat;
        }

        /// <summary>Écrit l'image PNG dans <paramref name="chemin"/> (erreur journalisée, comme en Java).</summary>
        public void CreateImage(string chemin)
        {
            try
            {
                File.WriteAllBytes(chemin, CreateImages());
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e);
            }
        }

        /// <summary>L'image du QR code au format PNG (BufferedImage en Java).</summary>
        public byte[] CreateImages() => EncodeurPng.RendreQr(text, Taille);
    }
}
