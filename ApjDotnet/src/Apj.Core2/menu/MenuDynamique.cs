using System.Resources;
using bean;
using historique;
using mg.cnaps.utilisateur;
using Microsoft.AspNetCore.Http;
using utilitaire;

namespace menu
{
    /// <summary>
    /// Équivalent de <c>menu.MenuDynamique</c> : entrée du menu latéral (table <c>MENUDYNAMIQUE</c>) et génération
    /// du HTML du menu selon les droits de <c>usermenu</c> (voir doc 19 §5).
    /// <para>L'arbre est représenté comme en Java par une liste de niveaux :
    /// <c>arbre[0]</c> = menus de niveau 1, <c>arbre[1]</c> = niveau 2…</para>
    /// </summary>
    public class MenuDynamique : ClassMAPTable
    {
        /// <summary>
        /// Équivalent de l'attribut de contexte de servlet "tabMenu" : tous les menus, lus une fois pour toute
        /// l'application. Comme en Java, une modification de MENUDYNAMIQUE n'est vue qu'après redémarrage.
        /// </summary>
        private static MenuDynamique[] tabMenu;

        // NOTE portage : le champ Java privé « Object element » n'est jamais utilisé ; il n'est pas repris.

        public string Id { get; set; }
        public string Libelle { get; set; }
        public string Icone { get; set; }
        public string Href { get; set; }
        public int Rang { get; set; }
        public int Niveau { get; set; }
        public string Id_pere { get; set; }

        public List<MenuDynamique> Fils { get; set; } = new List<MenuDynamique>();

        public MenuDynamique()
        {
            SetNomTable("MENUDYNAMIQUE");
        }

        public MenuDynamique(string id, string libelle, string href, string icone, string id_pere, int niveau, int rang)
        {
            Id = id;
            Libelle = libelle;
            Href = href;
            Icone = icone;
            Id_pere = id_pere;
            Niveau = niveau;
            Rang = rang;
            SetNomTable("MENUDYNAMIQUE");
        }

        /// <summary>Charge le menu <paramref name="id"/> depuis la base ; « ID NON VALIDE » s'il n'existe pas.</summary>
        public MenuDynamique(string id)
        {
            // NOTE portage : valeur échappée avant concaténation.
            var res = (MenuDynamique[])CGenUtil.Rechercher(new MenuDynamique(), null, null,
                " AND id='" + Utilitaire.ReplaceChar(id) + "'");
            if (res != null && res.Length > 0)
            {
                var m = res[0];
                Id = m.Id;
                Libelle = m.Libelle;
                Href = m.Href;
                Icone = m.Icone;
                Id_pere = m.Id_pere;
                Niveau = m.Niveau;
                Rang = m.Rang;
                SetNomTable("MENUDYNAMIQUE");
                // NOTE portage : le bytecode Java n'a pas de return ici et lève « ID NON VALIDE » même quand le menu
                // est trouvé (bug) ; on s'arrête après le chargement.
                return;
            }
            throw new Exception("ID NON VALIDE");
        }

        public bool EstFeuille() => Fils == null || Fils.Count == 0;

        /// <summary>Menus du niveau donné (filtrés aussi par les attributs texte de cet objet), triés par rang.</summary>
        public MenuDynamique[] GetElem_menu(int niveau)
        {
            var res = (MenuDynamique[])CGenUtil.Rechercher(this, null, null, " AND NIVEAU='" + niveau + "' ORDER BY rang");
            if (res != null && res.Length > 0) return res;
            throw new Exception("ID NON VALIDE");
        }

        public override string ToString() =>
            "[" + Id + "," + Libelle + "," + Niveau + "," + Rang + "," + Icone + "," + Id_pere + "," + Href + "]";

        public override string GetTuppleID() => Id;

        public override string GetAttributIDName() => "id";

        public override void ConstruirePK(ApjConnection c)
        {
            SetNomTable("MENUDYNAMIQUE");
            PreparePk("MENU", "getSeqmenud");
            Id = MakePK(c);
        }

        public override int GetHashCode()
        {
            int hash = 7;
            hash = 59 * hash + (Id == null ? 0 : Id.GetHashCode());
            return hash;
        }

