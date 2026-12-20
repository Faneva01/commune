using NPOI.SS.UserModel;

namespace importUtils.inputStreamTranslater.imp
{
    /// <summary>
    /// Équivalent de <c>importUtils.inputStreamTranslater.imp.XlsTranslater</c> : lit la première feuille
    /// d'un classeur Excel (.xls ou .xlsx, via NPOI — portage .NET d'Apache POI).
    /// <para>Avec en-tête : les colonnes sont retrouvées par leur nom (casse ignorée) ; sans en-tête : par position.
    /// Si la présence d'un en-tête ne correspond pas à <c>avecEntete</c>, une exception est levée.</para>
    /// </summary>
    public class XlsTranslater : InputStreamTranslater
    {
        public List<Dictionary<string, string>> Translate(Stream flux, string[] champs, bool avecEntete)
        {
            IWorkbook classeur = WorkbookFactory.Create(flux);
            ISheet feuille = classeur.GetSheetAt(0);
            int[] correspondance = Populate(champs);
            int debut = 0;
            List<string> premiereLigne = GetColumnValues(feuille.GetRow(0));
            if (IsEntete(premiereLigne, champs) != avecEntete)
            {
                // NOTE portage : accents rétablis (corrompus à la compilation Java : « entÃªte »).
                if (avecEntete) throw new Exception("Il n y a pas d entête");
                throw new Exception("Il y a des/un entête(s)");
            }
            if (avecEntete)
            {
                correspondance = GetCorrespondance(premiereLigne, champs);
                debut = 1;
            }
            int derniere = feuille.LastRowNum;
            var resultat = new List<Dictionary<string, string>>();
            for (int i = debut; i <= derniere; i++)
            {
                resultat.Add(Translate(feuille.GetRow(i), champs, correspondance));
            }
            return resultat;
        }

        /// <summary>Une ligne → dictionnaire ; cellule vide = "", cellule absente = clé absente.</summary>
        protected Dictionary<string, string> Translate(IRow ligne, string[] champs, int[] correspondance)
        {
            var valeurs = new Dictionary<string, string>();
            // NOTE portage : une ligne entièrement vide (null chez POI) provoquait un NullPointerException en Java.
            if (ligne == null) return valeurs;
            for (int i = 0; i < champs.Length; i++)
            {
                ICell cellule = ligne.GetCell(correspondance[i]);
                if (cellule != null && cellule.CellType != CellType.Blank)
                {
#pragma warning disable CS0618 // SetCellType : même conversion en texte que POI (setCellType(STRING))
                    cellule.SetCellType(CellType.String);
#pragma warning restore CS0618
                    valeurs[champs[i]] = cellule.StringCellValue;
                }
                else if (cellule != null && cellule.CellType == CellType.Blank)
                {
                    valeurs[champs[i]] = "";
                }
            }
            return valeurs;
        }

        /// <summary>Correspondance par défaut : colonne i ↔ champ i.</summary>
        protected int[] Populate(string[] champs)
        {
            var res = new int[champs.Length];
            for (int i = 0; i < champs.Length; i++) res[i] = i;
            return res;
        }

        /// <summary>Vrai si au moins un nom de champ apparaît dans la ligne (valeurs déjà en minuscules).</summary>
        protected bool IsEntete(List<string> valeurs, string[] champs)
        {
            foreach (var champ in champs)
            {
                if (valeurs.IndexOf(champ.ToLower()) != -1) return true;
            }
            return false;
        }

        protected int[] GetCorrespondance(List<string> entete, string[] champs)
        {
            var res = new int[champs.Length];
            for (int i = 0; i < champs.Length; i++)
            {
                res[i] = entete.IndexOf(champs[i].ToLower());
                if (res[i] < 0) throw new Exception("La colonne " + champs[i] + " n existe pas dans l excel");
            }
            return res;
        }

        /// <summary>Valeurs (en minuscules) des cellules consécutives non vides depuis la colonne 0.</summary>
        private List<string> GetColumnValues(IRow ligne)
        {
            var res = new List<string>();
            int i = 0;
            while (ligne != null && ligne.GetCell(i) != null && ligne.GetCell(i).CellType != CellType.Blank)
            {
#pragma warning disable CS0618
                ligne.GetCell(i).SetCellType(CellType.String);
#pragma warning restore CS0618
                res.Add(ligne.GetCell(i).StringCellValue.ToLower());
                i++;
            }
            return res;
        }
    }
}
