using System.Data.Common;
using System.Reflection;
using System.Text;
using System.Text.Json;
using historique;
using utilitaire;

namespace bean
{
    /// <summary>
    /// Équivalent de <c>bean.ClassMAPTable</c> : la classe mère de toute table ou vue (l'ORM d'APJ).
    /// <para>Pour écrire une classe métier :</para>
    /// <code>
    /// public class Plateau : ClassEtat
    /// {
    ///     public string Id { get; set; }          // propriété = colonne (casse ignorée)
    ///     public double Montant { get; set; }
    ///     public DateTime? Daty { get; set; }      // java.sql.Date
    ///
    ///     public Plateau() { SetNomTable("PLATEAU"); }
    ///     public override string GetAttributIDName() => "id";
    ///     public override string GetTuppleID() => Id;
    ///     public override void ConstruirePK(ApjConnection c)
    ///     {
    ///         PreparePk("PLT", "getseqplateau");
    ///         Id = MakePK(c);                        // "PLT000042"
    ///     }
    /// }
    /// </code>
    /// Les méthodes du framework restent des méthodes (SetNomTable, MakePK…) pour ne jamais être
    /// confondues avec des colonnes ; seules les propriétés des classes dérivées sont mappées.
    /// </summary>
    public abstract class ClassMAPTable
    {
        private string nomTable;
        private string nomTableSelect;
        private string mode = "modif";
        private string indicePk = "EX";
        private string nomProcedureSequence = "GetSeqExecutions";
        private int longuerClePrimaire = 6;
        private string valColLibelle;
        private string requete;
        private string actionValidation;
        private string memo = "";
        private user.UserEJB userEJB;

        protected ClassMAPTable() { }

        // =============================================================== identité / table

        /// <summary>Nom de l'attribut clé primaire (ex. "id").</summary>
        public abstract string GetAttributIDName();

        /// <summary>Valeur de la clé primaire.</summary>
        public abstract string GetTuppleID();

        public void SetTuppleId(string valeur) => SetValChamp(GetAttributIDName(), valeur);

        /// <summary>nomTable sinon nomTableSelect sinon nom complet de la classe (comme APJ).</summary>
        public virtual string GetNomTable()
        {
            if (!string.IsNullOrEmpty(nomTable)) return nomTable;
            if (!string.IsNullOrEmpty(nomTableSelect)) return nomTableSelect;
            return GetType().FullName;
        }

        public virtual void SetNomTable(string valeur) => nomTable = valeur;

        public virtual string GetNomTableSelect() => string.IsNullOrEmpty(nomTableSelect) ? GetNomTable() : nomTableSelect;

        public void SetNomTableSelect(string valeur) => nomTableSelect = valeur;

        public string GetClassName() => GetType().FullName;

        public string GetMode() => mode;
        public void SetMode(string valeur) => mode = valeur;

        public string GetRequete() => requete;
        public void SetRequete(string valeur) => requete = valeur;

        public string GetActionValidation() => actionValidation;
        public void SetActionValidation(string valeur) => actionValidation = valeur;

        public string GetMemo() => memo;
        public void SetMemo(string valeur) => memo = valeur;

        public user.UserEJB GetUserEJB() => userEJB;
        public void SetUserEJB(user.UserEJB valeur) => userEJB = valeur;

        // =============================================================== clé primaire

        public void SetIndicePk(string valeur) => indicePk = valeur;
        public string GetIndicePk() => indicePk;
        public void SetNomProcedureSequence(string valeur) => nomProcedureSequence = valeur;
        public string GetNomProcedureSequence() => nomProcedureSequence;
        public void SetLonguerClePrimaire(int valeur) => longuerClePrimaire = valeur;
        public int GetLonguerClePrimaire() => longuerClePrimaire;

        /// <summary>Préfixe + fonction SQL de séquence (ex. "PLT", "getseqplateau").</summary>
        public void PreparePk(string prefixe, string fonctionSequence)
        {
            SetIndicePk(prefixe);
            SetNomProcedureSequence(fonctionSequence);
        }

        /// <summary>PREFIXE + numéro complété par des zéros (ex. PLT000042).</summary>
        public virtual string MakePK(ApjConnection c)
        {
            int numero = Utilitaire.GetMaxSeq(nomProcedureSequence, c);
            return indicePk + Utilitaire.CompleterInt(longuerClePrimaire, numero);
        }

