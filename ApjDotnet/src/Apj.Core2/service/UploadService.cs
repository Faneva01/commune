using bean;
using mg.spat;
using utilitaire;

namespace service
{
    /// <summary>
    /// Équivalent de <c>service.UploadService</c> : lecture et enregistrement des pièces jointes d'un objet.
    /// </summary>
    public class UploadService
    {
        /// <summary>Pièces jointes (table ATTACHER_FICHIER) dont la colonne <c>mere</c> vaut <paramref name="mere"/>.</summary>
        public static AttacherFichier[] GetUploadFile(string mere)
        {
            ApjConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.SetAutoCommit(false);
                var crt = new AttacherFichier();
                // NOTE portage : valeur échappée (Utilitaire.ReplaceChar) ; concaténée brute en Java.
                return (AttacherFichier[])CGenUtil.Rechercher(crt, null, null, c, " and mere ='" + Utilitaire.ReplaceChar(mere) + "'");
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

        /// <summary>
        /// Enregistre les fichiers téléversés dans une seule transaction.
        /// Chaque entrée de <paramref name="fichiers"/> : clé = chemin du fichier, valeur = nom du champ (ex. « fichier_2 ») ;
        /// le libellé est lu dans <paramref name="valeurs"/>["libelle" + suffixe], où suffixe = valeur à partir du 9ᵉ caractère.
        /// </summary>
        /// <param name="nonUtilise">premier paramètre de la méthode Java, jamais lu</param>
        /// <param name="refUser">utilisateur (historique)</param>
        /// <param name="nomTable">table des pièces jointes</param>
        /// <param name="nomProcedure">fonction de séquence (préfixe de clé : FLE)</param>
        /// <param name="mere">ID de l'objet propriétaire</param>
        public static void CreateUploadedPj(string nonUtilise, string refUser, Dictionary<string, string> valeurs,
            IEnumerable<KeyValuePair<string, string>> fichiers, string nomTable, string nomProcedure, string mere)
        {
            ApjConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.SetAutoCommit(false);
                foreach (var entree in fichiers)
                {
                    string chemin = entree.Key;
                    string champ = entree.Value;
                    string suffixe = champ.Substring(8, champ.Length - 8);
                    valeurs.TryGetValue("libelle" + suffixe, out string libelle);
                    var pj = new UploadPj(nomTable, nomProcedure, "FLE", libelle, chemin, mere);
                    pj.ConstruirePK(c);
                    pj.InsertToTableWithHisto(refUser, c);
                }
                c.Commit();
            }
            catch (Exception e)
            {
                // NOTE portage : rollback explicite (en Java la connexion était fermée sans rollback).
                c?.Rollback();
                Console.Error.WriteLine(e);
                throw;
            }
            finally
            {
                c?.Close();
            }
        }
    }
}
