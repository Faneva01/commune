using bean;
using utilitaire;

namespace GestionCommune.Modeles
{
    /// <summary>
    /// Lien de parenté. Table LIEN. Seuls deux liens sont gérés :
    ///   CONJOINT : IdPersonne1 et IdPersonne2 sont mariés (DateFin = divorce ou veuvage)
    ///   ENFANT   : IdPersonne1 est le parent de IdPersonne2
    /// </summary>
    public class Lien : ClassMAPTable
    {
        public const string Conjoint = "CONJOINT";
        public const string Enfant = "ENFANT";

        public string Id { get; set; }
        public string TypeLien { get; set; }
        public string IdPersonne1 { get; set; }
        public string IdPersonne2 { get; set; }
        public DateTime? DateDebut { get; set; }
        public DateTime? DateFin { get; set; }
        public string IdDemande { get; set; }

        public Lien()
        {
            SetNomTable("LIEN");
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
            PreparePk("LIE", "getseqlien");
            Id = MakePK(c);
        }

        public override void Controler(ApjConnection c)
        {
            if (TypeLien != Conjoint && TypeLien != Enfant)
            {
                throw new Exception("Type de lien inconnu : " + TypeLien);
            }
            if (IdPersonne1 == null || IdPersonne2 == null)
            {
                throw new Exception("Les deux personnes du lien sont obligatoires");
            }
            if (IdPersonne1 == IdPersonne2)
            {
                throw new Exception("Une personne ne peut pas être liée à elle-même");
            }
            if (DateFin != null && DateDebut != null && DateFin < DateDebut)
            {
                throw new Exception("La date de fin du lien est avant sa date de début");
            }
        }

        public bool EstActif()
        {
            return DateFin == null;
        }
    }

    /// <summary>
    /// Un proche d'une personne (vue PROCHE_LIB) : conjoint, ex-conjoint, enfant, père ou mère.
    /// IdPersonne = la personne dont on regarde la fiche, IdProche = son proche.
    /// </summary>
    public class ProcheLib : ClassMAPTable
    {
        public string IdLien { get; set; }
        public string TypeLien { get; set; }
        public string IdPersonne { get; set; }
        public string IdProche { get; set; }
        public string Relation { get; set; }
        public DateTime? DateDebut { get; set; }
        public DateTime? DateFin { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Sexe { get; set; }
        public DateTime? DateNaissance { get; set; }
        public DateTime? DateDeces { get; set; }

        public ProcheLib()
        {
            SetNomTable("PROCHE_LIB");
        }

        public override string GetAttributIDName()
        {
            return "idlien";
        }

        public override string GetTuppleID()
        {
            return IdLien;
        }
    }
}
