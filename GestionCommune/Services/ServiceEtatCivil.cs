using bean;
using GestionCommune.Modeles;
using utilitaire;

namespace GestionCommune.Services
{
    /// <summary>
    /// Actes d'état civil et leurs conséquences :
    ///   - naissance : la personne est créée, habite chez ses parents, liens ENFANT ;
    ///   - décès     : date de décès, fin de la résidence, fin du mariage (veuvage) ;
    ///   - mariage   : lien CONJOINT, le conjoint emménage automatiquement dans le logement du couple ;
    ///   - divorce   : fin du lien CONJOINT.
    /// Chaque méthode crée aussi la demande d'acte (à payer ensuite au guichet).
    /// Tout passe par la connexion "c" : le contrôleur fait commit ou rollback.
    /// </summary>
    public class ServiceEtatCivil
    {
        // ================================================================ liens

        /// <summary>Le mariage en cours de la personne, ou null.</summary>
        public static Lien GetConjointActif(string idPersonne, ApjConnection c)
        {
            string id = Utilitaire.ReplaceChar(idPersonne);
            string apresWhere = " and typelien = 'CONJOINT' and datefin is null"
                + " and (idpersonne1 = '" + id + "' or idpersonne2 = '" + id + "')";
            Lien[] liste = (Lien[])CGenUtil.Rechercher(new Lien(), null, null, c, apresWhere);
            if (liste.Length == 0)
            {
                return null;
            }
            return liste[0];
        }

        /// <summary>Conjoint(s), enfants, père et mère d'une personne (fiche personne).</summary>
        public static ProcheLib[] GetProches(string idPersonne, ApjConnection c)
        {
            string apresWhere = " and idpersonne = '" + Utilitaire.ReplaceChar(idPersonne) + "'"
                + " order by typelien, datefin desc, datedebut";
            return (ProcheLib[])CGenUtil.Rechercher(new ProcheLib(), null, null, c, apresWhere);
        }

        /// <summary>Mariages en cours (liste du formulaire de divorce).</summary>
        public static ProcheLib[] GetMariagesActifs(ApjConnection c)
        {
            // chaque mariage apparaît deux fois dans la vue : on garde le côté de la personne 1
            string apresWhere = " and typelien = 'CONJOINT' and datefin is null"
                + " and idlien in (select id from lien where idpersonne1 = proche_lib.idpersonne) order by nom";
            return (ProcheLib[])CGenUtil.Rechercher(new ProcheLib(), null, null, c, apresWhere);
        }

        private static Lien CreerLien(string type, string id1, string id2, DateTime? debut, string idDemande,
            string refUser, ApjConnection c)
        {
            Lien lien = new Lien();
            lien.TypeLien = type;
            lien.IdPersonne1 = id1;
            lien.IdPersonne2 = id2;
            lien.DateDebut = debut;
            lien.IdDemande = idDemande;
            lien.CreateObject(refUser, c);
            return lien;
        }

        private static void VerifierVivant(Personne p, string role)
        {
            if (p.EstDecede())
            {
                throw new Exception(role + " (" + p.NomComplet() + ") est décédé(e) le "
                    + Utilitaire.FormatterDaty(p.DateDeces));
            }
        }

        // ================================================================ naissance

