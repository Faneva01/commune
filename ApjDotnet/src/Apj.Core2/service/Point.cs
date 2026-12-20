using System.Globalization;

namespace service
{
    /// <summary>
    /// Remplace <c>org.postgis.Point</c> (pilote PostGIS) pour <see cref="SigService.GetAllPoints"/> :
    /// un point lu dans une géométrie WKT/EWKT (« SRID=4326;POINT(47.5 -18.9) »).
    /// </summary>
    public class Point
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public int Dimension { get; set; } = 2;

        public Point() { }

        public Point(double x, double y)
        {
            X = x; Y = y;
        }

        /// <summary>Lit « POINT(x y) », « SRID=n;POINT(x y) » ou simplement « x y [z] ».</summary>
        public Point(string wkt)
        {
            var coordonnees = Wkt.Anneaux(wkt).FirstOrDefault() ?? new List<Point>();
            if (coordonnees.Count == 0) throw new FormatException("Point invalide : " + wkt);
            var p = coordonnees[0];
            X = p.X; Y = p.Y; Z = p.Z; Dimension = p.Dimension;
        }

        public override string ToString() =>
            "POINT(" + X.ToString(CultureInfo.InvariantCulture) + " " + Y.ToString(CultureInfo.InvariantCulture) +
            (Dimension == 3 ? " " + Z.ToString(CultureInfo.InvariantCulture) : "") + ")";
    }

    /// <summary>Lecture minimale du WKT (POINT, LINESTRING, POLYGON) : suffisant pour <see cref="SigService"/>.</summary>
    internal static class Wkt
    {
        /// <summary>Listes de points entre parenthèses de plus bas niveau (anneaux d'un polygone, ligne, point).</summary>
        public static List<List<Point>> Anneaux(string wkt)
        {
            var res = new List<List<Point>>();
            if (string.IsNullOrWhiteSpace(wkt)) return res;
            var s = wkt;
            int pv = s.IndexOf(';');
            if (s.StartsWith("SRID=", StringComparison.OrdinalIgnoreCase) && pv >= 0) s = s.Substring(pv + 1);
            if (s.IndexOf('(') < 0)
            {
                res.Add(new List<Point> { LirePoint(s) });
                return res;
            }
            int debut = -1;
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '(') debut = i;
                else if (s[i] == ')' && debut >= 0)
                {
                    var contenu = s.Substring(debut + 1, i - debut - 1);
                    res.Add(contenu.Split(',').Where(t => t.Trim().Length > 0).Select(LirePoint).ToList());
                    debut = -1;
                }
            }
            return res;
        }

        private static Point LirePoint(string texte)
        {
            var c = texte.Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            var p = new Point(double.Parse(c[0], CultureInfo.InvariantCulture), double.Parse(c[1], CultureInfo.InvariantCulture));
            if (c.Length > 2)
            {
                p.Z = double.Parse(c[2], CultureInfo.InvariantCulture);
                p.Dimension = 3;
            }
            return p;
        }
    }
}
