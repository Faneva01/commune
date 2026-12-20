using utilitaire;

namespace qrcode.generator
{
    /// <summary>
    /// Équivalent de <c>qrcode.generator.UtilitaireQrCode</c> : génère le QR code d'un objet et le stocke
    /// (BLOB) dans la table <c>CNAPS_QR_CODE(ID, OBJET, QRCODE)</c> ; insertion ou mise à jour selon l'existence.
    /// L'image est aussi écrite dans <c>{cdnQrCode}qrCodeAccuse.jpg</c> (nom Java conservé, contenu PNG).
    /// </summary>
    public class UtilitaireQrCode
    {
        /// <summary>Équivalent de l'énumération interne <c>UtilitaireQrCode.TypeQrCode</c>.</summary>
        public enum TypeQrCode
        {
            CRYPTE,
            SIMPLE
        }

        private const string NomFichier = "qrCodeAccuse.jpg";

        public void InsertQrCode(string id, string objet) => InsertQrCode(id, objet, TypeQrCode.CRYPTE);

        public void InsertQrCode(string id, string objet, TypeQrCode type)
        {
            if (TestIfExist(id))
            {
                UpdateQrCode(id, objet, type);
                return;
            }
            ApjConnection c = null;
            try
            {
                byte[] png = Generer(objet, type);
                c = new UtilDB().GetConn();
                c.SetAutoCommit(false);
                ExecuterAvecBlob(c, "INSERT INTO CNAPS_QR_CODE(ID, OBJET, QRCODE) VALUES(" + Params(c, 3) + ")", id, objet, png);
                c.Commit();
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e);
                throw;
            }
            finally
            {
                c?.Close();
            }
        }

        private void UpdateQrCode(string id, string objet, TypeQrCode type)
        {
            ApjConnection c = null;
            try
            {
                byte[] png = Generer(objet, type);
                c = new UtilDB().GetConn();
                c.SetAutoCommit(false);
                var d = c.Dialecte;
                ExecuterAvecBlob(c, "UPDATE CNAPS_QR_CODE SET OBJET = " + d.NomParametre(0) + " , QRCODE = " + d.NomParametre(1) +
                                " WHERE ID = " + d.NomParametre(2), objet, png, id);
                c.Commit();
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e);
                throw;
            }
            finally
            {
                c?.Close();
            }
        }

        /// <summary>Vrai si un QR code existe pour cet ID (erreur journalisée ⇒ faux, comme en Java).</summary>
        public bool TestIfExist(string id)
        {
            ApjConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                // NOTE portage : id échappé (Utilitaire.ReplaceChar) ; concaténé brut en Java.
                using var r = c.ExecuteQuery("SELECT QRCODE FROM CNAPS_QR_CODE WHERE ID = '" + Utilitaire.ReplaceChar(id) + "'");
                return r.Read();
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e);
                return false;
            }
            finally
            {
                c?.Close();
            }
        }

        /// <summary>Contenu du BLOB QRCODE (null si absent ou en cas d'erreur).</summary>
        public byte[] GetByte(string id)
        {
            ApjConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                byte[] resultat = null;
                using (var r = c.ExecuteQuery("SELECT QRCODE FROM CNAPS_QR_CODE WHERE ID = '" + Utilitaire.ReplaceChar(id) + "'"))
                {
                    if (r.Read() && !r.IsDBNull(r.GetOrdinal("QRCODE"))) resultat = (byte[])r["QRCODE"];
                }
                return resultat;
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e);
                return null;
            }
            finally
            {
                c?.Close();
            }
        }

        /// <summary>Crée l'image (fichier {cdnQrCode}qrCodeAccuse.jpg) puis la relit, comme en Java.</summary>
        private static byte[] Generer(string objet, TypeQrCode type)
        {
            string chemin;
            if (type == TypeQrCode.CRYPTE)
            {
                var g = new GeneratorQrCode(objet);
                chemin = g.Qrcode + NomFichier;
                g.CreateImage(chemin);
            }
            else
            {
                var g = new SimpleGenerator(objet);
                chemin = g.Qrcode + NomFichier;
                g.CreateImage(chemin);
            }
            return File.ReadAllBytes(chemin);
        }

        /// <summary>
        /// NOTE portage : ODP.NET lie un byte[] en RAW (limité à 2000 octets en SQL) ; on force le type BLOB
        /// (équivalent de <c>setBlob</c> en JDBC).
        /// </summary>
        private static int ExecuterAvecBlob(ApjConnection c, string sql, params object[] valeurs)
        {
            using var cmd = c.CreateCommand(sql, valeurs);
            foreach (System.Data.Common.DbParameter p in cmd.Parameters)
            {
                if (p.Value is byte[] && p is Oracle.ManagedDataAccess.Client.OracleParameter op)
                    op.OracleDbType = Oracle.ManagedDataAccess.Client.OracleDbType.Blob;
            }
            return cmd.ExecuteNonQuery();
        }

        private static string Params(ApjConnection c, int n) =>
            string.Join(", ", Enumerable.Range(0, n).Select(c.Dialecte.NomParametre));
    }
}