        public override bool Equals(object obj)
        {
            if (obj == null) return false;
            if (GetType() != obj.GetType()) return false;
            return Equals(Id, ((MenuDynamique)obj).Id);
        }

        // ================================================================== construction de l'arbre

        /// <summary>
        /// Menus visibles par l'utilisateur, groupés par niveau. Un menu est retenu s'il n'est pas interdit
        /// (usermenu.interdit = 1) et s'il est autorisé ou parent/enfant d'un menu autorisé
        /// (refuser '*' ou de l'utilisateur, son rôle, son service ou sa direction — via <c>cnaps_user</c>).
        /// Renvoie null en cas d'erreur (journalisée), comme en Java.
        /// </summary>
        public static List<List<MenuDynamique>> GetElementMenu(HttpRequest request, MapUtilisateur user, CNAPSUser cnapsUser)
        {
            var resultat = new List<List<MenuDynamique>>();
            try
            {
                var tous = tabMenu;
                if (tous == null)
                {
                    tous = (MenuDynamique[])CGenUtil.Rechercher(new MenuDynamique(), null, null, " order by niveau,rang asc");
                    tabMenu = tous;
                }

                // NOTE portage : valeurs échappées (Utilitaire.ReplaceChar) avant concaténation.
                var conditions = Utilitaire.ReplaceChar(user.Refuser.ToString()) + "' OR idrole='" +
                                 Utilitaire.ReplaceChar(user.Idrole) + "' OR CODESERVICE='" +
                                 Utilitaire.ReplaceChar(cnapsUser.Code_service.Trim()) + "' OR CODEDIR='" +
                                 Utilitaire.ReplaceChar(cnapsUser.Code_dr.Trim()) +
                                 "'  ) order by MENUDYNAMIQUE.niveau,MENUDYNAMIQUE.rang asc";
                var sqlInterdits = "select MENUDYNAMIQUE.* from MENUDYNAMIQUE inner join usermenu on usermenu.IDMENU=MENUDYNAMIQUE.ID  where interdit=1 and (refuser='*' or refuser='" + conditions;
                var sqlAutorises = "select MENUDYNAMIQUE.* from MENUDYNAMIQUE inner join usermenu on ( usermenu.IDMENU=MENUDYNAMIQUE.ID)  where (interdit=0 OR interdit is null) and (  refuser='*' or refuser='" + conditions;

                var interdits = (MenuDynamique[])CGenUtil.Rechercher(new MenuDynamique(), sqlInterdits);
                var autorises = (MenuDynamique[])CGenUtil.Rechercher(new MenuDynamique(), sqlAutorises);
                var listeInterdits = new List<MenuDynamique>(interdits);
                var visibles = GetParentsAndFils(autorises, tous);

                var niveauCourant = new List<MenuDynamique>();
                foreach (var m in tous)
                {
                    if (listeInterdits.Contains(m) || !visibles.Contains(m)) continue;
                    if (resultat.Count == 0)
                    {
                        niveauCourant.Add(m);
                        resultat.Add(niveauCourant);
                    }
                    else if (resultat.Count >= m.Niveau)
                    {
                        resultat[m.Niveau - 1].Add(m);
                    }
                    else
                    {
                        niveauCourant = new List<MenuDynamique> { m };
                        resultat.Add(niveauCourant);
                    }
                }
            }
            catch (Exception e)
            {
                Console.Error.WriteLine("[SEVERE] " + typeof(MenuDynamique).FullName + " : " + e);
                return null;
            }
            return resultat;
        }

        /// <summary>
        /// Ajoute, au niveau <paramref name="niveau"/>, une liste contenant le premier menu de niveau
        /// <c>niveau + 1</c> trouvé dans <paramref name="liste"/> ; descend récursivement tant que la taille ne correspond pas.
        /// </summary>
        public static MenuDynamique AddFirstElement(List<List<MenuDynamique>> arbre, List<MenuDynamique> liste, int niveau)
        {
            MenuDynamique resultat = null;
            if (arbre.Count != niveau)
            {
                resultat = AddFirstElement(arbre, liste, niveau - 1);
            }
            else
            {
                foreach (var m in liste)
                {
                    if (m.Niveau == niveau + 1)
                    {
                        arbre.Add(new List<MenuDynamique> { m });
                        return m;
                    }
                }
            }
            return resultat;
        }

