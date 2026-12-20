using importUtils.inputStreamTranslater.imp;
using NPOI.XSSF.UserModel;
using qrcode.generator;
using utilitaire;
using web.servlet;
using Xunit;
using ZXing;
using ZXing.Common;

namespace Apj.Tests
{
    /// <summary>Tests des classes d'apj-core2 qui ne demandent pas de base Oracle.</summary>
    public class Core2Tests
    {
        [Fact]
        public void Binarizer_ecrit_en_base_2()
        {
            Assert.Equal("1101", new qrcode.generator.Binarizer(13).ToBin());
        }

        [Fact]
        public void QrCode_png_relisible()
        {
            var dossier = Path.Combine(Path.GetTempPath(), "apj-qr-" + Guid.NewGuid().ToString("N")) + Path.DirectorySeparatorChar;
            Directory.CreateDirectory(dossier);
            File.WriteAllBytes(dossier + "logo.jpg", new byte[] { 1 }); // exigé comme en Java, jamais dessiné
            PropertiesLoader.Initialiser(new Dictionary<string, string> { ["cdnQrCode"] = dossier });
            configuration.CynthiaConf.properties = null;

            var png = new SimpleGenerator("ACT000123").CreateImages();

            Assert.Equal(new byte[] { 0x89, 0x50, 0x4E, 0x47 }, png.Take(4).ToArray());
            var (largeur, hauteur, pixels) = DecoderPng.Lire(png);
            var source = new RGBLuminanceSource(pixels, largeur, hauteur, RGBLuminanceSource.BitmapFormat.Gray8);
            var resultat = new MultiFormatReader().decode(new BinaryBitmap(new HybridBinarizer(source)));
            Assert.Equal("ACT000123", resultat.Text);
        }

        [Fact]
        public void Import_excel_par_entete()
        {
            using var classeur = new XSSFWorkbook();
            var feuille = classeur.CreateSheet("habitants");
            var entete = feuille.CreateRow(0);
            entete.CreateCell(0).SetCellValue("prenom");
            entete.CreateCell(1).SetCellValue("nom");
            var ligne = feuille.CreateRow(1);
            ligne.CreateCell(0).SetCellValue("Faly");
            ligne.CreateCell(1).SetCellValue("Rakoto");
            using var ms = new MemoryStream();
            classeur.Write(ms, true);
            ms.Position = 0;

            var lignes = new XlsTranslater().Translate(ms, new[] { "nom", "prenom" }, true);

            Assert.Single(lignes);
            Assert.Equal("Rakoto", lignes[0]["nom"]);
            Assert.Equal("Faly", lignes[0]["prenom"]);
        }

        [Fact]
        public void Bas_de_page_avec_somme_en_lettres()
        {
            var html = UtilitaireFormat.GenerateBasPage(3, 1500);
            Assert.Contains("mille cinq cents", html);
        }
    }

    /// <summary>Décodeur PNG minimal (8 bits, gris ou RVB, sans entrelacement) pour relire le QR code produit.</summary>
    internal static class DecoderPng
    {
        public static (int largeur, int hauteur, byte[] gris) Lire(byte[] png)
        {
            int pos = 8, largeur = 0, hauteur = 0, typeCouleur = 0;
            var idat = new MemoryStream();
            while (pos < png.Length)
            {
                int longueur = (png[pos] << 24) | (png[pos + 1] << 16) | (png[pos + 2] << 8) | png[pos + 3];
                var type = System.Text.Encoding.ASCII.GetString(png, pos + 4, 4);
                if (type == "IHDR")
                {
                    largeur = (png[pos + 8] << 24) | (png[pos + 9] << 16) | (png[pos + 10] << 8) | png[pos + 11];
                    hauteur = (png[pos + 12] << 24) | (png[pos + 13] << 16) | (png[pos + 14] << 8) | png[pos + 15];
                    typeCouleur = png[pos + 17];
                }
                else if (type == "IDAT") idat.Write(png, pos + 8, longueur);
                pos += 12 + longueur;
            }
            idat.Position = 0;
            using var z = new System.IO.Compression.ZLibStream(idat, System.IO.Compression.CompressionMode.Decompress);
            var brut = new MemoryStream();
            z.CopyTo(brut);
            var donnees = brut.ToArray();
            int octetsParPixel = typeCouleur == 2 ? 3 : typeCouleur == 6 ? 4 : 1;
            int pas = largeur * octetsParPixel;
            var precedent = new byte[pas];
            var gris = new byte[largeur * hauteur];
            for (int y = 0; y < hauteur; y++)
            {
                int filtre = donnees[y * (pas + 1)];
                var ligne = new byte[pas];
                Array.Copy(donnees, y * (pas + 1) + 1, ligne, 0, pas);
                for (int i = 0; i < pas; i++)
                {
                    int a = i >= octetsParPixel ? ligne[i - octetsParPixel] : 0, b = precedent[i], c = i >= octetsParPixel ? precedent[i - octetsParPixel] : 0;
                    int p = a + b - c, pa = Math.Abs(p - a), pb = Math.Abs(p - b), pc = Math.Abs(p - c);
                    int pred = filtre switch { 1 => a, 2 => b, 3 => (a + b) / 2, 4 => pa <= pb && pa <= pc ? a : pb <= pc ? b : c, _ => 0 };
                    ligne[i] = (byte)(ligne[i] + pred);
                }
                for (int x = 0; x < largeur; x++) gris[y * largeur + x] = ligne[x * octetsParPixel];
                precedent = ligne;
            }
            return (largeur, hauteur, gris);
        }
    }
}
