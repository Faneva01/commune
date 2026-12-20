#!/bin/bash
# =====================================================================
# Lance le projet Gestion de commune
#
#   ./lancer.sh           démarre Oracle, crée la base si besoin, lance le site
#   ./lancer.sh --reset   supprime et recrée la base (données de test)
#
# Le site est ensuite sur http://localhost:5080  (compte : admin / admin)
# =====================================================================

set -e

DOSSIER=$(cd "$(dirname "$0")" && pwd)
CONTENEUR=oracle            # conteneur Docker Oracle 11g (SID EE)
UTILISATEUR=commune         # schéma de l'application
MOTDEPASSE=commune

# Exécute du SQL dans le conteneur. $1 = connexion ("/ as sysdba" ou "user/mdp")
executer_sql() {
    docker exec -i "$CONTENEUR" bash -c \
        "su oracle -c 'export NLS_LANG=AMERICAN_AMERICA.AL32UTF8; sqlplus -s \"$1\"'"
}

# Exécute un fichier SQL en tant qu'utilisateur de l'application (arrêt à la 1re erreur)
executer_fichier() {
    echo "   -> $(basename "$1")"
    ( echo "WHENEVER SQLERROR EXIT FAILURE ROLLBACK"; echo "SET DEFINE OFF"; cat "$1"; echo; echo "EXIT" ) \
        | executer_sql "$UTILISATEUR/$MOTDEPASSE" > /tmp/commune-sql.log \
        || { echo "ERREUR dans $1 :"; cat /tmp/commune-sql.log; exit 1; }
}

# ---------------------------------------------------------------- 1. Oracle
echo "1. Démarrage d'Oracle..."
if [ -z "$(docker ps -q -f name=^${CONTENEUR}$)" ]; then
    docker start "$CONTENEUR" > /dev/null
fi
# attendre que la base réponde
for i in $(seq 1 60); do
    if echo "select 'PRET' from dual;" | executer_sql "/ as sysdba" 2>/dev/null | grep -q PRET; then
        break
    fi
    sleep 2
done

# ---------------------------------------------------------------- 2. Schéma
if [ "$1" == "--reset" ]; then
    echo "2. Suppression de l'ancienne base..."
    echo "DROP USER $UTILISATEUR CASCADE;" | executer_sql "/ as sysdba" > /dev/null || true
fi

echo "2. Vérification du schéma $UTILISATEUR..."
executer_sql "/ as sysdba" > /dev/null <<EOF
DECLARE
    nb NUMBER;
BEGIN
    SELECT COUNT(*) INTO nb FROM dba_users WHERE username = UPPER('$UTILISATEUR');
    IF nb = 0 THEN
        EXECUTE IMMEDIATE 'CREATE USER $UTILISATEUR IDENTIFIED BY $MOTDEPASSE DEFAULT TABLESPACE users QUOTA UNLIMITED ON users';
        EXECUTE IMMEDIATE 'GRANT CREATE SESSION, CREATE TABLE, CREATE VIEW, CREATE SEQUENCE, CREATE PROCEDURE TO $UTILISATEUR';
    END IF;
END;
/
EOF

# Vrai si la table $1 existe déjà dans le schéma
table_existe() {
    NB=$(echo "SET HEADING OFF FEEDBACK OFF
SELECT COUNT(*) FROM user_tables WHERE table_name = '$1';" | executer_sql "$UTILISATEUR/$MOTDEPASSE" | tr -d '[:space:]')
    [ "$NB" != "0" ]
}

# Chaque lot de scripts n'est exécuté que si sa table "témoin" n'existe pas encore :
# une base déjà créée au lot 1 reçoit donc seulement les nouveautés.
echo "3. Mise à jour des tables..."
if ! table_existe FOKONTANY; then
    executer_fichier "$DOSSIER/../ApjDotnet/sql/01-apj-systeme-oracle.sql"   # tables du framework APJ
    executer_fichier "$DOSSIER/sql/02-commune.sql"                          # lot 1 : fokontany, logements, personnes
    executer_fichier "$DOSSIER/sql/03-donnees-test.sql"
fi
if ! table_existe TYPEACTE; then
    executer_fichier "$DOSSIER/sql/04-actes.sql"                            # lot 2 : actes, paiements, recettes
    executer_fichier "$DOSSIER/sql/05-donnees-actes.sql"
fi
if ! table_existe LIEN; then
    executer_fichier "$DOSSIER/sql/06-etat-civil.sql"                       # lot 3 : décès, conjoint, enfants
    executer_fichier "$DOSSIER/sql/07-donnees-etat-civil.sql"
fi
echo "   Base prête."

# ---------------------------------------------------------------- 3. Site web
echo "4. Lancement du site sur http://localhost:5080  (admin / admin)"
cd "$DOSSIER"
dotnet run --urls http://localhost:5080