        /// <summary>Ajoute <paramref name="menus"/> et tous leurs ancêtres (cherchés dans <paramref name="tous"/>).</summary>
        public static void GetParents(HashSet<MenuDynamique> resultat, MenuDynamique[] menus, MenuDynamique[] tous)
        {
            foreach (var m in menus)
            {
                resultat.Add(m);
                CheckParent(resultat, m, tous);
            }
        }

        private static void CheckParent(HashSet<MenuDynamique> resultat, MenuDynamique m, MenuDynamique[] tous)
        {
            foreach (var candidat in tous)
            {
                if (candidat.Id != null && candidat.Id.Equals(m.Id_pere))
                {
                    resultat.Add(candidat);
                    CheckParent(resultat, candidat, tous);
                }
            }
        }

        /// <summary>Ajoute <paramref name="menus"/> et tous leurs descendants.</summary>
        public static void GetFils(HashSet<MenuDynamique> resultat, MenuDynamique[] menus, MenuDynamique[] tous)
        {
            foreach (var m in menus)
            {
                resultat.Add(m);
                CheckFils(resultat, m, tous);
            }
        }

        private static void CheckFils(HashSet<MenuDynamique> resultat, MenuDynamique m, MenuDynamique[] tous)
        {
            foreach (var candidat in tous)
            {
                if (candidat.Id_pere != null && candidat.Id_pere.Equals(m.Id))
                {
                    resultat.Add(candidat);
                    CheckFils(resultat, candidat, tous);
                }
            }
        }

        public static HashSet<MenuDynamique> GetParentsAndFils(MenuDynamique[] menus, MenuDynamique[] tous)
        {
            var resultat = new HashSet<MenuDynamique>();
            GetParents(resultat, menus, tous);
            GetFils(resultat, menus, tous);
            return resultat;
        }

        /// <summary>Vrai si un menu de la liste a <paramref name="idPere"/> pour parent.</summary>
        public static bool ContainsParent(List<MenuDynamique> liste, string idPere)
        {
            foreach (var m in liste)
            {
                if (m.Id_pere != null && m.Id_pere.Equals(idPere)) return true;
            }
            return false;
        }

        // ================================================================== rendu HTML

        /// <summary>Menu horizontal (barre de boutons déroulants).</summary>
        public static string RenderMenuHorizontal(List<List<MenuDynamique>> arbre, string currentMenu, MenuDynamique[] tabMenu, ResourceManager rb)
        {
            var html = "";
            if (arbre == null || arbre.Count == 0) return html;
            var ouverts = Ouverts(currentMenu, tabMenu);
            foreach (var m in arbre[0])
                html = html + RenderMenuFilsHorizontal(m, arbre, 0, currentMenu, ouverts, rb);
            return html;
        }

        /// <summary>Menu latéral (AdminLTE) : <c>&lt;div class="dropdown"&gt;…&lt;/div&gt;</c>.</summary>
        public static string RenderMenu(List<List<MenuDynamique>> arbre, string currentMenu, MenuDynamique[] tabMenu, ResourceManager rb)
        {
            var html = "";
            if (arbre == null || arbre.Count == 0) return html;
            var ouverts = Ouverts(currentMenu, tabMenu);
            html = html + "<div class=\"dropdown\">";
            foreach (var m in arbre[0])
                html = html + RenderMenuFils(m, arbre, 0, currentMenu, ouverts, rb);
            html = html + "</div>";
            return html;
        }

        /// <summary>Le menu courant et ses ancêtres (à afficher dépliés). Erreurs ignorées comme en Java.</summary>
        private static HashSet<MenuDynamique> Ouverts(string currentMenu, MenuDynamique[] tabMenu)
        {
            var ouverts = new HashSet<MenuDynamique>();
            if (currentMenu != null && !currentMenu.Equals("", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    var trouves = AdminGen.Find(tabMenu, new[] { "id" }, new[] { currentMenu });
                    var courant = new MenuDynamique[1];
                    if (trouves.Length > 0)
                    {
                        courant[0] = (MenuDynamique)trouves[0];
                        GetParents(ouverts, courant, tabMenu);
                    }
                }
                catch (Exception)
                {
                    // ignoré, comme dans le Java
                }
            }
            return ouverts;
        }

