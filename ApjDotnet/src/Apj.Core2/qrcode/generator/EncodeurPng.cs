using System.IO.Compression;
using System.Text;
using ZXing;
using ZXing.QrCode;

namespace qrcode.generator
{
    /// <summary>
    /// Aide au portage (sans équivalent Java) : remplace <c>BufferedImage</c> + <c>ImageIO.write(…, "png", …)</c>.
    /// Encode une image noir et blanc en PNG (niveaux de gris 8 bits) sans dépendance externe.
    /// </summary>
    public static class EncodeurPng
    {
        private static readonly uint[] tableCrc = CreerTableCrc();

        /// <summary>
        /// Dessine la matrice QR comme le faisait <c>paint(Graphics)</c> en Java et renvoie le PNG.
        /// Le pixel (x, y) est noir si <c>matrice[y, x]</c> : Java appelait <c>fillRect(j, i)</c> pour <c>get(i, j)</c>,
        /// l'image est donc la transposée de la matrice (lisible : les lecteurs QR gèrent le code miroir).
        /// </summary>
        public static byte[] RendreQr(string texte, int taille)
        {
            var matrice = new QRCodeWriter().encode(texte, BarcodeFormat.QR_CODE, taille, taille);
            var noir = new bool[taille, taille];
            for (int i = 0; i < matrice.Width && i < taille; i++)
                for (int j = 0; j < matrice.Height && j < taille; j++)
                    if (matrice[i, j]) noir[j, i] = true; // noir[x, y]
            return Encoder(noir, taille, taille);
        }

        /// <param name="noir">noir[x, y] : vrai = pixel noir, faux = blanc</param>
        public static byte[] Encoder(bool[,] noir, int largeur, int hauteur)
        {
            // données brutes : un octet de filtre (0) par ligne puis un octet de gris par pixel
            var brut = new byte[hauteur * (largeur + 1)];
            for (int y = 0; y < hauteur; y++)
            {
                int debut = y * (largeur + 1);
                brut[debut] = 0;
                for (int x = 0; x < largeur; x++) brut[debut + 1 + x] = noir[x, y] ? (byte)0 : (byte)255;
            }
            byte[] compresse;
            using (var ms = new MemoryStream())
            {
                using (var z = new ZLibStream(ms, CompressionLevel.Optimal, true)) z.Write(brut, 0, brut.Length);
                compresse = ms.ToArray();
            }
            using var png = new MemoryStream();
            png.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, 0, 8);
            var ihdr = new byte[13];
            EcrireEntier(ihdr, 0, (uint)largeur);
            EcrireEntier(ihdr, 4, (uint)hauteur);
            ihdr[8] = 8;  // profondeur 8 bits
            ihdr[9] = 0;  // niveaux de gris
            ihdr[10] = 0; ihdr[11] = 0; ihdr[12] = 0;
            EcrireBloc(png, "IHDR", ihdr);
            EcrireBloc(png, "IDAT", compresse);
            EcrireBloc(png, "IEND", Array.Empty<byte>());
            return png.ToArray();
        }

        private static void EcrireBloc(Stream s, string type, byte[] donnees)
        {
            var longueur = new byte[4];
            EcrireEntier(longueur, 0, (uint)donnees.Length);
            s.Write(longueur, 0, 4);
            var typeOctets = Encoding.ASCII.GetBytes(type);
            s.Write(typeOctets, 0, 4);
            s.Write(donnees, 0, donnees.Length);
            uint crc = 0xFFFFFFFFu;
            crc = Crc(crc, typeOctets);
            crc = Crc(crc, donnees);
            var fin = new byte[4];
            EcrireEntier(fin, 0, crc ^ 0xFFFFFFFFu);
            s.Write(fin, 0, 4);
        }

        private static uint Crc(uint crc, byte[] octets)
        {
            foreach (var b in octets) crc = tableCrc[(crc ^ b) & 0xFF] ^ (crc >> 8);
            return crc;
        }

        private static uint[] CreerTableCrc()
        {
            var t = new uint[256];
            for (uint n = 0; n < 256; n++)
            {
                uint c = n;
                for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
                t[n] = c;
            }
            return t;
        }

        private static void EcrireEntier(byte[] tampon, int position, uint valeur)
        {
            tampon[position] = (byte)(valeur >> 24);
            tampon[position + 1] = (byte)(valeur >> 16);
            tampon[position + 2] = (byte)(valeur >> 8);
            tampon[position + 3] = (byte)valeur;
        }
    }
}