        /// <summary>
        /// Déclaration de naissance, faite par un parent ou par un témoin.
        /// L'enfant habite chez sa mère (ou chez son père si la mère n'habite pas la commune).
        /// </summary>
        public static DemandeActe DeclarerNaissance(Personne enfant, string idPere, string idMere, string idDeclarant,
            string refUser, ApjConnection c)
        {
            if (enfant.DateNaissance == null)
            {
                throw new Exception("La date de naissance de l'enfant est obligatoire");
            }
            if ((idPere == null || idPere == "") && (idMere == null || idMere == ""))
            {
                throw new Exception("Indiquez au moins un parent");
            }

            Personne pere = null;
            Personne mere = null;
            if (idPere != null && idPere != "")
            {
                pere = ServiceActe.GetPersonne(idPere, "le père", c);
                if (pere.Sexe != "M")
                {
                    throw new Exception("Le père doit être de sexe masculin");
                }
                if (pere.DateNaissance != null && pere.DateNaissance >= enfant.DateNaissance)
                {
                    throw new Exception("Le père est né après l'enfant");
                }
            }
            if (idMere != null && idMere != "")
            {
                mere = ServiceActe.GetPersonne(idMere, "la mère", c);
                if (mere.Sexe != "F")
                {
                    throw new Exception("La mère doit être de sexe féminin");
                }
                VerifierVivant(mere, "La mère");
                if (mere.DateNaissance != null && mere.DateNaissance >= enfant.DateNaissance)
                {
                    throw new Exception("La mère est née après l'enfant");
                }
            }
            ServiceActe.GetPersonne(idDeclarant, "le déclarant (parent ou témoin)", c);

            // le logement de l'enfant : celui de la mère, sinon celui du père
            Residence residenceParent = null;
            if (mere != null)
            {
                residenceParent = ServiceResidence.GetResidenceActive(mere.Id, c);
            }
            if (residenceParent == null && pere != null)
            {
                residenceParent = ServiceResidence.GetResidenceActive(pere.Id, c);
            }
            if (residenceParent == null)
            {
                throw new Exception("Aucun des parents n'habite la commune : la naissance ne peut pas être déclarée ici");
            }

            // 1. l'enfant
            enfant.Id = null;
            enfant.DateDeces = null;
            enfant.CreateObject(refUser, c);

            // 2. il habite chez ses parents depuis sa naissance
            ServiceResidence.Emmenager(enfant.Id, residenceParent.IdLogement, enfant.DateNaissance.Value,
                "Naissance", refUser, c);

            // 3. la demande d'acte (le bénéficiaire est l'enfant)
            DemandeActe demande = ServiceActe.CreerDemande(ServiceActe.CodeNaissance, idDeclarant, enfant.Id,
                null, "Naissance de " + enfant.NomComplet(), refUser, c);

            // 4. les liens avec les parents
            if (pere != null)
            {
                CreerLien(Lien.Enfant, pere.Id, enfant.Id, enfant.DateNaissance, demande.Id, refUser, c);
            }
            if (mere != null)
            {
                CreerLien(Lien.Enfant, mere.Id, enfant.Id, enfant.DateNaissance, demande.Id, refUser, c);
            }
            return demande;
        }

        // ================================================================ décès

        public static DemandeActe DeclarerDeces(string idDefunt, DateTime dateDeces, string idDeclarant,
            string refUser, ApjConnection c)
        {
            Personne defunt = ServiceActe.GetPersonne(idDefunt, "le défunt", c);
            VerifierVivant(defunt, "Cette personne");
            if (dateDeces > DateTime.Today)
            {
                throw new Exception("La date de décès ne peut pas être dans le futur");
            }
            if (defunt.DateNaissance != null && dateDeces < defunt.DateNaissance)
            {
                throw new Exception("La date de décès est avant la date de naissance");
            }
            if (idDeclarant == idDefunt)
            {
                throw new Exception("Le déclarant ne peut pas être le défunt");
            }
            ServiceActe.GetPersonne(idDeclarant, "le déclarant", c);

            // 1. la demande d'abord : elle retient le logement du défunt pour les recettes
            DemandeActe demande = ServiceActe.CreerDemande(ServiceActe.CodeDeces, idDeclarant, idDefunt,
                null, "Décès le " + Utilitaire.FormatterDaty(dateDeces), refUser, c);

            // 2. la date de décès
            defunt.DateDeces = dateDeces;
            defunt.UpdateToTableWithHisto(refUser, c);

            // 3. il n'habite plus son logement (s'il habitait la commune)
            if (ServiceResidence.GetResidenceActive(idDefunt, c) != null)
            {
                ServiceResidence.Demenager(idDefunt, null, dateDeces, "Décès", refUser, c);
            }

            // 4. son conjoint devient veuf / veuve
            Lien mariage = GetConjointActif(idDefunt, c);
            if (mariage != null)
            {
                mariage.DateFin = dateDeces;
                mariage.UpdateToTableWithHisto(refUser, c);
            }
            return demande;
        }

        // ================================================================ mariage

