using System.Globalization;
using System.Text;
using utilitaire;

namespace bean
{
    /// <summary>
    /// Équivalent de <c>bean.CGenUtil</c> : lecture en base « par l'exemple ».
    /// Les attributs <c>string</c> non vides de l'objet critère deviennent des filtres :
    /// <c>upper(col) like upper('%valeur%')</c> (colonne id : <c>col like '%valeur%'</c>).
    /// Les attributs numériques et dates sont ignorés : utilisez <c>apresWhere</c> ou les intervalles.
    /// <para>Les résultats sont des tableaux du type réel du critère : <c>(Plateau[]) CGenUtil.Rechercher(...)</c>
    /// fonctionne, comme en Java.</para>
    /// </summary>
    public static class CGenUtil
    {
        // =============================================================== rechercher

        public static object[] Rechercher(ClassMAPTable e, string[] colInt, string[] valInt, ApjConnection c, string apresWhere)
        {
            return Executer(c, cnx =>
            {
                var sql = "select * from " + e.GetNomTableSelect() + " where 1<2" + MakeWhere(e, cnx) +
                          MakeWhereIntervalle(colInt, valInt) + (apresWhere ?? "");
                e.SetRequete(sql);
                return Lire(e, sql, cnx);
            });
        }

        public static object[] Rechercher(ClassMAPTable e, string[] colInt, string[] valInt, string apresWhere) =>
            Rechercher(e, colInt, valInt, null, apresWhere);

        /// <summary>SQL libre : les colonnes du résultat sont mappées sur la classe de <paramref name="e"/>.</summary>
        public static object[] Rechercher(ClassMAPTable e, string requete, ApjConnection c) =>
            Executer(c, cnx => { e.SetRequete(requete); return Lire(e, requete, cnx); });

        /// <summary>SQL libre avec sa propre connexion.</summary>
        public static object[] Rechercher(ClassMAPTable e, string requete) => Rechercher(e, requete, null);

        /// <summary>Version générique (plus pratique en C#).</summary>
        public static T[] Rechercher<T>(T e, string[] colInt, string[] valInt, ApjConnection c, string apresWhere)
            where T : ClassMAPTable => Rechercher((ClassMAPTable)e, colInt, valInt, c, apresWhere).Cast<T>().ToArray();

        /// <summary>Recherche « précise » : <c>col like 'valeur'</c> (sans % automatique).</summary>
        public static object[] RechercherPrecis(ClassMAPTable e, string[] colInt, string[] valInt, ApjConnection c, string apresWhere) =>
            Executer(c, cnx =>
            {
                var sql = "select * from " + e.GetNomTableSelect() + " where 1<2" + MakeWherePrecis(e, cnx) +
                          MakeWhereIntervalle(colInt, valInt) + (apresWhere ?? "");
                e.SetRequete(sql);
                return Lire(e, sql, cnx);
            });

        /// <summary>1ʳᵉ colonne de la 1ʳᵉ ligne (COUNT, MAX…).</summary>
        public static object RechercherSimple(string requete, ApjConnection c) => Executer(c, cnx => cnx.ExecuteScalar(requete));

        // =============================================================== pagination + sommes

        /// <param name="npp">lignes par page ; 0 = 25 ; -2 = pas de pagination.</param>
        public static ResultatEtSomme RechercherPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage,
            string apresWhere, string[] colSomme, ApjConnection c, int npp)
        {
            if (npp == 0) npp = 25;
            if (numPage < 1) numPage = 1;
            return Executer(c, cnx =>
            {
                var where = " where 1<2" + MakeWhere(e, cnx) + MakeWhereIntervalle(colInt, valInt);
                var suite = string.IsNullOrWhiteSpace(apresWhere)
                    ? " order by " + e.GetAttributIDName() + " desc"
                    : apresWhere;
                var sql = "select * from " + e.GetNomTableSelect() + where + suite;
                if (npp != -2) sql = cnx.Dialecte.Paginer(sql, npp * (numPage - 1), npp);
                e.SetRequete(sql);
                var resultat = Lire(e, sql, cnx);
                var sommes = CalculSommeNombre(e, where + CouperOrderBy(apresWhere), colSomme, cnx);
                return new ResultatEtSomme(resultat, sommes);
            });
        }