        /// <summary>Variante sans connexion (ouvre la sienne : hors transaction).</summary>
        public string MakePK() => MakePK(null);

        public string MakePK(string prefixe, string fonctionSequence)
        {
            PreparePk(prefixe, fonctionSequence);
            return MakePK(null);
        }

        /// <summary>À surcharger : préfixe + séquence. Par défaut EX / GetSeqExecutions (presque toujours une erreur).</summary>
        public virtual void ConstruirePK(ApjConnection c)
        {
            SetTuppleId(MakePK(c));
        }

        protected bool IdVide()
        {
            var id = GetTuppleID();
            return string.IsNullOrEmpty(id) || id == "0";
        }

        // =============================================================== hooks métier

        public virtual void Controler(ApjConnection c) { }
        public virtual void ControlerUpdate(ApjConnection c) { }
        public virtual void ControlerDelete(ApjConnection c) { }

        /// <summary>Colonnes utilisées par l'autocomplete / la recherche par mots-clés.</summary>
        public virtual string[] GetMotCles() => new[] { GetAttributIDName() };

        /// <summary>Colonnes affichées dans l'autocomplete.</summary>
        public virtual string[] GetValMotCles() => GetMotCles();

        public virtual string GetValColLibelle() => valColLibelle;
        public virtual void SetValColLibelle(string valeur) => valColLibelle = valeur;

        // =============================================================== réflexion

        /// <summary>Attributs mappables (hérités compris). En Java : Field[].</summary>
        public PropertyInfo[] GetFieldList() => ListeColonneTable.GetFieldListeHeritage(GetType());

        public PropertyInfo GetFieldByName(string nom) => ListeColonneTable.GetField(GetType(), nom);

        /// <summary>Lit un attribut par son nom (casse ignorée). Null si l'attribut n'existe pas.</summary>
        public object GetValeur(string nom)
        {
            var p = GetFieldByName(nom) ?? GetType().GetProperty(nom,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            return p?.GetValue(this);
        }

        /// <summary>
        /// Affecte un attribut par son nom ; la valeur est convertie vers le type de l'attribut
        /// (une chaîne "12,5" devient 12.5 pour un double…). En mode "modif" une valeur null est aussi affectée.
        /// </summary>
        public void SetValChamp(string nom, object valeur)
        {
            var p = GetFieldByName(nom) ?? throw new Exception("Attribut inexistant : " + nom + " dans " + GetClassName());
            if (valeur == null && mode != "modif") return;
            object converti = valeur switch
            {
                null => ConversionValeur.DepuisBase(null, p.PropertyType),
                string s => ConversionValeur.DepuisTexte(s, p.PropertyType),
                _ => ConversionValeur.DepuisBase(valeur, p.PropertyType)
            };
            try
            {
                p.SetValue(this, converti);
            }
            catch (TargetInvocationException e) when (e.InnerException != null)
            {
                // un setter qui valide (« Date vide »…) : on remonte son message tel quel
                throw e.InnerException;
            }
        }

        /// <summary>Valeur sous forme de texte, null si vide (<c>getValInsert</c>).</summary>
        public string GetValInsert(string nom)
        {
            var v = GetValeur(nom);
            if (v == null) return null;
            var s = ConversionValeur.DepuisBase(v, typeof(string)) as string;
            return string.IsNullOrEmpty(s) ? null : s;
        }

        /// <summary>Remplit l'objet depuis la ligne courante d'un lecteur (colonnes absentes ignorées).</summary>
        public void GetInfoFromCursor(DbDataReader r)
        {
            var colonnesLues = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < r.FieldCount; i++) colonnesLues.TryAdd(r.GetName(i), i);
            foreach (var p in GetFieldList())
            {
                if (!colonnesLues.TryGetValue(p.Name, out int i)) continue;
                p.SetValue(this, ConversionValeur.DepuisBase(r.IsDBNull(i) ? null : r.GetValue(i), p.PropertyType));
            }
        }

        // =============================================================== SQL généré

        private PropertyInfo[] ChampsMappes(ApjConnection c) => ListeColonneTable.GetChampMappes(this, GetNomTable(), c);

