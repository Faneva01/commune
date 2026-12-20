namespace qrcode.generator
{
    /// <summary>
    /// Équivalent de <c>qrcode.generator.Cryptage</c> : exponentiation modulaire « carré et multiplication »
    /// (M^E mod N, façon RSA jouet) utilisée pour chiffrer le texte des QR codes « cryptés ».
    /// </summary>
    public class Cryptage
    {
        public int M;
        public int E;
        public int N;

        public Cryptage(int m, int e, int n)
        {
            M = m; E = e; N = n;
        }

        public int Calculate()
        {
            int r = 1;
            string bin = new Binarizer(E).ToBin();
            int longueur = bin.Length;
            for (int i = 0; i < longueur; i++)
            {
                if (bin[i] == '0') r = Puissance(r, 2) % N;
                else r = Puissance(r, 2) * M % N;
            }
            return r;
        }

        private int Puissance(int a, int b)
        {
            int r = 1;
            if (a == 0) return 0;
            if (b == 0) return 1;
            for (int i = 0; i < b; i++) r *= a;
            return r;
        }
    }
}