        public static ResultatEtSomme RechercherPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage,
            string apresWhere, string[] colSomme, ApjConnection c) => RechercherPage(e, colInt, valInt, numPage, apresWhere, colSomme, c, 0);

        /// <summary>{ sum(col1), sum(col2)…, count(*) } sur tout le résultat filtré.</summary>
        public static double[] CalculSommeNombre(ClassMAPTable e, string whereComplet, string[] colSomme, ApjConnection c)
        {
            colSomme ??= Array.Empty<string>();
            var select = string.Join("", colSomme.Select(s => "sum(" + s + "), ")) + "count(*)";
            var sql = "select " + select + " from " + e.GetNomTableSelect() + " " + whereComplet;
            var res = new double[colSomme.Length + 1];
            using var r = c.ExecuteQuery(sql);
            if (r.Read())
            {
                for (int i = 0; i < res.Length; i++)
                    res[i] = r.IsDBNull(i) ? 0 : Convert.ToDouble(r.GetValue(i), CultureInfo.InvariantCulture);
            }
            return res;
        }

        // =============================================================== construction des filtres

        /// <summary>Filtres « contient » générés depuis les attributs string non vides.</summary>
        public static string MakeWhere(ClassMAPTable e, ApjConnection c)
        {
            var sb = new StringBuilder();
            var cle = e.GetAttributIDName();
            foreach (var p in ListeColonneTable.GetChampMappes(e, e.GetNomTableSelect(), c))
            {
                if (p.PropertyType != typeof(string)) continue;
                var v = p.GetValue(e) as string;
                if (string.IsNullOrEmpty(v) || v == "%") continue;
                v = Utilitaire.ReplaceChar(v);
                if (p.Name.Equals(cle, StringComparison.OrdinalIgnoreCase))
                    sb.Append(" and ").Append(p.Name).Append(" like '%").Append(v).Append("%'");
                else
                    sb.Append(" and upper(").Append(p.Name).Append(") like upper('%").Append(v).Append("%')");
            }
            return sb.ToString();
        }

        public static string MakeWherePrecis(ClassMAPTable e, ApjConnection c)
        {
            var sb = new StringBuilder();
            foreach (var p in ListeColonneTable.GetChampMappes(e, e.GetNomTableSelect(), c))
            {
                if (p.PropertyType != typeof(string)) continue;
                var v = p.GetValue(e) as string;
                if (string.IsNullOrEmpty(v) || v == "%") continue;
                sb.Append(" and ").Append(p.Name).Append(" like '").Append(Utilitaire.ReplaceChar(v)).Append('\'');
            }
            return sb.ToString();
        }

        /// <summary>
        /// Intervalles : <paramref name="valInt"/> contient (min, max) à plat pour chaque colonne.
        /// Colonne contenant DATE/DATY ⇒ dates dd/MM/yyyy, sinon nombres. Valeur invalide ⇒ " AND 1<2" (filtre ignoré).
        /// </summary>
        public static string MakeWhereIntervalle(string[] colInt, string[] valInt)
        {
            if (colInt == null || valInt == null || colInt.Length == 0) return "";
            var sb = new StringBuilder();
            for (int i = 0; i < colInt.Length; i++)
            {
                var col = colInt[i];
                var min = 2 * i < valInt.Length ? valInt[2 * i] : null;
                var max = 2 * i + 1 < valInt.Length ? valInt[2 * i + 1] : null;
                bool estDate = col.ToUpperInvariant().Contains("DATE") || col.ToUpperInvariant().Contains("DATY");
                string Lit(string v)
                {
                    if (estDate) return UtilDB.Dialecte.LitteralDate(Utilitaire.StringDate(v).ToString(Utilitaire.FormatDate, CultureInfo.InvariantCulture));
                    return Utilitaire.StringToDouble(v).ToString(CultureInfo.InvariantCulture);
                }
                try
                {
                    if (!string.IsNullOrEmpty(min)) sb.Append(" AND ").Append(col).Append(" >= ").Append(Lit(min));
                    if (!string.IsNullOrEmpty(max)) sb.Append(" AND ").Append(col).Append(" <= ").Append(Lit(max));
                }
                catch (FormatException)
                {
                    return " AND 1<2";
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// Recherche par mots-clés : <c>UPPER(col1) LIKE '%RAK%JEAN%' OR UPPER(col2) LIKE …</c>
        /// (sans « and » ni parenthèses : à l'appelant de les poser).
        /// </summary>
        public static string MakeWhereMotsCles(ClassMAPTable e, string motCle)
        {
            var motif = "%" + string.Join("%", Utilitaire.Split(Utilitaire.ReplaceChar(motCle ?? "").ToUpperInvariant(), " ")) + "%";
            return string.Join(" OR ", e.GetMotCles().Select(col =>
                "UPPER(" + UtilDB.Dialecte.EnTexte(col) + ") LIKE '" + motif + "'"));
        }

        // =============================================================== valeurs d'attributs

        /// <summary>Valeur d'un attribut par son nom (getter appelé par réflexion en Java).</summary>
        public static object GetValeurFieldByMethod(ClassMAPTable e, string nomChamp) => e.GetValeur(nomChamp);

        /// <summary>Concatène les valeurs de <c>GetValMotCles()</c> avec " - " (texte de l'autocomplete).</summary>
        public static string GetValeurFieldByMotCle(ClassMAPTable e) => GetValeurFieldByMotCle(e, e.GetValMotCles(), " - ");

        public static string GetValeurFieldByMotCle(ClassMAPTable e, string[] champs, string separateur)
        {
            return string.Join(separateur, champs.Select(ch =>
            {
                var v = e.GetValeur(ch);
                return v == null ? "" : (string)ConversionValeur.DepuisBase(v, typeof(string));
            }));
        }

        // =============================================================== interne

        /// <summary>Exécute une requête et instancie un objet du type de <paramref name="e"/> par ligne.</summary>
        public static object[] Lire(ClassMAPTable e, string sql, ApjConnection c)
        {
            var type = e.GetType();
            var liste = new List<ClassMAPTable>();
            using (var r = c.ExecuteQuery(sql))
            {
                while (r.Read())
                {
                    var o = (ClassMAPTable)Activator.CreateInstance(type);
                    o.SetNomTable(e.GetNomTable());
                    o.SetMode("select");
                    o.GetInfoFromCursor(r);
                    o.SetMode("modif");
                    liste.Add(o);
                }
            }
            var tableau = Array.CreateInstance(type, liste.Count);
            for (int i = 0; i < liste.Count; i++) tableau.SetValue(liste[i], i);
            return (object[])tableau;
        }

        private static string CouperOrderBy(string apresWhere)
        {
            if (string.IsNullOrEmpty(apresWhere)) return "";
            int i = apresWhere.IndexOf("order by", StringComparison.OrdinalIgnoreCase);
            return i < 0 ? apresWhere : apresWhere.Substring(0, i);
        }

        private static T Executer<T>(ApjConnection c, Func<ApjConnection, T> action)
        {
            bool estOuvert = false;
            try
            {
                if (c == null) { c = new UtilDB().GetConn(); estOuvert = true; }
                return action(c);
            }
            finally
            {
                if (estOuvert) c?.Close();
            }
        }
    }
}