        private static string Traduire(ResourceManager rb, string libelle)
        {
            if (rb == null || libelle == null) return libelle;
            try
            {
                return rb.GetString(libelle) ?? libelle;
            }
            catch (MissingManifestResourceException)
            {
                return libelle;
            }
        }

        private static List<MenuDynamique> Enfants(MenuDynamique m, List<MenuDynamique> niveauSuivant)
        {
            var enfants = new List<MenuDynamique>();
            foreach (var f in niveauSuivant)
                if (f.Id_pere != null && f.Id_pere.Equals(m.Id)) enfants.Add(f);
            return enfants;
        }

        public static string RenderMenuFils(MenuDynamique m, List<List<MenuDynamique>> arbre, int niveau, string currentMenu,
            HashSet<MenuDynamique> ouverts, ResourceManager rb)
        {
            var html = "";
            var classeCourante = "";
            if (currentMenu != null && currentMenu.Equals(m.Id, StringComparison.OrdinalIgnoreCase)) classeCourante = " currentMenu";

            if (arbre.Count > niveau + 1)
            {
                var niveauSuivant = arbre[niveau + 1];
                var enfants = Enfants(m, niveauSuivant);
                if (ContainsParent(niveauSuivant, m.Id))
                {
                    var style = "";
                    var ouvert = "";
                    if (ouverts.Contains(m))
                    {
                        style = " style=\"display: block;\"";
                        ouvert = " menu-open";
                    }
                    var libelle = Traduire(rb, m.Libelle);
                    var onclick = "onclick=\"window.location.href='" + GetHref(m) + "'\"";
                    html = html + "<li><a style='display: block;padding: 8px;' href='" + GetHref(m) + "' class='" + classeCourante + "'" +
                           onclick + " ><i style='margin-right: 3.6px;' class='fa" + m.Icone + "'></i> <span>" + libelle +
                           "</span> <i class='fa fa-angle-left pull-right'></i></a>\n<ul class=\"treeview-menu" + ouvert + " \"" +
                           style + "  >\n\n";
                    foreach (var f in enfants)
                        html = html + RenderMenuFils(f, arbre, niveau + 1, currentMenu, ouverts, rb);
                    html = html + "</ul></li>";
                }
                else
                {
                    var libelle = Traduire(rb, m.Libelle);
                    html = html + "<li><a href=\"" + GetHref(m) + "\" class='" + classeCourante + "' ><i class=\"" + m.Icone +
                           "  \"></i>" + libelle + "</a></li>";
                }
            }
            else
            {
                var libelle = Traduire(rb, m.Libelle);
                html = html + "<li><a href=\"" + GetHref(m) + "\" class='" + classeCourante + "'><i class=\"" + m.Icone +
                       "\"></i>" + libelle + "</a></li>";
            }
            return html;
        }