        /// <summary>INSERT INTO table (c1, c2…) VALUES (:p0, :p1…) + valeurs.</summary>
        public (string sql, object[] valeurs) GetComandeInsert(ApjConnection c)
        {
            var champs = ChampsMappes(c);
            var d = c?.Dialecte ?? UtilDB.Dialecte;
            var sb = new StringBuilder("INSERT INTO ").Append(GetNomTable()).Append(" (");
            sb.Append(string.Join(", ", champs.Select(p => p.Name.ToUpperInvariant())));
            sb.Append(") VALUES (");
            sb.Append(string.Join(", ", champs.Select((_, i) => d.NomParametre(i))));
            sb.Append(')');
            return (sb.ToString(), champs.Select(p => p.GetValue(this)).ToArray());
        }

        /// <summary>UPDATE table SET (toutes les colonnes mappées sauf la clé) WHERE clé = ?.</summary>
        public (string sql, object[] valeurs) GetComandeUpdate(ApjConnection c)
        {
            var cle = GetAttributIDName();
            var champs = ChampsMappes(c).Where(p => !p.Name.Equals(cle, StringComparison.OrdinalIgnoreCase)).ToArray();
            var d = c?.Dialecte ?? UtilDB.Dialecte;
            var sb = new StringBuilder("UPDATE ").Append(GetNomTable()).Append(" SET ");
            sb.Append(string.Join(", ", champs.Select((p, i) => p.Name.ToUpperInvariant() + " = " + d.NomParametre(i))));
            sb.Append(" WHERE ").Append(cle.ToUpperInvariant()).Append(" = ").Append(d.NomParametre(champs.Length));
            var valeurs = champs.Select(p => p.GetValue(this)).Append(GetTuppleID()).ToArray();
            return (sb.ToString(), valeurs);
        }

        // =============================================================== écriture bas niveau

        /// <summary>INSERT sans historique ; génère la PK si l'ID est vide.</summary>
        public virtual int InsertToTable(ApjConnection c)
        {
            return AvecConnexion(c, cnx =>
            {
                if (IdVide()) ConstruirePK(cnx);
                var (sql, valeurs) = GetComandeInsert(cnx);
                return cnx.ExecuteUpdate(sql, valeurs);
            });
        }

        public int InsertToTable() => InsertToTable((ApjConnection)null);

        /// <summary>UPDATE complet (toutes les colonnes mappées sont réécrites).</summary>
        public virtual int UpdateToTable(ApjConnection c)
        {
            return AvecConnexion(c, cnx =>
            {
                var (sql, valeurs) = GetComandeUpdate(cnx);
                int n = cnx.ExecuteUpdate(sql, valeurs);
                if (n == 0) throw new Exception("Erreur modification dans la table " + GetNomTable());
                return n;
            });
        }

        /// <summary>UPDATE libre : <c>UPDATE table SET {setEtWhere}</c> (ex. "etat=11 where id='X'").</summary>
        public int UpdateToTable(string setEtWhere, ApjConnection c) =>
            AvecConnexion(c, cnx => cnx.ExecuteUpdate("UPDATE " + GetNomTable() + " SET " + setEtWhere));

        /// <summary>UPDATE table SET colonne='valeur' WHERE id IN (…).</summary>
        public int UpdateToTableMultiple(string colonne, string valeur, string[] ids, ApjConnection c)
        {
            if (ids == null || ids.Length == 0) return 0;
            var d = c?.Dialecte ?? UtilDB.Dialecte;
            var sql = "UPDATE " + GetNomTable() + " SET " + colonne + " = " + d.NomParametre(0) + " WHERE " +
                      GetAttributIDName() + " IN (" + string.Join(", ", ids.Select((_, i) => d.NomParametre(i + 1))) + ")";
            var valeurs = new object[] { valeur }.Concat(ids).ToArray();
            return AvecConnexion(c, cnx => cnx.ExecuteUpdate(sql, valeurs));
        }

        public virtual int DeleteToTable(ApjConnection c)
        {
            var d = c?.Dialecte ?? UtilDB.Dialecte;
            return AvecConnexion(c, cnx => cnx.ExecuteUpdate(
                "DELETE FROM " + GetNomTable() + " WHERE " + GetAttributIDName() + " = " + d.NomParametre(0), GetTuppleID()));
        }