        /// <summary>
        /// Mariage civil. L'époux 1 doit habiter la commune : son logement devient celui du couple.
        /// Le conjoint (époux 2) est une personne déjà connue, ou une nouvelle personne venue de l'extérieur
        /// (alors nouveauConjoint est rempli). Il emménage automatiquement chez l'époux 1.
        /// </summary>
        public static DemandeActe Marier(string idEpoux1, string idEpoux2, Personne nouveauConjoint,
            DateTime dateMariage, string idDemandeur, string refUser, ApjConnection c)
        {
            if (dateMariage > DateTime.Today)
            {
                throw new Exception("La date du mariage ne peut pas être dans le futur");
            }

            // --- époux 1 : habite la commune
            Personne epoux1 = ServiceActe.GetPersonne(idEpoux1, "l'époux habitant la commune", c);
            VerifierVivant(epoux1, "L'époux");
            Residence residence1 = ServiceResidence.GetResidenceActive(epoux1.Id, c);
            if (residence1 == null)
            {
                throw new Exception(epoux1.NomComplet() + " n'habite pas la commune : l'un des époux doit y habiter");
            }

            // --- époux 2 : personne connue ou nouvelle personne
            Personne epoux2;
            bool estNouveau = idEpoux2 == null || idEpoux2 == "";
            if (estNouveau)
            {
                if (nouveauConjoint == null || nouveauConjoint.Nom == null || nouveauConjoint.Nom.Trim() == "")
                {
                    throw new Exception("Choisissez le conjoint, ou saisissez-le s'il vient de l'extérieur");
                }
                epoux2 = nouveauConjoint;
            }
            else
            {
                epoux2 = ServiceActe.GetPersonne(idEpoux2, "le conjoint", c);
                VerifierVivant(epoux2, "Le conjoint");
            }

            // --- règles du mariage
            if (epoux2.Id != null && epoux2.Id == epoux1.Id)
            {
                throw new Exception("Une personne ne peut pas se marier avec elle-même");
            }
            if (epoux1.Sexe == epoux2.Sexe)
            {
                throw new Exception("Les deux époux doivent être de sexe différent");
            }
            VerifierMajeur(epoux1, dateMariage);
            VerifierMajeur(epoux2, dateMariage);
            if (GetConjointActif(epoux1.Id, c) != null)
            {
                throw new Exception(epoux1.NomComplet() + " est déjà marié(e)");
            }
            if (!estNouveau && GetConjointActif(epoux2.Id, c) != null)
            {
                throw new Exception(epoux2.NomComplet() + " est déjà marié(e)");
            }

            // 1. le nouveau conjoint venu de l'extérieur est enregistré
            if (estNouveau)
            {
                epoux2.Id = null;
                epoux2.DateDeces = null;
                epoux2.CreateObject(refUser, c);
            }

            // 2. la demande d'acte
            if (idDemandeur == null || idDemandeur == "")
            {
                idDemandeur = epoux1.Id;
            }
            DemandeActe demande = ServiceActe.CreerDemande(ServiceActe.CodeMariage, idDemandeur, epoux1.Id,
                null, "Mariage de " + epoux1.NomComplet() + " et " + epoux2.NomComplet(), refUser, c);

            // 3. le lien
            CreerLien(Lien.Conjoint, epoux1.Id, epoux2.Id, dateMariage, demande.Id, refUser, c);

            // 4. changement de résidence automatique : le conjoint rejoint le logement du couple
            Residence residence2 = ServiceResidence.GetResidenceActive(epoux2.Id, c);
            if (residence2 == null)
            {
                ServiceResidence.Emmenager(epoux2.Id, residence1.IdLogement, dateMariage, "Mariage", refUser, c);
            }
            else if (residence2.IdLogement != residence1.IdLogement)
            {
                ServiceResidence.Demenager(epoux2.Id, residence1.IdLogement, dateMariage, "Mariage", refUser, c);
            }
            return demande;
        }

        private static void VerifierMajeur(Personne p, DateTime date)
        {
            int? age = p.AgeA(date);
            if (age != null && age < 18)
            {
                throw new Exception(p.NomComplet() + " n'a que " + age + " ans à la date du mariage (18 ans minimum)");
            }
        }

        // ================================================================ divorce

        /// <summary>Divorce : le mariage prend fin. Les adresses ne changent pas (utiliser « Déménager »).</summary>
        public static DemandeActe Divorcer(string idLien, DateTime dateDivorce, string idDemandeur,
            string refUser, ApjConnection c)
        {
            if (idLien == null || idLien == "")
            {
                throw new Exception("Choisissez le couple");
            }
            Lien mariage = (Lien)new Lien().GetById(idLien, null, c);
            if (mariage == null || mariage.TypeLien != Lien.Conjoint)
            {
                throw new Exception("Mariage introuvable : " + idLien);
            }
            if (!mariage.EstActif())
            {
                throw new Exception("Ce mariage a déjà pris fin le " + Utilitaire.FormatterDaty(mariage.DateFin));
            }
            if (dateDivorce > DateTime.Today)
            {
                throw new Exception("La date du divorce ne peut pas être dans le futur");
            }
            if (mariage.DateDebut != null && dateDivorce < mariage.DateDebut)
            {
                throw new Exception("La date du divorce est avant la date du mariage ("
                    + Utilitaire.FormatterDaty(mariage.DateDebut) + ")");
            }
            if (idDemandeur == null || idDemandeur == "")
            {
                idDemandeur = mariage.IdPersonne1;
            }
            if (idDemandeur != mariage.IdPersonne1 && idDemandeur != mariage.IdPersonne2)
            {
                throw new Exception("Le divorce est demandé par l'un des deux époux");
            }

            DemandeActe demande = ServiceActe.CreerDemande(ServiceActe.CodeDivorce, idDemandeur, mariage.IdPersonne1,
                null, "Divorce", refUser, c);

            mariage.DateFin = dateDivorce;
            mariage.UpdateToTableWithHisto(refUser, c);
            return demande;
        }
    }
}