        public static string RenderMenuFilsHorizontal(MenuDynamique m, List<List<MenuDynamique>> arbre, int niveau,
            string currentMenu, HashSet<MenuDynamique> ouverts, ResourceManager rb)
        {
            var html = "";
            var classeCourante = "";
            var attributsBouton = "";
            var classeBouton = "";
            if (niveau == 0)
            {
                attributsBouton = " type='button' data-toggle='dropdown'";
                classeBouton = " btn btn-menu";
            }
            if (currentMenu != null && currentMenu.Equals(m.Id, StringComparison.OrdinalIgnoreCase)) classeCourante = " currentMenu";

            if (arbre.Count > niveau + 1)
            {
                var niveauSuivant = arbre[niveau + 1];
                var enfants = Enfants(m, niveauSuivant);
                if (ContainsParent(niveauSuivant, m.Id))
                {
                    var style = "";
                    var ouvert = "";
                    if (ouverts.Contains(m))
                    {
                        style = " style=\"display: block;\"";
                        ouvert = " menu-open";
                    }
                    var libelle = Traduire(rb, m.Libelle);
                    var onclick = "onclick=\"window.location.href='" + GetHref(m) + "'\"";
                    html = html + "<li class=\"dropdown-submenu\"><a href='" + GetHref(m) + "' class='apj-menu-nouveau" +
                           classeCourante + classeBouton + " dropdown-toggle'" + attributsBouton + "" + onclick + " > <span>" +
                           libelle + "</span></a>\n<ul class=\"dropdown-menu" + ouvert + " \"" + style + "  >\n\n";
                    foreach (var f in enfants)
                        html = html + RenderMenuFilsHorizontal(f, arbre, niveau + 1, currentMenu, ouverts, rb);
                    html = html + "</ul></li>";
                }
                else
                {
                    var libelle = Traduire(rb, m.Libelle);
                    html = html + "<li tabindex=\"-1\"><a href=\"" + GetHref(m) + "\" class='" + classeCourante + classeBouton +
                           "' >" + libelle + "</a></li>";
                }
            }
            else
            {
                var libelle = Traduire(rb, m.Libelle);
                html = html + "<li tabindex=\"-1\"><a href=\"" + GetHref(m) + "\" class='" + classeCourante + classeBouton +
                       "'>" + libelle + "</a></li>";
            }
            return html;
        }

        /// <summary>href + "?currentMenu=id" (ou "&amp;" si l'URL a déjà des paramètres) ; "#" si pas de lien.</summary>
        private static string GetHref(MenuDynamique m)
        {
            var separateur = "?";
            if (m.Href != null && m.Href.Length != 0 && m.Href.IndexOf("?", StringComparison.Ordinal) >= 0) separateur = "&";
            if (m.Href != null && m.Href.Length != 0) return m.Href + separateur + "currentMenu=" + m.Id;
            return "#";
        }

        /// <summary>Arbre en listes imbriquées simples (écran d'édition du menu).</summary>
        public static string RenderMenuEdition(List<List<MenuDynamique>> arbre)
        {
            var html = "";
            if (arbre == null || arbre.Count == 0) return html;
            foreach (var m in arbre[0]) html = html + RenderMenuEditionFils(m, arbre, 0);
            return html;
        }

        public static string RenderMenuEditionFils(MenuDynamique m, List<List<MenuDynamique>> arbre, int niveau)
        {
            var html = "";
            if (arbre.Count > niveau + 1)
            {
                var enfants = Enfants(m, arbre[niveau + 1]);
                if (enfants.Count != 0)
                {
                    html = html + "<li>" + m.Libelle + "<ul>";
                    foreach (var f in enfants) html = html + RenderMenuEditionFils(f, arbre, niveau + 1);
                    html = html + "</ul></li>";
                }
                else
                {
                    html = html + "<li>" + m.Libelle + "</li>";
                }
            }
            else
            {
                html = html + "<li>" + m.Libelle + "</li>";
            }
            return html;
        }

        /// <summary>
        /// Parcours en profondeur : ajoute chaque menu puis ses enfants (cherchés par id_pere dans <paramref name="tous"/>).
        /// Renvoie le tableau ordonné seulement si <paramref name="estRacine"/> (appel initial), null sinon.
        /// </summary>
        public static MenuDynamique[] OrderMenuRecurs(List<MenuDynamique> resultat, MenuDynamique[] menus, MenuDynamique[] tous, bool estRacine)
        {
            MenuDynamique[] ordonne = null;
            for (int i = 0; i < menus.Length; i++)
            {
                if (!resultat.Contains(menus[i])) resultat.Add(menus[i]);
                var trouves = AdminGen.Find(tous, new[] { "id_pere" }, new[] { menus[i].Id });
                var enfants = new MenuDynamique[trouves.Length];
                for (int j = 0; j < enfants.Length; j++) enfants[j] = (MenuDynamique)trouves[j];
                if (enfants.Length == 0) continue;
                OrderMenuRecurs(resultat, enfants, tous, false);
            }
            if (estRacine)
            {
                ordonne = resultat.ToArray();
                return ordonne;
            }
            return ordonne;
        }
    }
}
