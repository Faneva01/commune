using System.Globalization;
using bean;
using utilitaire;

namespace reporting
{
    /// <summary>
    /// Équivalent de <c>reporting.UtilitaireServeurPDF</c> : gestion de la table SERVEUR_PDF_CNAPS
    /// (existence et état des documents générés, numéros séquentiels par type de document et par année,
    /// numéros d'identification « N° + suffixe + initiales / année »).
    /// <para>Comme en Java, la plupart des méthodes ouvrent leur propre connexion (hors transaction de l'appelant).</para>
    /// </summary>
    public class UtilitaireServeurPDF
    {
        // NOTE portage : toutes les valeurs concaténées dans les filtres SQL sont échappées par Utilitaire.ReplaceChar.
        private static string Q(string v) => Utilitaire.ReplaceChar(v);

        private static ServeurPDF[] Chercher(ServeurPDF critere, ApjConnection c, string apresWhere) =>
            (ServeurPDF[])CGenUtil.Rechercher(critere, null, null, c, apresWhere);

        /// <summary>
        /// Équivalent de <c>ClassMAPTable.upDateToTable()</c> : UPDATE dans sa propre connexion ; en Java les erreurs
        /// sont seulement affichées (printStackTrace), pas propagées.
        /// </summary>
        private static void UpDateToTable(ServeurPDF s)
        {
            try
            {
                s.UpdateToTable((ApjConnection)null);
            }
            catch (Exception e)
            {
                Console.Error.WriteLine(e);
            }
        }

        public static bool TestIfExist(string nomObjet, string idObjet, int etat)
        {
            var res = Chercher(new ServeurPDF(), null,
                " AND NOM_OBJET ='" + Q(nomObjet) + "' AND IDOBJET = '" + Q(idObjet) + "' and etat=" + etat + "");
            return res.Length > 0;
        }

        public static bool TestIfExist(string nomObjet, string idObjet)
        {
            var res = Chercher(new ServeurPDF(), null,
                " AND NOM_OBJET ='" + Q(nomObjet) + "' AND IDOBJET = '" + Q(idObjet) + "'");
            return res.Length > 0;
        }

        /// <summary>
        /// Nouvelle année : remet le compteur du type de document à "0" avec l'état donné.
        /// NOTE portage : comme en Java, nom_objet est vidé ("" = NULL en Oracle) par cette mise à jour.
        /// </summary>
        public static void UpdateWhenNotAnneeEnCours(string nomObjet, int etat)
        {
            ApjConnection c = new UtilDB().GetConn();
            try
            {
                var res = Chercher(new ServeurPDF(), null, " AND NOM_OBJET ='" + Q(nomObjet) + "'");
                if (res.Length <= 0) return;
                res[0].Etat = etat;
                res[0].Nom_objet = "";
                res[0].Remarque = "0";
                UpDateToTable(res[0]);
                c.Commit();
            }
            finally
            {
                c?.Close();
            }
        }

        /// <summary>Vrai si le fichier "nomObjet-idObjet.ext" existe sur le CDN et que son état vaut <paramref name="etat"/>.</summary>
        public static bool CheckEtatServeur(string nomObjet, ReportingCdn.Fonctionnalite f, ReportingUtils.ReportType type,
            string idObjet, int etat)
        {
            return ReportingCdn.CheckExistingFile(f, nomObjet + "-" + idObjet + ReportingCdn.GetExtension(type))
                   && etat == GetEtatServeur(nomObjet, idObjet);
        }

        /// <summary>État de la ligne (nomObjet, idObjet) ; état par défaut d'un ServeurPDF neuf si absente.</summary>
        public static int GetEtatServeur(string nomObjet, string idObjet)
        {
            var s = new ServeurPDF();
            var res = Chercher(s, null, " AND NOM_OBJET ='" + Q(nomObjet) + "' AND IDOBJET = '" + Q(idObjet) + "'");
            if (res.Length > 0) s = res[0];
            return s.Etat;
        }

        /// <summary>
        /// Supprime la trace d'un objet.
        /// NOTE portage : fidèle au Java, qui appelle <c>deleteToTable()</c> (DELETE … WHERE id = id de l'objet) avec
        /// seulement <c>idobjet</c> renseigné : l'id étant null, aucune ligne n'est supprimée.
        /// </summary>
        public static void DeleteFromServeur(string idObjet)
        {
            var s = new ServeurPDF { Idobjet = idObjet };
            s.DeleteToTable((ApjConnection)null);
        }

        private static void UpdateEtatServeur(string nomObjet, string idObjet, int etat)
        {
            var s = new ServeurPDF();
            var res = Chercher(s, null, " AND NOM_OBJET ='" + Q(nomObjet) + "' AND IDOBJET = '" + Q(idObjet) + "'");
            if (res.Length > 0) s = res[0];
            s.Etat = etat;
            UpDateToTable(s);
        }

