using bean;
using utilitaire;

namespace GestionCommune.Modeles
{
    /// <summary>Un habitant. Table PERSONNE.</summary>
    public class Personne : ClassMAPTable
    {
        public string Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Sexe { get; set; }
        public DateTime? DateNaissance { get; set; }
        public string LieuNaissance { get; set; }
        public string Cin { get; set; }
        public string Telephone { get; set; }
        public DateTime? DateDeces { get; set; }     // vide = vivante

        public Personne()
        {
            SetNomTable("PERSONNE");
        }

        public override string GetAttributIDName()
        {
            return "id";
        }

        public override string GetTuppleID()
        {
            return Id;
        }

        public override void ConstruirePK(ApjConnection c)
        {
            PreparePk("PRS", "getseqpersonne");
            Id = MakePK(c);
        }

        public override void Controler(ApjConnection c)
        {
            if (Nom == null || Nom.Trim() == "")
            {
                throw new Exception("Le nom est obligatoire");
            }
            if (Sexe != "M" && Sexe != "F")
            {
                throw new Exception("Le sexe doit être M ou F");
            }
            if (DateNaissance != null && DateNaissance > DateTime.Today)
            {
                throw new Exception("La date de naissance ne peut pas être dans le futur");
            }
            if (DateDeces != null && DateNaissance != null && DateDeces < DateNaissance)
            {
                throw new Exception("La date de décès est avant la date de naissance");
            }
            // le nom est toujours enregistré en majuscules
            Nom = Nom.Trim().ToUpper();
        }

        public override void ControlerUpdate(ApjConnection c)
        {
            Controler(c);
        }

        public string NomComplet()
        {
            return Nom + " " + Prenom;
        }

        public bool EstDecede()
        {
            return DateDeces != null;
        }

        /// <summary>Âge aujourd'hui, ou à la date du décès.</summary>
        public int? Age()
        {
            if (DateNaissance == null)
            {
                return null;
            }
            DateTime jour = DateTime.Today;
            if (DateDeces != null)
            {
                jour = DateDeces.Value;
            }
            return AgeA(jour);
        }

        /// <summary>Âge à une date donnée (null si la date de naissance est inconnue).</summary>
        public int? AgeA(DateTime jour)
        {
            if (DateNaissance == null)
            {
                return null;
            }
            DateTime naissance = DateNaissance.Value;
            int age = jour.Year - naissance.Year;
            if (naissance.Date > jour.AddYears(-age))
            {
                age = age - 1;
            }
            return age;
        }
    }

    /// <summary>
    /// Personne avec son logement actuel (vue PERSONNE_LIB).
    /// Actif = 1 si la personne habite actuellement la commune.
    /// </summary>
    public class PersonneLib : Personne
    {
        public string IdLogement { get; set; }
        public string Lot { get; set; }
        public string IdFokontany { get; set; }
        public string NomFokontany { get; set; }
        public DateTime? DateEntree { get; set; }
        public int Actif { get; set; }

        public PersonneLib()
        {
            SetNomTable("PERSONNE_LIB");
        }

        public bool EstActif()
        {
            return Actif == 1;
        }
    }
}
