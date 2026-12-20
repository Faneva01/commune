-- =====================================================================
-- GESTION DE COMMUNE - Lot 2 : actes et recettes
--   typeacte    : les actes délivrés par la commune et leur prix
--   demandeacte : une demande (demandeur + bénéficiaire), avec un état APJ
--                 1 = créée (à payer), 11 = payée, 0 = annulée
--   paiement    : l'encaissement d'une demande = une recette de la commune
-- =====================================================================

-- ---------------------------------------------------------------------
-- 1. TYPE D'ACTE
-- ---------------------------------------------------------------------
CREATE TABLE typeacte (
    id          VARCHAR2(20)  PRIMARY KEY,
    code        VARCHAR2(20)  NOT NULL UNIQUE,
    libelle     VARCHAR2(150) NOT NULL,
    prix        NUMBER(15,2)  NOT NULL CHECK (prix > 0),   -- chaque acte est payant
    description VARCHAR2(500)
);

CREATE SEQUENCE seqtypeacte START WITH 1 INCREMENT BY 1;

CREATE OR REPLACE FUNCTION getseqtypeacte RETURN NUMBER IS
    retour NUMBER;
BEGIN
    SELECT seqtypeacte.NEXTVAL INTO retour FROM dual;
    RETURN retour;
END;
/

-- ---------------------------------------------------------------------
-- 2. DEMANDE D'ACTE
--    montant     : prix de l'acte AU MOMENT de la demande (le prix peut changer ensuite)
--    idlogement  : logement du bénéficiaire au moment de la demande
--                  (sert aux recettes par fokontany / par logement ; NULL = hors commune)
-- ---------------------------------------------------------------------
CREATE TABLE demandeacte (
    id             VARCHAR2(20)  PRIMARY KEY,
    idtypeacte     VARCHAR2(20)  NOT NULL REFERENCES typeacte(id),
    iddemandeur    VARCHAR2(20)  NOT NULL REFERENCES personne(id),
    idbeneficiaire VARCHAR2(20)  NOT NULL REFERENCES personne(id),
    datedemande    DATE          NOT NULL,
    montant        NUMBER(15,2)  NOT NULL,
    idlogement     VARCHAR2(20)  REFERENCES logement(id),
    remarque       VARCHAR2(500),
    etat           NUMBER(2)     DEFAULT 1,
    iduser         VARCHAR2(20)              -- agent qui a saisi la demande (rempli par APJ)
);

CREATE SEQUENCE seqdemandeacte START WITH 1 INCREMENT BY 1;

CREATE OR REPLACE FUNCTION getseqdemandeacte RETURN NUMBER IS
    retour NUMBER;
BEGIN
    SELECT seqdemandeacte.NEXTVAL INTO retour FROM dual;
    RETURN retour;
END;
/

-- ---------------------------------------------------------------------
-- 3. PAIEMENT (recette) : une demande est payée une seule fois
-- ---------------------------------------------------------------------
CREATE TABLE paiement (
    id           VARCHAR2(20) PRIMARY KEY,          -- sert aussi de numéro de reçu
    iddemande    VARCHAR2(20) NOT NULL UNIQUE REFERENCES demandeacte(id),
    datepaiement DATE         NOT NULL,
    montant      NUMBER(15,2) NOT NULL,
    modepaiement VARCHAR2(30) NOT NULL,             -- ESPECES, MOBILE MONEY, CHEQUE
    iduser       VARCHAR2(20)
);

CREATE SEQUENCE seqpaiement START WITH 1 INCREMENT BY 1;

CREATE OR REPLACE FUNCTION getseqpaiement RETURN NUMBER IS
    retour NUMBER;
BEGIN
    SELECT seqpaiement.NEXTVAL INTO retour FROM dual;
    RETURN retour;
END;
/

-- ---------------------------------------------------------------------
-- 4. VUES D'AFFICHAGE
-- ---------------------------------------------------------------------

-- demande avec tous les libellés (liste, fiche, historique d'une personne)
CREATE OR REPLACE VIEW demandeacte_lib AS
SELECT d.*,
       t.code    AS codeacte,
       t.libelle AS libelleacte,
       dem.nom || ' ' || dem.prenom AS nomdemandeur,
       ben.nom || ' ' || ben.prenom AS nombeneficiaire,
       l.lot,
       l.idfokontany,
       f.nom AS nomfokontany,
       p.id  AS idpaiement,
       p.datepaiement,
       p.modepaiement,
       CASE d.etat WHEN 0 THEN 'Annulée' WHEN 1 THEN 'À payer' WHEN 11 THEN 'Payée' ELSE 'Autre' END AS etatlib
FROM demandeacte d
JOIN typeacte t      ON t.id = d.idtypeacte
JOIN personne dem    ON dem.id = d.iddemandeur
JOIN personne ben    ON ben.id = d.idbeneficiaire
LEFT JOIN logement l  ON l.id = d.idlogement
LEFT JOIN fokontany f ON f.id = l.idfokontany
LEFT JOIN paiement p  ON p.iddemande = d.id;

-- recettes encaissées : une ligne par paiement, avec le fokontany et le logement
-- (sert au tableau de bord)
CREATE OR REPLACE VIEW recette_lib AS
SELECT p.id,
       p.datepaiement,
       p.montant,
       p.modepaiement,
       d.id   AS iddemande,
       t.libelle AS libelleacte,
       d.idlogement,
       NVL(l.lot, 'Hors commune') AS lot,
       l.idfokontany,
       NVL(f.nom, 'Hors commune') AS nomfokontany
FROM paiement p
JOIN demandeacte d    ON d.id = p.iddemande
JOIN typeacte t       ON t.id = d.idtypeacte
LEFT JOIN logement l  ON l.id = d.idlogement
LEFT JOIN fokontany f ON f.id = l.idfokontany;
