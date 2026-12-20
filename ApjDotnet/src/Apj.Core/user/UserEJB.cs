using bean;
using constante;
using historique;
using utilitaire;

namespace user
{
    /// <summary>
    /// Équivalent de l'interface <c>user.UserEJB</c> : la façade entre les pages et la couche métier.
    /// En Java c'est un EJB <c>@Stateful</c> stocké en session sous la clé "u" ; en ASP.NET Core on le garde
    /// en session de la même façon (voir <c>web.SessionApj</c> dans Apj.Core2).
    /// <para>Comme en Java, ce contrat est « recopié et enrichi » par chaque projet : <see cref="UserEJBBean"/>
    /// fournit l'implémentation de base, dont on hérite pour ajouter ses méthodes.</para>
    /// </summary>
    public interface UserEJB
    {
        MapUtilisateur GetUser();

        // ------------------------------------------------------------ lecture
        object[] GetData(ClassMAPTable e, string[] colInt, string[] valInt, ApjConnection c, string apresWhere);

        /// <summary>SQL libre.</summary>
        object[] GetData(ClassMAPTable e, string requete, ApjConnection c);

        ResultatEtSomme GetDataPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage, string apresWhere,
            string[] colSomme, ApjConnection c, int npp);

        // ------------------------------------------------------------ écriture
        ClassMAPTable CreateObject(ClassMAPTable o);
        ClassMAPTable CreateObject(ClassMAPTable o, ApjConnection c);
        void UpdateObject(ClassMAPTable o);
        void UpdateObject(ClassMAPTable o, ApjConnection c);
        void DeleteObject(ClassMAPTable o);
        void DeleteObject(ClassMAPTable o, ApjConnection c);
        ClassMAPTable[] CreateObjectMultiple(ClassMAPTable[] objets);

