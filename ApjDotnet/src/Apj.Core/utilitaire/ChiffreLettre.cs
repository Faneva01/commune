using System.Text;

namespace utilitaire
{
    /// <summary>
    /// Équivalent de <c>utilitaire.ChiffreLettre</c> : écrit un montant en toutes lettres (français),
    /// utilisé pour les « Arrêté le présent état à la somme de … ».
    /// </summary>
    public static class ChiffreLettre
    {
        private static readonly string[] unites =
        {
            "zéro", "un", "deux", "trois", "quatre", "cinq", "six", "sept", "huit", "neuf", "dix",
            "onze", "douze", "treize", "quatorze", "quinze", "seize", "dix-sept", "dix-huit", "dix-neuf"
        };

        private static readonly string[] dizaines =
            { "", "", "vingt", "trente", "quarante", "cinquante", "soixante", "soixante", "quatre-vingt", "quatre-vingt" };

        /// <summary>Partie entière + éventuellement « virgule » et les centimes (2 décimales).</summary>
        public static string ConvertRealToString(double montant)
        {
            var negatif = montant < 0;
            montant = Math.Abs(Math.Round(montant, 2));
            long entier = (long)Math.Floor(montant);
            int decimales = (int)Math.Round((montant - entier) * 100);
            var sb = new StringBuilder();
            if (negatif) sb.Append("moins ");
            sb.Append(ConvertirEntier(entier));
            if (decimales > 0) sb.Append(" virgule ").Append(ConvertirEntier(decimales));
            return sb.ToString();
        }

        public static string ConvertirEntier(long n)
        {
            if (n == 0) return unites[0];
            var parties = new List<string>();
            long milliards = n / 1_000_000_000; n %= 1_000_000_000;
            long millions = n / 1_000_000; n %= 1_000_000;
            long milliers = n / 1000; long reste = n % 1000;

            if (milliards > 0) parties.Add(Centaines((int)milliards, false) + (milliards > 1 ? " milliards" : " milliard"));
            if (millions > 0) parties.Add(Centaines((int)millions, false) + (millions > 1 ? " millions" : " million"));
            if (milliers > 0) parties.Add(milliers == 1 ? "mille" : Centaines((int)milliers, true) + " mille");
            if (reste > 0) parties.Add(Centaines((int)reste, false));
            return string.Join(" ", parties);
        }

        /// <param name="devantMille">« deux cent mille » : pas de s à cent / quatre-vingt devant mille.</param>
        private static string Centaines(int n, bool devantMille)
        {
            int c = n / 100, r = n % 100;
            var sb = new StringBuilder();
            if (c > 0)
            {
                if (c > 1) sb.Append(unites[c]).Append(' ');
                sb.Append("cent");
                if (c > 1 && r == 0 && !devantMille) sb.Append('s');
            }
            if (r > 0)
            {
                if (sb.Length > 0) sb.Append(' ');
                sb.Append(Dizaines(r, devantMille));
            }
            return sb.ToString();
        }

        private static string Dizaines(int n, bool devantMille)
        {
            if (n < 20) return unites[n];
            int d = n / 10, u = n % 10;
            if (d == 7 || d == 9) u += 10; // soixante-dix, quatre-vingt-dix
            var baseD = dizaines[d];
            if (u == 0) return baseD + (d == 8 && !devantMille ? "s" : "");
            if ((u == 1 || u == 11) && d != 8 && d != 9) return baseD + " et " + unites[u];
            return baseD + "-" + unites[u];
        }
    }
}
