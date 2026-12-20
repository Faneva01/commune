using System.Data;
using System.Data.Common;

namespace utilitaire
{
    /// <summary>
    /// Équivalent .NET de <c>java.sql.Connection</c> tel qu'APJ l'utilise.
    /// <para>
    /// ADO.NET ne connaît pas <c>setAutoCommit(false)</c> : une transaction doit être ouverte explicitement
    /// et chaque commande doit la porter. Cette classe reproduit le modèle JDBC pour que le code métier
    /// garde le pattern APJ (une connexion = une transaction, passée à toutes les méthodes) :
    /// </para>
    /// <code>
    /// ApjConnection c = new UtilDB().GetConn();
    /// try { c.SetAutoCommit(false); ... ; c.Commit(); }
    /// catch { c.Rollback(); throw; }
    /// finally { c.Close(); }
    /// </code>
    /// </summary>
    public class ApjConnection : IDisposable
    {
        private DbTransaction transaction;
        private bool autoCommit = true;

        public ApjConnection(DbConnection connexion, Dialecte dialecte)
        {
            Inner = connexion ?? throw new ArgumentNullException(nameof(connexion));
            Dialecte = dialecte ?? throw new ArgumentNullException(nameof(dialecte));
        }

        /// <summary>La connexion ADO.NET sous-jacente.</summary>
        public DbConnection Inner { get; }

        public Dialecte Dialecte { get; }

        public DbTransaction Transaction => transaction;

        public bool IsClosed() => Inner.State == ConnectionState.Closed;

        public bool GetAutoCommit() => autoCommit;

        public void SetAutoCommit(bool valeur)
        {
            if (valeur == autoCommit) return;
            if (!valeur)
            {
                transaction = Inner.BeginTransaction();
            }
            else if (transaction != null)
            {
                // JDBC : repasser en autocommit valide la transaction en cours.
                transaction.Commit();
                transaction.Dispose();
                transaction = null;
            }
            autoCommit = valeur;
        }

        public void Commit()
        {
            if (transaction == null) return;
            transaction.Commit();
            transaction.Dispose();
            transaction = autoCommit ? null : Inner.BeginTransaction();
        }

        public void Rollback()
        {
            if (transaction == null) return;
            transaction.Rollback();
            transaction.Dispose();
            transaction = autoCommit ? null : Inner.BeginTransaction();
        }

        /// <summary>Crée une commande rattachée à la transaction courante, avec paramètres positionnels.</summary>
        public DbCommand CreateCommand(string sql, params object[] parametres)
        {
            var cmd = Inner.CreateCommand();
            cmd.CommandText = sql;
            cmd.Transaction = transaction;
            if (parametres != null)
            {
                for (int i = 0; i < parametres.Length; i++)
                {
                    var p = cmd.CreateParameter();
                    p.ParameterName = Dialecte.NomParametre(i);
                    p.Value = ConversionValeur.VersBase(parametres[i]);
                    cmd.Parameters.Add(p);
                }
            }
            return cmd;
        }

        /// <summary>INSERT / UPDATE / DELETE : nombre de lignes touchées (<c>executeUpdate</c>).</summary>
        public int ExecuteUpdate(string sql, params object[] parametres)
        {
            using var cmd = CreateCommand(sql, parametres);
            return cmd.ExecuteNonQuery();
        }

        /// <summary>Première colonne de la première ligne, ou null.</summary>
        public object ExecuteScalar(string sql, params object[] parametres)
        {
            using var cmd = CreateCommand(sql, parametres);
            var r = cmd.ExecuteScalar();
            return r is DBNull ? null : r;
        }

        /// <summary>SELECT : le lecteur doit être libéré par l'appelant (<c>using</c>).</summary>
        public DbDataReader ExecuteQuery(string sql, params object[] parametres)
        {
            var cmd = CreateCommand(sql, parametres);
            return cmd.ExecuteReader(CommandBehavior.Default);
        }

        public void Close()
        {
            if (transaction != null)
            {
                // JDBC Oracle valide à la fermeture ; on préfère annuler une transaction laissée ouverte.
                try { transaction.Rollback(); } catch { /* connexion déjà rompue */ }
                transaction.Dispose();
                transaction = null;
            }
            Inner.Close();
        }

        public void Dispose()
        {
            Close();
            Inner.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
