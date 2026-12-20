using affichage;
using bean;
using Microsoft.AspNetCore.Http;
using utilitaire;
using web;

namespace service
{
    /// <summary>
    /// Équivalent de <c>service.SigService</c> : requêtes spatiales entre deux tables géographiques
    /// (<see cref="ClassGeom"/>, colonne <c>geom</c>) : autour de, intersecte, disjoint, contient, coupe, touche.
    /// <para>NOTE portage : le SQL d'origine (ST_DWithin, ST_Intersects…) est conservé tel quel ; il suppose
    /// PostgreSQL/PostGIS. La cible du projet étant Oracle, ces requêtes doivent être réécrites avec Oracle Spatial
    /// (SDO_WITHIN_DISTANCE, SDO_RELATE…) avant usage sur Oracle.</para>
    /// </summary>
    public class SigService
    {
        /// <summary>Instancie une classe par son nom (Class.forName(...).newInstance()).</summary>
        public object AvoirInstance(string nomClasse)
        {
            // ⚠ nom de classe libre : ne jamais le prendre directement d'une requête HTTP.
            return Activator.CreateInstance(Reflexion.TrouverType(nomClasse));
        }

        /// <summary>Noms des attributs mappables de l'objet (noms des propriétés C#).</summary>
        public string[] GetFieldName(ClassMAPTable o)
        {
            var champs = o.GetFieldList();
            if (champs == null) return null;
            return champs.Select(c => c.Name).ToArray();
        }

        /// <summary>
        /// Appelle la fonction spatiale <paramref name="fonction"/> (around, intersect, isDisjoint, contains, cut, touch)
        /// entre une instance de <paramref name="classeA"/> et une de <paramref name="classeB"/>.
        /// </summary>
        public ClassGeom[] Callfunction(string fonction, string classeA, string classeB)
        {
            // ⚠ classes instanciées par nom : Reflexion.Instancier n'accepte que des ClassMAPTable.
            var a = (ClassGeom)Reflexion.Instancier(classeA);
            var b = (ClassGeom)Reflexion.Instancier(classeB);
            string apresWhere = "";
            // NOTE portage : Java passait par réflexion (getMethod) ; pour « around » il cherchait une méthode à
            // 4 paramètres alors qu'elle en a 5 (NoSuchMethodException). Ici appel direct, distance "1", sans requête HTTP.
            return fonction switch
            {
                "around" => Around(a, b, "1", apresWhere, null),
                "intersect" => Intersect(a, b, apresWhere),
                "isDisjoint" => IsDisjoint(a, b, apresWhere),
                "contains" => Contains(a, b, apresWhere),
                "cut" => Cut(a, b, apresWhere),
                "touch" => Touch(a, b, apresWhere),
                _ => throw new MissingMethodException("SigService", fonction)
            };
        }

        /// <summary>Libellé affiché → nom de fonction.</summary>
        public Dictionary<string, string> GetFonction() => new()
        {
            ["Autour de"] = "around",
            ["Est disjoint de"] = "isDisjoint",
            ["Intersecte"] = "intersect",
            ["Contient"] = "contains",
            ["Coupe"] = "cut",
            ["Touche"] = "touch"
        };

        /// <summary>
        /// Objets de <paramref name="a"/> à moins de <paramref name="distance"/> d'un objet de <paramref name="b"/>.
        /// Pour chaque attribut non nul de <paramref name="a"/> présent comme paramètre HTTP, un filtre est ajouté sur b
        /// (égalité pour int/double, « like '%…%' » sinon), avec la valeur de <paramref name="a"/> (comme en Java).
        /// </summary>
        public ClassGeom[] Around(ClassGeom a, ClassGeom b, string distance, string apresWhere, HttpRequest request)
        {
            string filtre = "";
            foreach (var champ in a.GetFieldList())
            {
                object valeur = a.GetValField(champ);
                // NOTE portage : request null (appel depuis Callfunction) ⇒ aucun filtre (NullPointerException en Java).
                if (valeur != null && request != null && RequeteApj.GetParameter(request, champ.Name) != null)
                {
                    // NOTE portage : valeurs échappées (Utilitaire.ReplaceChar) ; brutes en Java.
                    string v = Utilitaire.ReplaceChar(Convert.ToString(valeur, System.Globalization.CultureInfo.InvariantCulture));
                    if (valeur is int || valeur is double) filtre = filtre + " and b." + champ.Name + " = '" + v + "'";
                    else filtre = filtre + " and b." + champ.Name + " like '%" + v + "%'";
                }
            }
            string requete = "SELECT a.*,ST_Distance(a.geom, b.geom)\nFROM " + a.GetNomTable() + " a\nLEFT JOIN " + b.GetNomTable() +
                             " b\nON ST_DWithin(a.geom, b.geom, " + distance + ")\nwhere ST_Distance(a.geom, b.geom)>0 " +
                             filtre + " " + apresWhere;
            Console.WriteLine(requete);
            return (ClassGeom[])CGenUtil.Rechercher(a, requete);
        }

