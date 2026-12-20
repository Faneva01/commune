-- =====================================================================
-- GESTION DE COMMUNE - Lot 3 : état civil
--   - date de décès d'une personne
--   - liens de parenté : seulement CONJOINT et ENFANT (voir la note)
--   - vue PARENTE_LIB : les proches de chaque personne, vus depuis elle
-- =====================================================================

-- ---------------------------------------------------------------------
-- 1. DÉCÈS : une personne décédée garde sa fiche, avec la date de décès
-- ---------------------------------------------------------------------
ALTER TABLE personne ADD datedeces DATE;

-- la vue utilise p.* : il faut la recréer pour qu'elle voie la nouvelle colonne
CREATE OR REPLACE VIEW personne_lib AS
SELECT p.*,
       r.idlogement,
       l.lot,
       l.idfokontany,
       f.nom AS nomfokontany,
       r.dateentree,
       CASE WHEN r.id IS NULL THEN 0 ELSE 1 END AS actif
FROM personne p
LEFT JOIN residence r ON r.idpersonne = p.id AND r.datesortie IS NULL
LEFT JOIN logement l  ON l.id = r.idlogement
LEFT JOIN fokontany f ON f.id = l.idfokontany;

-- ---------------------------------------------------------------------
-- 2. LIEN DE PARENTÉ
--    CONJOINT : idpersonne1 et idpersonne2 sont mariés
--               datefin remplie = divorce ou veuvage
--    ENFANT   : idpersonne1 = le parent, idpersonne2 = l'enfant
--    iddemande : l'acte (mariage, naissance) qui a créé le lien, s'il existe
-- ---------------------------------------------------------------------
CREATE TABLE lien (
    id          VARCHAR2(20) PRIMARY KEY,
    typelien    VARCHAR2(10) NOT NULL CHECK (typelien IN ('CONJOINT', 'ENFANT')),
    idpersonne1 VARCHAR2(20) NOT NULL REFERENCES personne(id),
    idpersonne2 VARCHAR2(20) NOT NULL REFERENCES personne(id),
    datedebut   DATE,
    datefin     DATE,
    iddemande   VARCHAR2(20) REFERENCES demandeacte(id),
    CHECK (idpersonne1 <> idpersonne2),
    CHECK (datefin IS NULL OR datefin >= datedebut)
);

CREATE SEQUENCE seqlien START WITH 1 INCREMENT BY 1;

CREATE OR REPLACE FUNCTION getseqlien RETURN NUMBER IS
    retour NUMBER;
BEGIN
    SELECT seqlien.NEXTVAL INTO retour FROM dual;
    RETURN retour;
END;
/

-- ---------------------------------------------------------------------
-- 3. PARENTE_LIB : pour chaque personne (idpersonne), ses proches (idproche)
--    Un lien apparaît deux fois : une fois de chaque côté.
-- ---------------------------------------------------------------------
CREATE OR REPLACE VIEW parente_lib AS
-- conjoint vu depuis la personne 1
SELECT l.id AS idlien, l.typelien, l.idpersonne1 AS idpersonne, l.idpersonne2 AS idproche,
       CASE WHEN l.datefin IS NULL THEN 'Conjoint' ELSE 'Ex-conjoint' END AS relation,
       l.datedebut, l.datefin
FROM lien l WHERE l.typelien = 'CONJOINT'
UNION ALL
-- conjoint vu depuis la personne 2
SELECT l.id, l.typelien, l.idpersonne2, l.idpersonne1,
       CASE WHEN l.datefin IS NULL THEN 'Conjoint' ELSE 'Ex-conjoint' END,
       l.datedebut, l.datefin
FROM lien l WHERE l.typelien = 'CONJOINT'
UNION ALL
-- le parent voit son enfant
SELECT l.id, l.typelien, l.idpersonne1, l.idpersonne2, 'Enfant', l.datedebut, l.datefin
FROM lien l WHERE l.typelien = 'ENFANT'
UNION ALL
-- l'enfant voit son père ou sa mère
SELECT l.id, l.typelien, l.idpersonne2, l.idpersonne1,
       CASE WHEN p.sexe = 'M' THEN 'Père' ELSE 'Mère' END,
       l.datedebut, l.datefin
FROM lien l JOIN personne p ON p.id = l.idpersonne1 WHERE l.typelien = 'ENFANT';

-- la même vue avec le nom du proche (pour l'affichage)
CREATE OR REPLACE VIEW proche_lib AS
SELECT v.*, p.nom, p.prenom, p.sexe, p.datenaissance, p.datedeces
FROM parente_lib v JOIN personne p ON p.id = v.idproche;