        /// <summary>DELETE FROM table WHERE {where} (where sans le mot-clé WHERE).</summary>
        public int DeleteToTable(string where, ApjConnection c) =>
            AvecConnexion(c, cnx => cnx.ExecuteUpdate("DELETE FROM " + GetNomTable() + " WHERE " + where));

        public int ExecuteWithRequete(string sql, ApjConnection c) => AvecConnexion(c, cnx => cnx.ExecuteUpdate(sql));

        // =============================================================== écriture avec historique

        public virtual int InsertToTableWithHisto(string refUser, ApjConnection c)
        {
            return AvecConnexion(c, cnx =>
            {
                if (IdVide()) ConstruirePK(cnx);
                int n = InsertToTable(cnx);
                new MapHistorique(GetNomTable(), "Insertion par " + refUser, refUser, GetTuppleID()).InsertToTable(cnx);
                return n;
            });
        }

        public int InsertToTableWithHisto(string refUser) => InsertToTableWithHisto(refUser, null);

        public virtual int UpdateToTableWithHisto(string refUser, ApjConnection c)
        {
            return AvecConnexion(c, cnx =>
            {
                var action = (string.IsNullOrEmpty(actionValidation) ? "Modification" : actionValidation) + " par " + refUser;
                int n = UpdateToTable(cnx);
                new MapHistorique(GetNomTable(), action, refUser, GetTuppleID()).InsertToTable(cnx);
                return n;
            });
        }

        public int UpdateToTableWithHisto(string refUser) => UpdateToTableWithHisto(refUser, null);

        public virtual int DeleteToTableWithHisto(string refUser, ApjConnection c)
        {
            return AvecConnexion(c, cnx =>
            {
                ControlerDelete(cnx);
                int n = DeleteToTable(cnx);
                new MapHistorique(GetNomTable(), "Suppression par " + refUser, refUser, GetTuppleID()).InsertToTable(cnx);
                return n;
            });
        }

        public int DeleteToTableWithHisto(string refUser) => DeleteToTableWithHisto(refUser, null);

        /// <summary>Création standard : <c>Controler</c> → PK si ID vide → INSERT + historique.</summary>
        public virtual ClassMAPTable CreateObject(string refUser, ApjConnection c)
        {
            SetMode("modif");
            Controler(c);
            if (IdVide()) ConstruirePK(c);
            InsertToTableWithHisto(refUser, c);
            return this;
        }

        public ClassMAPTable CreateObject(MapUtilisateur u, ApjConnection c) => CreateObject(u.GetTuppleID(), c);

        public virtual int UpdateObject(string refUser, ApjConnection c)
        {
            SetMode("modif");
            ControlerUpdate(c);
            return UpdateToTableWithHisto(refUser, c);
        }

        // =============================================================== lecture

        /// <summary>Relit l'objet par son ID dans <paramref name="table"/> (ou sa table de sélection si null).</summary>
        public ClassMAPTable GetById(string id, string table, ApjConnection c)
        {
            var critere = (ClassMAPTable)Activator.CreateInstance(GetType());
            if (!string.IsNullOrEmpty(table)) critere.SetNomTable(table);
            else critere.SetNomTable(GetNomTableSelect());
            var d = c?.Dialecte ?? UtilDB.Dialecte;
            var res = CGenUtil.Rechercher(critere, null, null, c,
                " and " + GetAttributIDName() + " = '" + Utilitaire.ReplaceChar(id) + "'");
            return res.Length > 0 ? (ClassMAPTable)res[0] : null;
        }

        // =============================================================== JSON

        public string ToJson() => JsonSerializer.Serialize(ToDictionnaire());

        public static string ToJson(IEnumerable<ClassMAPTable> objets) =>
            JsonSerializer.Serialize(objets.Select(o => o.ToDictionnaire()));

        public Dictionary<string, object> ToDictionnaire() => GetFieldList().ToDictionary(p => p.Name, p => p.GetValue(this));

        // =============================================================== interne

        /// <summary>Pattern « estOuvert » d'APJ : ouvre (et ferme) une connexion seulement si c est null.</summary>
        protected static T AvecConnexion<T>(ApjConnection c, Func<ApjConnection, T> action)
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

        public override string ToString() => GetClassName() + "[" + GetAttributIDName() + "=" + GetTuppleID() + "]";
    }
}
