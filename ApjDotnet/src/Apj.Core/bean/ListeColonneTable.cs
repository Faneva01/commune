using System.Collections.Concurrent;
using System.Reflection;
using utilitaire;

namespace bean
{
    /// <summary>
    /// Marque une propriété qui ne doit jamais être mappée sur une colonne
    /// (champ de travail portant par hasard le nom d'une colonne).
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class NonMappeAttribute : Attribute { }

    /// <summary>
    /// Équivalent de <c>bean.ListeColonneTable</c> : croise les attributs de la classe avec les colonnes
    /// de la table (méta-données Oracle), et met le résultat en cache.
    /// <para>Règles APJ conservées : nom d'attribut = nom de colonne (casse ignorée) ; un attribut sans colonne
    /// est ignoré ; une colonne sans attribut est ignorée.</para>
    /// <para>En C#, les « attributs » sont les propriétés publiques lecture/écriture déclarées dans les
    /// classes dérivées de <see cref="ClassMAPTable"/> (celles de ClassMAPTable lui-même ne sont jamais mappées).</para>
    /// </summary>
    public static class ListeColonneTable
    {
        private static readonly ConcurrentDictionary<Type, PropertyInfo[]> proprietes = new();
        private static readonly ConcurrentDictionary<string, HashSet<string>> colonnes = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Attributs mappables de la classe, hérités compris (getFieldListeHeritage).</summary>
        public static PropertyInfo[] GetFieldListeHeritage(Type type) => proprietes.GetOrAdd(type, t =>
        {
            var liste = new List<PropertyInfo>();
            var vus = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            // de la classe la plus dérivée vers ClassMAPTable : une redéfinition masque l'attribut parent
            for (var courant = t; courant != null && courant != typeof(ClassMAPTable); courant = courant.BaseType)
            {
                foreach (var p in courant.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                {
                    if (!p.CanRead || !p.CanWrite || p.GetIndexParameters().Length > 0) continue;
                    if (p.GetCustomAttribute<NonMappeAttribute>() != null) continue;
                    if (!ConversionValeur.EstMappable(p.PropertyType)) continue;
                    if (vus.Add(p.Name)) liste.Add(p);
                }
            }
            return liste.ToArray();
        });

        public static PropertyInfo GetField(Type type, string nom) =>
            GetFieldListeHeritage(type).FirstOrDefault(p => string.Equals(p.Name, nom, StringComparison.OrdinalIgnoreCase));

        /// <summary>Colonnes (en majuscules) de la table ou vue, lues une fois puis gardées en cache.</summary>
        public static HashSet<string> GetColonnes(string nomTable, ApjConnection c)
        {
            if (colonnes.TryGetValue(nomTable, out var cache)) return cache;
            bool estOuvert = false;
            try
            {
                if (c == null) { c = new UtilDB().GetConn(); estOuvert = true; }
                var res = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var r = c.ExecuteQuery(c.Dialecte.RequeteColonnes(), nomTable))
                {
                    while (r.Read()) res.Add(r.GetString(0));
                }
                if (res.Count == 0) throw new Exception("Table ou vue introuvable ou sans colonne : " + nomTable);
                colonnes[nomTable] = res;
                return res;
            }
            finally
            {
                if (estOuvert) c?.Close();
            }
        }

        /// <summary>Déclare les colonnes d'une table sans interroger la base (tests, tables connues).</summary>
        public static void Enregistrer(string nomTable, params string[] nomsColonnes) =>
            colonnes[nomTable] = new HashSet<string>(nomsColonnes, StringComparer.OrdinalIgnoreCase);

        /// <summary>Vide le cache (équivalent d'un redéploiement après ALTER TABLE).</summary>
        public static void ViderCache() => colonnes.Clear();

        /// <summary>Attributs de l'objet qui correspondent à une colonne de sa table.</summary>
        public static PropertyInfo[] GetChampMappes(ClassMAPTable o, string nomTable, ApjConnection c)
        {
            var cols = GetColonnes(nomTable, c);
            return GetFieldListeHeritage(o.GetType()).Where(p => cols.Contains(p.Name)).ToArray();
        }
    }
}
