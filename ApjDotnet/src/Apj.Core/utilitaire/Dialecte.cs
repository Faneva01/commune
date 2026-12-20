namespace utilitaire
{
    /// <summary>
    /// Isole tout le SQL propre à un SGBD. APJ Java teste <c>apj.connection.driver</c> partout
    /// (« oracle » / « postgresql ») ; ici ces écarts sont regroupés dans une seule classe.
    /// Seul Oracle est fourni pour l'instant (choix du projet).
    /// </summary>
    public abstract class Dialecte
    {
        /// <summary>Nom du paramètre positionnel n (":p0" en Oracle).</summary>
        public abstract string NomParametre(int index);

        /// <summary>Requête qui appelle la fonction de séquence APJ (getseqxxx).</summary>
        public abstract string RequeteSequence(string nomFonction);

        /// <summary>Requête renvoyant les noms de colonnes d'une table ou d'une vue (paramètre 0 = nom).</summary>
        public abstract string RequeteColonnes();

        /// <summary>Pagine une requête : lignes (debut, debut + nombre].</summary>
        public abstract string Paginer(string requete, int debut, int nombre);

        /// <summary>Instructions exécutées à l'ouverture de chaque connexion.</summary>
        public abstract IEnumerable<string> InitialisationSession();

        /// <summary>Expression SQL convertissant une colonne en texte.</summary>
        public virtual string EnTexte(string colonne) => colonne;

        /// <summary>Littéral date à partir d'une chaîne dd/MM/yyyy.</summary>
        public virtual string LitteralDate(string ddMMyyyy) => "to_date('" + ddMMyyyy + "','DD/MM/YYYY')";
    }

    public sealed class DialecteOracle : Dialecte
    {
        public override string NomParametre(int index) => ":p" + index;

        public override string RequeteSequence(string nomFonction) => "select " + nomFonction + " from dual";

        public override string RequeteColonnes() =>
            "select column_name from all_tab_columns where table_name = upper(:p0) " +
            "and owner = sys_context('USERENV','CURRENT_SCHEMA') order by column_id";

        public override string Paginer(string requete, int debut, int nombre) =>
            "select * from (select apj_interne.*, rownum apj_rang from (" + requete + ") apj_interne where rownum <= " +
            (debut + nombre) + ") where apj_rang > " + debut;

        public override IEnumerable<string> InitialisationSession()
        {
            yield return "ALTER SESSION SET NLS_DATE_FORMAT='DD/MM/YYYY'";
            yield return "ALTER SESSION SET NLS_NUMERIC_CHARACTERS='.,'";
        }

        public override string EnTexte(string colonne) => "to_char(" + colonne + ")";
    }
}