        private static void UpdateEtatServeurWithRemarque(string nomObjet, string idObjet, int etat, string remarque)
        {
            var s = new ServeurPDF();
            var res = Chercher(s, null, " AND NOM_OBJET ='" + Q(nomObjet) + "' AND IDOBJET = '" + Q(idObjet) + "'");
            if (res.Length > 0) s = res[0];
            s.Etat = etat;
            s.Remarque = remarque;
            UpDateToTable(s);
        }

        /// <summary>Numéro séquentiel du document (transaction propre, validée).</summary>
        public static int GetNumerosequentiel(string nomObjet, string idObjet)
        {
            ApjConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.SetAutoCommit(false);
                int numero = GetNumerosequentiel(c, nomObjet, idObjet);
                c.Commit();
                return numero;
            }
            finally
            {
                c?.Close();
            }
        }

        /// <summary>
        /// Si la dernière ligne du type de document concerne déjà <paramref name="idObjet"/>, renvoie son numéro ;
        /// sinon insère une nouvelle ligne avec le numéro suivant (1 pour la première).
        /// </summary>
        public static int GetNumerosequentiel(ApjConnection c, string nomObjet, string idObjet)
        {
            var s = new ServeurPDF();
            var res = Chercher(s, c, " AND NOM_OBJET ='" + Q(nomObjet) + "' ORDER BY id DESC");
            // NOTE portage : Java fait res[0].getIdobjet().equals(idObjet) (NullPointerException si idobjet est NULL).
            if (res.Length > 0 && res[0].Idobjet != null && res[0].Idobjet.Equals(idObjet))
            {
                res[0].UpdateToTable(c);
                return Entier(res[0].Remarque);
            }
            s.ConstruirePK(c);
            s.Nom_objet = nomObjet;
            s.Idobjet = idObjet;
            if (res.Length > 0)
            {
                s.Remarque = (Entier(res[0].Remarque) + 1).ToString(CultureInfo.InvariantCulture);
                s.InsertToTable(c);
                return Entier(res[0].Remarque) + 1;
            }
            s.Remarque = 1.ToString(CultureInfo.InvariantCulture);
            s.InsertToTable(c);
            return 1;
        }

