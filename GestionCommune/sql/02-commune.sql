
-- GESTION DE COMMUNE - Lot 1 : fokontany, logements, personnes, résidences
-- Base : Oracle 11g
-- Convention APJ : une séquence + une fonction getseq... par table

-- 1. FOKONTANY (quartier)
CREATE TABLE fokontany (
    id    VARCHAR2(20)  PRIMARY KEY,
    code  VARCHAR2(20),
    nom   VARCHAR2(100) NOT NULL,
    chef  VARCHAR2(100)              -- nom du chef fokontany
);

CREATE SEQUENCE seqfokontany START WITH 1 INCREMENT BY 1;

CREATE OR REPLACE FUNCTION getseqfokontany RETURN NUMBER IS
    retour NUMBER;
BEGIN
    SELECT seqfokontany.NEXTVAL INTO retour FROM dual;
    RETURN retour;
END;
/

-- 2. LOGEMENT (chaque logement a un LOT unique)
CREATE TABLE logement (
    id          VARCHAR2(20)  PRIMARY KEY,
    lot         VARCHAR2(50)  NOT NULL UNIQUE,
    idfokontany VARCHAR2(20)  NOT NULL REFERENCES fokontany(id),
    adresse     VARCHAR2(200),
    latitude    NUMBER(10,6),            -- pour la carte
    longitude   NUMBER(10,6)
);

CREATE SEQUENCE seqlogement START WITH 1 INCREMENT BY 1;

CREATE OR REPLACE FUNCTION getseqlogement RETURN NUMBER IS
    retour NUMBER;
BEGIN
    SELECT seqlogement.NEXTVAL INTO retour FROM dual;
    RETURN retour;
END;
/

-- 3. PERSONNE (habitant)
CREATE TABLE personne (
    id            VARCHAR2(20)  PRIMARY KEY,
    nom           VARCHAR2(100) NOT NULL,
    prenom        VARCHAR2(100),
    sexe          VARCHAR2(1)   CHECK (sexe IN ('M', 'F')),
    datenaissance DATE,
    lieunaissance VARCHAR2(100),
    cin           VARCHAR2(20),
    telephone     VARCHAR2(20)
);

CREATE SEQUENCE seqpersonne START WITH 1 INCREMENT BY 1;

CREATE OR REPLACE FUNCTION getseqpersonne RETURN NUMBER IS
    retour NUMBER;
BEGIN
    SELECT seqpersonne.NEXTVAL INTO retour FROM dual;
    RETURN retour;
END;
/

-- 4. RESIDENCE : historique des logements d'une personne
--    datesortie NULL  => la personne habite encore ce logement (résidence active)
CREATE TABLE residence (
    id          VARCHAR2(20) PRIMARY KEY,
    idpersonne  VARCHAR2(20) NOT NULL REFERENCES personne(id),
    idlogement  VARCHAR2(20) NOT NULL REFERENCES logement(id),
    dateentree  DATE         NOT NULL,
    datesortie  DATE,
    motif       VARCHAR2(200)
);

CREATE SEQUENCE seqresidence START WITH 1 INCREMENT BY 1;

CREATE OR REPLACE FUNCTION getseqresidence RETURN NUMBER IS
    retour NUMBER;
BEGIN
    SELECT seqresidence.NEXTVAL INTO retour FROM dual;
    RETURN retour;
END;
/

-- 5. VUES D'AFFICHAGE (convention APJ : suffixe _LIB = avec les libellés)

-- logement + nom du fokontany + nombre d'habitants actuels
CREATE OR REPLACE VIEW logement_lib AS
SELECT l.*,
       f.nom AS nomfokontany,
       (SELECT COUNT(*) FROM residence r
         WHERE r.idlogement = l.id AND r.datesortie IS NULL) AS nbhabitants
FROM logement l
JOIN fokontany f ON f.id = l.idfokontany;

-- résidence + nom de la personne + lot + fokontany
CREATE OR REPLACE VIEW residence_lib AS
SELECT r.*,
       p.nom, p.prenom,
       l.lot, l.idfokontany,
       f.nom AS nomfokontany
FROM residence r
JOIN personne p  ON p.id = r.idpersonne
JOIN logement l  ON l.id = r.idlogement
JOIN fokontany f ON f.id = l.idfokontany;

-- personne + son logement actuel (s'il en a un)
-- actif = 1 si la personne habite actuellement dans la commune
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
