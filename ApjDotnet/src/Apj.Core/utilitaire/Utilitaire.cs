using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace utilitaire
{
    /// <summary>
    /// Sous-ensemble de <c>utilitaire.Utilitaire</c> (boîte à outils statique d'APJ) :
    /// les méthodes dont apj-core2 et l'ORM ont besoin. Formats de date APJ : <c>dd/MM/yyyy</c>.
    /// </summary>
    public static class Utilitaire
    {
        private static readonly CultureInfo inv = CultureInfo.InvariantCulture;
        public const string FormatDate = "dd/MM/yyyy";

        // ------------------------------------------------------------------ chaînes

        /// <summary>null, "null" (casse ignorée) → "" ; sinon la valeur.</summary>
        public static string ChampNull(string valeur)
        {
            if (valeur == null) return "";
            if (string.Equals(valeur, "null", StringComparison.OrdinalIgnoreCase)) return "";
            return valeur;
        }

        /// <summary>Découpe comme <c>StringTokenizer</c> : chaque caractère de <paramref name="delimiteurs"/> sépare, jetons vides ignorés.</summary>
        public static string[] Split(string texte, string delimiteurs)
        {
            if (texte == null) return Array.Empty<string>();
            return texte.Split(delimiteurs.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
        }

        /// <summary>Met la première lettre en majuscule (nom de getter/setter en Java).</summary>
        public static string ConvertDebutMajuscule(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return char.ToUpperInvariant(s[0]) + s.Substring(1);
        }

        /// <summary>Double les apostrophes (échappement d'une valeur littérale SQL).</summary>
        public static string ReplaceChar(string valeur) => valeur?.Replace("'", "''");

        /// <summary>Alias explicite de <see cref="ReplaceChar"/>.</summary>
        public static string EscapeSQLString(string valeur) => ReplaceChar(valeur);

        /// <summary>Complète un entier par des zéros à gauche : CompleterInt(6, 42) = "000042".</summary>
        public static string CompleterInt(int longueur, int nombre)
        {
            var s = nombre.ToString(inv);
            return s.Length >= longueur ? s : new string('0', longueur - s.Length) + s;
        }

        public static string CompleterInt(int longueur, string nombre)
        {
            nombre ??= "";
            return nombre.Length >= longueur ? nombre : new string('0', longueur - nombre.Length) + nombre;
        }

        // ------------------------------------------------------------------ nombres

        public static string ReplaceVirgule(string s) => s?.Replace(',', '.');

        /// <summary>Retire tout ce qui n'est ni chiffre, ni point, ni signe moins.</summary>
        public static string EnleverNonChiffre(string s) => s == null ? null : Regex.Replace(s, "[^0-9.\\-]", "");

        public static double StringToDouble(string s)
        {
            var propre = EnleverNonChiffre(ReplaceVirgule(s));
            if (string.IsNullOrEmpty(propre)) return 0;
            return double.Parse(propre, NumberStyles.Float, inv);
        }

        public static int StringToInt(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;
            return (int)StringToDouble(s);
        }

        /// <summary>Formate sans décimales avec séparateur de milliers (« 1 250 000 »).</summary>
        public static string FormaterSansVirgule(double montant)
        {
            if (montant == 0) return "0";
            var nfi = new NumberFormatInfo { NumberGroupSeparator = " ", NumberDecimalSeparator = "," };
            return montant.ToString("#,##0", nfi);
        }

        /// <summary>Formate avec 2 décimales (« 1 250 000,50 »).</summary>
        public static string Formater(double montant)
        {
            var nfi = new NumberFormatInfo { NumberGroupSeparator = " ", NumberDecimalSeparator = "," };
            return montant.ToString("#,##0.00", nfi);
        }

        // ------------------------------------------------------------------ dates

        public static string DateDuJour() => DateTime.Today.ToString(FormatDate, inv);

        /// <summary>Équivalent de <c>dateDuJourSql()</c> (java.sql.Date).</summary>
        public static DateTime DateDuJourSql() => DateTime.Today;

        public static string HeureCourante() => DateTime.Now.ToString("HH:mm:ss", inv);

        public static string GetAnneeEnCours() => DateTime.Today.Year.ToString(inv);

        /// <summary>Orthographe d'origine conservée (<c>getAneeEnCours</c> renvoie un int).</summary>
        public static int GetAneeEnCours() => DateTime.Today.Year;

        public static string GetAnnee(string ddMMyyyy) => StringDate(ddMMyyyy).Year.ToString(inv);

        /// <summary>Lit une date dd/MM/yyyy (ou yyyy-MM-dd, format HTML5).</summary>
        public static DateTime StringDate(string texte)
        {
            if (string.IsNullOrWhiteSpace(texte)) throw new FormatException("Date vide");
            var formats = new[] { FormatDate, "d/M/yyyy", "yyyy-MM-dd", "yyyy-MM-dd HH:mm:ss", "dd/MM/yyyy HH:mm:ss", "yyyy-MM-ddTHH:mm" };
            if (DateTime.TryParseExact(texte.Trim(), formats, inv, DateTimeStyles.None, out var d)) return d;
            throw new FormatException("Format de date invalide : " + texte + " (attendu dd/MM/yyyy)");
        }

        public static bool EstDateValide(string texte)
        {
            try { StringDate(texte); return true; }
            catch (FormatException) { return false; }
        }

        public static string FormatterDaty(DateTime? d) => d?.ToString(FormatDate, inv) ?? "";

        // ------------------------------------------------------------------ base de données

        /// <summary>
        /// Appelle la fonction SQL de séquence (<c>select getseqxxx from dual</c> en Oracle) et renvoie le numéro.
        /// Ouvre et ferme sa propre connexion si <paramref name="c"/> est null.
        /// </summary>
        public static int GetMaxSeq(string nomFonction, ApjConnection c)
        {
            bool estOuvert = false;
            try
            {
                if (c == null) { c = new UtilDB().GetConn(); estOuvert = true; }
                var r = c.ExecuteScalar(c.Dialecte.RequeteSequence(nomFonction));
                if (r == null) throw new Exception("La fonction de séquence " + nomFonction + " n'a rien renvoyé");
                return Convert.ToInt32(r, inv);
            }
            finally
            {
                if (estOuvert) c?.Close();
            }
        }

        // ------------------------------------------------------------------ divers

        /// <summary>Concatène des valeurs avec un séparateur en ignorant les vides.</summary>
        public static string Joindre(string separateur, IEnumerable<string> valeurs)
        {
            var sb = new StringBuilder();
            foreach (var v in valeurs)
            {
                if (string.IsNullOrEmpty(v)) continue;
                if (sb.Length > 0) sb.Append(separateur);
                sb.Append(v);
            }
            return sb.ToString();
        }
    }
}
