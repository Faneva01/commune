using System.Globalization;

namespace utilitaire
{
    /// <summary>
    /// Conversions entre types C# et valeurs ADO.NET. Remplace les <c>rs.getString / getDouble / getDate</c>
    /// et <c>ps.setXxx</c> de JDBC.
    /// <para>Correspondance des types Java d'APJ :
    /// String → string ; int → int ; double → double ; java.sql.Date / Timestamp → DateTime? .</para>
    /// </summary>
    public static class ConversionValeur
    {
        private static readonly HashSet<Type> typesMappables = new()
        {
            typeof(string), typeof(int), typeof(long), typeof(double), typeof(float), typeof(decimal), typeof(bool),
            typeof(DateTime), typeof(int?), typeof(long?), typeof(double?), typeof(float?), typeof(decimal?),
            typeof(bool?), typeof(DateTime?), typeof(byte[])
        };

        public static bool EstMappable(Type t) => typesMappables.Contains(t);

        public static object VersBase(object valeur)
        {
            if (valeur == null) return DBNull.Value;
            if (valeur is bool b) return b ? 1 : 0;
            if (valeur is string s && s.Length == 0) return DBNull.Value; // Oracle : '' == NULL
            return valeur;
        }

        /// <summary>Convertit une valeur lue en base vers le type de l'attribut.</summary>
        public static object DepuisBase(object valeur, Type cible)
        {
            var sousJacent = Nullable.GetUnderlyingType(cible);
            bool nullable = sousJacent != null || !cible.IsValueType;
            var type = sousJacent ?? cible;

            if (valeur == null || valeur is DBNull)
            {
                if (nullable) return null;
                return Activator.CreateInstance(type);
            }

            if (type.IsInstanceOfType(valeur)) return valeur;
            if (type == typeof(string))
            {
                return valeur switch
                {
                    DateTime d => d.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                    IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
                    _ => valeur.ToString()
                };
            }
            if (type == typeof(bool))
            {
                if (valeur is string sb) return sb == "1" || sb.Equals("true", StringComparison.OrdinalIgnoreCase);
                return Convert.ToDecimal(valeur, CultureInfo.InvariantCulture) != 0;
            }
            if (type == typeof(DateTime))
            {
                if (valeur is string sd) return Utilitaire.StringDate(sd);
                return Convert.ToDateTime(valeur, CultureInfo.InvariantCulture);
            }
            if (type == typeof(byte[])) return valeur;
            return Convert.ChangeType(valeur, type, CultureInfo.InvariantCulture);
        }

        /// <summary>Convertit une chaîne (formulaire HTTP, fichier Excel…) vers le type d'un attribut.</summary>
        public static object DepuisTexte(string texte, Type cible)
        {
            var type = Nullable.GetUnderlyingType(cible) ?? cible;
            bool nullable = type != cible || !cible.IsValueType;
            if (type == typeof(string)) return texte;
            if (string.IsNullOrWhiteSpace(texte)) return nullable ? null : Activator.CreateInstance(type);
            if (type == typeof(DateTime)) return Utilitaire.StringDate(texte);
            if (type == typeof(int)) return Utilitaire.StringToInt(texte);
            if (type == typeof(double)) return Utilitaire.StringToDouble(texte);
            if (type == typeof(bool)) return texte == "1" || texte.Equals("true", StringComparison.OrdinalIgnoreCase);
            return Convert.ChangeType(texte.Replace(',', '.'), type, CultureInfo.InvariantCulture);
        }
    }
}