        // ------------------------------------------------------------ états
        object ValiderObject(ClassMAPTable o);
        object AnnulerObject(ClassMAPTable o);
        void ChangeState(ClassMAPTable o, string acte);
    }

    /// <summary>
    /// Implémentation de base de <see cref="UserEJB"/> (équivalent de <c>user.UserEJBBean</c>) :
    /// ouvre la connexion, passe en transaction, appelle les méthodes de l'objet, commit ou rollback.
    /// </summary>
    public class UserEJBBean : UserEJB
    {
        /// <summary>Rang à partir duquel un utilisateur voit les lignes des autres (« mahita ny hafa »).</summary>
        public const int RangMahitaNyHafa = 6;

        private MapUtilisateur user;

        public UserEJBBean() { }

        public UserEJBBean(MapUtilisateur user) { this.user = user; }

        public MapUtilisateur GetUser() => user;
        public void SetUser(MapUtilisateur valeur) => user = valeur;

        protected string RefUser => user?.GetTuppleID() ?? throw new Exception("Aucun utilisateur connecte");

        // ============================================================ authentification

        /// <summary>
        /// Authentification simple : cherche l'utilisateur par login dans <c>utilisateur</c> et compare le mot de passe.
        /// APJ Java chiffre le mot de passe avec <c>ParamCrypt</c> (décalage réversible) : surchargez
        /// <see cref="VerifierMotDePasse"/> pour brancher votre propre mécanisme (hachage conseillé).
        /// </summary>
        public virtual void TestLogin(string login, string motDePasse)
        {
            var crt = new MapUtilisateur();
            var res = (MapUtilisateur[])CGenUtil.Rechercher(crt, null, null, null,
                " and loginuser = '" + Utilitaire.ReplaceChar(login) + "'");
            if (res.Length == 0 || !VerifierMotDePasse(motDePasse, res[0].Pwduser))
                throw new Exception("Identifiant ou mot de passe invalide");
            user = res[0];
            // le rang vient du rôle (table roles)
            var role = (MapRoles[])CGenUtil.Rechercher(new MapRoles(), null, null, null,
                " and idrole = '" + Utilitaire.ReplaceChar(user.Idrole) + "'");
            if (role.Length > 0) user.Rang = role[0].Rang;
        }

        protected virtual bool VerifierMotDePasse(string saisi, string enBase) => saisi == enBase;

        // ============================================================ lecture

        public virtual object[] GetData(ClassMAPTable e, string[] colInt, string[] valInt, ApjConnection c, string apresWhere) =>
            CGenUtil.Rechercher(e, colInt, valInt, c, TestRangUser(e, c) + (apresWhere ?? ""));

        public virtual object[] GetData(ClassMAPTable e, string requete, ApjConnection c) => CGenUtil.Rechercher(e, requete, c);

        public virtual ResultatEtSomme GetDataPage(ClassMAPTable e, string[] colInt, string[] valInt, int numPage,
            string apresWhere, string[] colSomme, ApjConnection c, int npp) =>
            CGenUtil.RechercherPage(e, colInt, valInt, numPage, TestRangUser(e, c) + (apresWhere ?? ""), colSomme, c, npp);

        /// <summary>
        /// Filtre de visibilité APJ : pour un objet ClassUser dont la table a une colonne iduser,
        /// un utilisateur de rang &lt; 6 ne voit que ses propres lignes.
        /// </summary>
        protected virtual string TestRangUser(ClassMAPTable e, ApjConnection c)
        {
            if (user == null || e is not ClassUser || user.Rang >= RangMahitaNyHafa) return "";
            var colonnes = ListeColonneTable.GetColonnes(e.GetNomTableSelect(), c);
            return colonnes.Contains("IDUSER") ? " and iduser = '" + RefUser + "'" : "";
        }

        // ============================================================ écriture

        public ClassMAPTable CreateObject(ClassMAPTable o) => EnTransaction(c => CreateObject(o, c));

        public virtual ClassMAPTable CreateObject(ClassMAPTable o, ApjConnection c)
        {
            if (user == null || user.Rang < 1) throw new Exception("ERREUR DE DROIT");
            o.SetUserEJB(this);
            o.SetMode("modif");
            if (o is ClassEtat ce) ce.Etat = ConstanteEtat.GetEtatCreer();
            if (o is ClassUser cu) cu.Iduser = RefUser;
            return o.CreateObject(RefUser, c);
        }

        public void UpdateObject(ClassMAPTable o) => EnTransaction(c => { UpdateObject(o, c); return 0; });

        public virtual void UpdateObject(ClassMAPTable o, ApjConnection c)
        {
            o.SetUserEJB(this);
            if (o is ClassEtat ce && ce.Etat >= ConstanteEtat.GetEtatValider())
                throw new Exception("Impossible de modifier un objet deja vise");
            if (o is ClassUser cu) cu.Iduser = RefUser;
            o.UpdateObject(RefUser, c);
        }

        public void DeleteObject(ClassMAPTable o) => EnTransaction(c => { DeleteObject(o, c); return 0; });

        public virtual void DeleteObject(ClassMAPTable o, ApjConnection c)
        {
            var enBase = o.GetById(o.GetTuppleID(), o.GetNomTable(), c)
                         ?? throw new Exception("Objet introuvable : " + o.GetTuppleID());
            if (enBase is ClassEtat ce && ce.Etat >= ConstanteEtat.GetEtatValider())
                throw new Exception("IMPOSSIBLE DE SUPPRIMER. OBJET DEJA VISER");
            enBase.SetNomTable(o.GetNomTable());
            enBase.DeleteToTableWithHisto(RefUser, c);
        }

        public ClassMAPTable[] CreateObjectMultiple(ClassMAPTable[] objets) =>
            EnTransaction(c => objets.Select(o => CreateObject(o, c)).ToArray());

        // ============================================================ états

        public object ValiderObject(ClassMAPTable o) => EnTransaction(c =>
        {
            var relu = o.GetById(o.GetTuppleID(), o.GetNomTable(), c) ?? throw new Exception("Objet introuvable");
            relu.SetNomTable(o.GetNomTable());
            relu.SetUserEJB(this);
            if (relu is ClassEtat ce) return ce.ValiderObject(RefUser, c);
            relu.Controler(c);
            return relu.UpdateToTable("etat = " + ConstanteEtat.GetEtatValider() + " where " + relu.GetAttributIDName() +
                                      " = '" + Utilitaire.ReplaceChar(relu.GetTuppleID()) + "'", c);
        });

        public object AnnulerObject(ClassMAPTable o) => EnTransaction(c =>
        {
            var relu = (ClassEtat)(o.GetById(o.GetTuppleID(), o.GetNomTable(), c) ?? throw new Exception("Objet introuvable"));
            relu.SetNomTable(o.GetNomTable());
            return relu.AnnulerObject(RefUser, c);
        });

        public void ChangeState(ClassMAPTable o, string acte) => EnTransaction(c =>
        {
            var relu = (ClassEtat)(o.GetById(o.GetTuppleID(), o.GetNomTable(), c) ?? throw new Exception("Objet introuvable"));
            relu.SetNomTable(o.GetNomTable());
            relu.SetUserEJB(this);
            relu.ChangeState(acte, RefUser, c);
            return 0;
        });

        // ============================================================ transaction

        /// <summary>Ouvre une connexion, autocommit désactivé, commit si tout va bien, rollback sinon.</summary>
        protected T EnTransaction<T>(Func<ApjConnection, T> action)
        {
            ApjConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.SetAutoCommit(false);
                var r = action(c);
                c.Commit();
                return r;
            }
            catch
            {
                c?.Rollback();
                throw;
            }
            finally
            {
                c?.Close();
            }
        }
    }
}