        /// <summary>Incrémente le compteur (remarque) de la ligne (nomObjet, idObjet).</summary>
        public static void UpdateServeurPDF(string nomObjet, string idObjet)
        {
            ApjConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.SetAutoCommit(false);
                var res = Chercher(new ServeurPDF(), c,
                    " AND nom_objet = '" + Q(nomObjet) + "' and idobjet='" + Q(idObjet) + "'");
                if (res.Length == 0) throw new Exception("Exception lors de la generation du numero sequentiel");
                var s = res[0];
                s.Remarque = (Entier(s.Remarque) + 1).ToString(CultureInfo.InvariantCulture);
                s.UpdateToTable(c);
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

        /// <summary>Met à jour l'état si la ligne existe déjà avec cet état, sinon insère une ligne.</summary>
        public static void InsertHistoPDF(string nomObjet, string idObjet, int etat)
        {
            ApjConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.SetAutoCommit(false);
                if (TestIfExist(nomObjet, idObjet, etat))
                {
                    UpdateEtatServeur(nomObjet, idObjet, etat);
                    c.Commit();
                    return;
                }
                var s = new ServeurPDF();
                s.ConstruirePK(c);
                s.Nom_objet = nomObjet;
                s.Idobjet = idObjet;
                s.Etat = etat;
                s.InsertToTable(c);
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

        public static void InsertHistoPDFWithRemarque(string nomObjet, string idObjet, int etat, string remarque)
        {
            ApjConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.SetAutoCommit(false);
                if (TestIfExist(nomObjet, idObjet, etat))
                {
                    UpdateEtatServeurWithRemarque(nomObjet, idObjet, etat, remarque);
                    c.Commit();
                    return;
                }
                var s = new ServeurPDF();
                s.ConstruirePK(c);
                s.Nom_objet = nomObjet;
                s.Idobjet = idObjet;
                s.Etat = etat;
                s.Remarque = remarque;
                s.InsertToTable(c);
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

        /// <summary>
        /// Incrémente le compteur du type de document et y enregistre <paramref name="idObjet"/>.
        /// NOTE portage : comme en Java, si aucune ligne n'existe le compteur vide ne peut pas être lu (exception).
        /// </summary>
        public static void UpdateNumeroNotificationAt(string nomObjet, string idObjet)
        {
            ApjConnection c = null;
            try
            {
                c = new UtilDB().GetConn();
                c.SetAutoCommit(false);
                var s = new ServeurPDF();
                var res = Chercher(s, null, " AND NOM_OBJET ='" + Q(nomObjet) + "'");
                if (res.Length > 0) s = res[0];
                s.Idobjet = idObjet;
                s.Remarque = (Entier(s.Remarque) + 1).ToString(CultureInfo.InvariantCulture);
                UpDateToTable(s);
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

        /// <summary>Vrai si la chaîne n'est ni null, ni vide, ni "null" (nom d'origine trompeur conservé).</summary>
        public static bool TestNullEtVide(string s)
        {
            if (s == null || "".Equals(s, StringComparison.OrdinalIgnoreCase) || "null".Equals(s, StringComparison.OrdinalIgnoreCase))
                return false;
            return true;
        }

        /// <summary>" AND COLONNE{operateur}'valeur'" si la valeur est renseignée, sinon "".</summary>
        public static string MakeCritereStringWithTestNull(string colonne, string valeur, string operateur)
        {
            if (!TestNullEtVide(valeur)) return "";
            return " AND " + colonne.ToUpperInvariant() + operateur + "'" + Q(valeur) + "'";
        }

        public static string ChampNullZero(string s) => !TestNullEtVide(s) ? "0" : s;

        /// <summary>Complète un nombre par des zéros à gauche jusqu'à <paramref name="longueur"/> chiffres.</summary>
        public static string RemplirParZero(int nombre, int longueur)
        {
            var s = nombre.ToString(CultureInfo.InvariantCulture);
            for (int i = s.Length; i < longueur; i++) s = "0" + s;
            return s;
        }

        /// <summary>
        /// Numéro d'identification d'un document : numéro + <paramref name="suffixe"/> + identifiant de l'utilisateur
        /// (ou ses initiales si vide) + "/" + année en cours.
        /// </summary>
        public static string GetNumeroIdentificationPDF(user.UserEJB u, string nomObjet, string suffixe, ApjConnection c)
        {
            bool estOuvert = false;
            try
            {
                if (c == null)
                {
                    c = new UtilDB().GetConn();
                    estOuvert = true;
                }
                var utilisateur = u.GetUser();
                var initiale = utilisateur.GetTuppleID();
                if (initiale == null || initiale.Length == 0) initiale = CreerInitiale(utilisateur.Nomuser, "");
                return "" + GetNumeroIdentificationPDF(nomObjet, c) + suffixe + initiale + "/" + Utilitaire.GetAnneeEnCours();
            }
            finally
            {
                if (estOuvert) c?.Close();
            }
        }

        /// <summary>
        /// Numéro suivant pour le type de document <paramref name="nomObjet"/>, remis à 1 en début d'année
        /// (l'état de la ligne mémorise l'année - 2000).
        /// </summary>
        public static string GetNumeroIdentificationPDF(string nomObjet, ApjConnection c)
        {
            var res = Chercher(new ServeurPDF(), c, " AND NOM_OBJET ='" + Q(nomObjet) + "'");
            string numero;
            if (res.Length > 0)
            {
                bool nouvelleAnnee = TestWithUpdateNumeroChrono(nomObjet, res[0].Etat);
                UpdateNumeroNotificationAt(nomObjet, "");
                numero = nouvelleAnnee ? "1" : (Entier(res[0].Remarque) + 1).ToString(CultureInfo.InvariantCulture);
            }
            else
            {
                InsertHistoPDFWithRemarque(nomObjet, nomObjet, Utilitaire.GetAneeEnCours() - 2000, "1");
                numero = "1";
            }
            return numero;
        }

        /// <summary>Initiales (majuscules) des mots de <paramref name="nom"/> puis de <paramref name="prenom"/>.</summary>
        public static string CreerInitiale(string nom, string prenom)
        {
            var resultat = "";
            var mots1 = Utilitaire.ChampNull(nom).Split(" ");
            var mots2 = Utilitaire.ChampNull(prenom).Split(" ");
            foreach (var m in mots1)
                if (!string.IsNullOrEmpty(m)) resultat = resultat + m[0];
            foreach (var m in mots2)
                if (!string.IsNullOrEmpty(m)) resultat = resultat + m[0];
            return resultat.ToUpperInvariant();
        }

        /// <summary>Si l'année mémorisée (etat + 2000) n'est plus l'année en cours, remet le compteur à zéro.</summary>
        public static bool TestWithUpdateNumeroChrono(string nomObjet, int etat)
        {
            bool miseAJour;
            if (etat + 2000 == Utilitaire.GetAneeEnCours())
            {
                miseAJour = false;
            }
            else
            {
                UpdateWhenNotAnneeEnCours(nomObjet, etat);
                miseAJour = true;
            }
            return miseAJour;
        }

        /// <summary><c>Integer.valueOf(String)</c> : lève une exception si le texte n'est pas un entier.</summary>
        private static int Entier(string s)
        {
            if (s == null) throw new FormatException("null");
            return int.Parse(s.Trim(), CultureInfo.InvariantCulture);
        }
    }
}