        public ClassGeom[] Intersect(ClassGeom a, ClassGeom b, string apresWhere)
        {
            string requete = "SELECT a.*,ST_Intersects(a.geom, b.geom)\nFROM " + a.GetNomTable() + " a\nLEFT JOIN " + b.GetNomTable() +
                             " b\nON ST_Intersects(a.geom, b.geom)\nwhere ST_Intersects(a.geom, b.geom) is not null " + apresWhere;
            Console.WriteLine("requete=" + requete);
            return (ClassGeom[])CGenUtil.Rechercher(a, requete);
        }

        public ClassGeom[] IsDisjoint(ClassGeom a, ClassGeom b, string apresWhere)
        {
            string requete = "SELECT a.*,ST_Disjoint(a.geom, b.geom)\nFROM " + a.GetNomTable() + " a\nLEFT JOIN " + b.GetNomTable() +
                             " b\nON ST_Disjoint(a.geom, b.geom)\nwhere ST_Disjoint(a.geom, b.geom) is not null " + apresWhere;
            var resultat = (ClassGeom[])CGenUtil.Rechercher(a, requete);
            Console.WriteLine(requete);
            return resultat;
        }

        public ClassGeom[] Contains(ClassGeom a, ClassGeom b, string apresWhere)
        {
            string requete = "SELECT a.*,ST_Contains(a.geom, b.geom)\nFROM " + a.GetNomTable() + " a\nLEFT JOIN " + b.GetNomTable() +
                             " b\nON ST_Contains(a.geom, b.geom)\nwhere ST_Contains(a.geom, b.geom) is not null " + apresWhere;
            Console.WriteLine(requete);
            return (ClassGeom[])CGenUtil.Rechercher(a, requete);
        }

        /// <summary>« Coupe » : ST_Crosses.</summary>
        public ClassGeom[] Cut(ClassGeom a, ClassGeom b, string apresWhere)
        {
            string requete = "SELECT a.*,ST_Crosses(a.geom, b.geom)\nFROM " + a.GetNomTable() + " a\nLEFT JOIN " + b.GetNomTable() +
                             " b\nON ST_Crosses(a.geom, b.geom)\nwhere ST_Crosses(a.geom, b.geom) is not null " + apresWhere;
            Console.WriteLine(requete);
            return (ClassGeom[])CGenUtil.Rechercher(a, requete);
        }

        public ClassGeom[] Touch(ClassGeom a, ClassGeom b, string apresWhere)
        {
            string requete = "SELECT a.*,ST_Touches(a.geom, b.geom)\nFROM " + a.GetNomTable() + " a\nLEFT JOIN " + b.GetNomTable() +
                             " b\nON ST_Touches(a.geom, b.geom)\nwhere ST_Touches(a.geom, b.geom) is not null " + apresWhere;
            Console.WriteLine(requete);
            return (ClassGeom[])CGenUtil.Rechercher(a, requete);
        }

        /// <summary>1 = point, 2 = polygone, 3 = ligne, 4 = cercle, 0 = inconnu ou vide.</summary>
        public int GetTypeGeom(ClassGeom o)
        {
            var geom = CGenUtil.GetValeurFieldByMethod(o, "geom");
            if (geom != null)
            {
                string s = geom.ToString();
                if (s.Contains("POINT")) return 1;
                if (s.Contains("POLYGON")) return 2;
                if (s.Contains("LINESTRING")) return 3;
                if (s.Contains("CIRCLE")) return 4;
            }
            return 0;
        }

        /// <summary>Points de la géométrie : le point, le contour extérieur du polygone ou les points de la ligne.</summary>
        public Point[] GetAllPoints(ClassGeom o)
        {
            Point[] points = null;
            switch (GetTypeGeom(o))
            {
                case 1:
                    points = new[] { new Point(CGenUtil.GetValeurFieldByMethod(o, "geom").ToString()) };
                    break;
                case 2:
                case 3:
                    var anneaux = Wkt.Anneaux(CGenUtil.GetValeurFieldByMethod(o, "geom").ToString());
                    points = anneaux.Count > 0 ? anneaux[0].ToArray() : Array.Empty<Point>();
                    break;
            }
            return points;
        }
    }
}
