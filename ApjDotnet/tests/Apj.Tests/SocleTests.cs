using bean;
using utilitaire;
using Xunit;

namespace Apj.Tests
{
    /// <summary>Classe métier d'exemple, écrite comme le montre la doc APJ (Plateau de kolotv).</summary>
    public class Plateau : ClassEtat
    {
        public string Id { get; set; }
        public string IdClient { get; set; }
        public string Remarque { get; set; }
        public double Montant { get; set; }
        public DateTime? Daty { get; set; }

        /// <summary>Champ de travail sans colonne : ignoré par l'ORM.</summary>
        public string Calcule { get; set; }

        public Plateau() { SetNomTable("PLATEAU"); }

        public override string GetAttributIDName() => "id";
        public override string GetTuppleID() => Id;
        public override string[] GetMotCles() => new[] { "id", "remarque" };
    }

    public class SocleTests
    {
        static SocleTests()
        {
            ListeColonneTable.Enregistrer("PLATEAU", "ID", "IDCLIENT", "REMARQUE", "MONTANT", "DATY", "ETAT", "IDUSER");
        }

        [Fact]
        public void Insert_ne_reprend_que_les_attributs_ayant_une_colonne()
        {
            var p = new Plateau { Id = "PLT000001", IdClient = "CLI1", Montant = 1500, Calcule = "x" };
            var (sql, valeurs) = p.GetComandeInsert(null);

            Assert.StartsWith("INSERT INTO PLATEAU (", sql);
            Assert.DoesNotContain("CALCULE", sql);
            Assert.Contains("ETAT", sql);       // hérité de ClassEtat
            Assert.Contains("IDUSER", sql);     // hérité de ClassUser, la table a la colonne
            Assert.DoesNotContain("IDVERIF", sql); // hérité mais la table n'a pas la colonne
            Assert.Equal(sql.Count(ch => ch == ':'), valeurs.Length);
        }

        [Fact]
        public void Update_reecrit_tout_sauf_la_cle_et_filtre_sur_la_cle()
        {
            var p = new Plateau { Id = "PLT000001", Montant = 10 };
            var (sql, valeurs) = p.GetComandeUpdate(null);

            Assert.StartsWith("UPDATE PLATEAU SET ", sql);
            Assert.DoesNotContain("ID = :p0", sql);
            Assert.EndsWith("WHERE ID = :p" + (valeurs.Length - 1), sql);
            Assert.Equal("PLT000001", valeurs[^1]);
        }

        [Fact]
        public void MakeWhere_filtre_seulement_les_chaines_non_vides()
        {
            var crt = new Plateau { IdClient = "cli'1", Montant = 99, Remarque = "%" };
            var where = CGenUtil.MakeWhere(crt, null);

            Assert.Equal(" and upper(IdClient) like upper('%cli''1%')", where); // apostrophe échappée
        }

        [Fact]
        public void MakeWhere_sur_la_cle_utilise_like_sans_upper()
        {
            var where = CGenUtil.MakeWhere(new Plateau { Id = "PLT1" }, null);
            Assert.Equal(" and Id like '%PLT1%'", where);
        }

        [Fact]
        public void Intervalles_dates_et_nombres()
        {
            var w = CGenUtil.MakeWhereIntervalle(new[] { "daty", "montant" }, new[] { "01/06/2025", "30/06/2025", "1000", "" });
            Assert.Equal(" AND daty >= to_date('01/06/2025','DD/MM/YYYY') AND daty <= to_date('30/06/2025','DD/MM/YYYY') AND montant >= 1000", w);
        }

        [Fact]
        public void Intervalle_invalide_est_ignore_comme_en_APJ()
        {
            Assert.Equal(" AND 1<2", CGenUtil.MakeWhereIntervalle(new[] { "daty" }, new[] { "pas une date", "" }));
        }

        [Fact]
        public void MotsCles_sur_les_colonnes_declarees()
        {
            var w = CGenUtil.MakeWhereMotsCles(new Plateau(), "rak jean");
            Assert.Equal("UPPER(to_char(id)) LIKE '%RAK%JEAN%' OR UPPER(to_char(remarque)) LIKE '%RAK%JEAN%'", w);
        }

        [Fact]
        public void Pagination_oracle_par_rownum()
        {
            var sql = new DialecteOracle().Paginer("select * from PLATEAU order by id desc", 25, 25);
            Assert.Contains("rownum <= 50", sql);
            Assert.EndsWith("where apj_rang > 25", sql);
        }

        [Fact]
        public void SetValChamp_convertit_depuis_le_texte_du_formulaire()
        {
            var p = new Plateau();
            p.SetValChamp("montant", "1 500,50");
            p.SetValChamp("DATY", "15/06/2025");
            p.SetValChamp("etat", "11");

            Assert.Equal(1500.50, p.Montant);
            Assert.Equal(new DateTime(2025, 6, 15), p.Daty);
            Assert.Equal(11, p.Etat);
        }

        [Fact]
        public void Les_resultats_sont_castables_vers_le_tableau_du_type_reel()
        {
            var tableau = (object[])Array.CreateInstance(typeof(Plateau), 1);
            tableau[0] = new Plateau { Id = "X" };
            Plateau[] p = (Plateau[])tableau; // équivalent de (Plateau[]) CGenUtil.rechercher(...)
            Assert.Equal("X", p[0].Id);
        }

        [Theory]
        [InlineData(0, "zéro")]
        [InlineData(21, "vingt et un")]
        [InlineData(80, "quatre-vingts")]
        [InlineData(91, "quatre-vingt-onze")]
        [InlineData(200, "deux cents")]
        [InlineData(200000, "deux cent mille")]
        [InlineData(1250000, "un million deux cent cinquante mille")]
        public void ChiffreLettre_en_francais(double montant, string attendu)
        {
            Assert.Equal(attendu, ChiffreLettre.ConvertRealToString(montant));
        }

        [Fact]
        public void Utilitaires_de_base()
        {
            Assert.Equal("", Utilitaire.ChampNull("NULL"));
            Assert.Equal(new[] { "a", "b" }, Utilitaire.Split("a;;b", ";"));
            Assert.Equal("000042", Utilitaire.CompleterInt(6, 42));
            Assert.Equal("1 250 000", Utilitaire.FormaterSansVirgule(1250000));
            Assert.Equal(12, Utilitaire.StringToInt("12,7"));
        }

        [Theory]
        [InlineData("jdbc:oracle:thin:@//localhost:1521/XEPDB1", "//localhost:1521/XEPDB1")]
        [InlineData("jdbc:oracle:thin:@localhost:1521:XE", "(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))(CONNECT_DATA=(SID=XE)))")]
        public void Url_JDBC_convertie_en_DataSource(string url, string attendu)
        {
            Assert.Equal(attendu, UtilDB.JdbcVersDataSource(url));
        }
    }
}
