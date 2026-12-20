-- =====================================================================
-- Données de test
-- Les ID sont générés avec les mêmes fonctions que l'application :
-- 'FKT' || LPAD(getseqfokontany, 6, '0')  =>  FKT000001
--
-- Attention : on ne devine pas les ID (Oracle 11.2.0.1 peut sauter une valeur
-- de séquence au 1er INSERT d'une table neuve). On retrouve donc les parents
-- par une sous-requête (code du fokontany, LOT du logement, nom de la personne).
-- =====================================================================

-- Fokontany
INSERT INTO fokontany VALUES ('FKT' || LPAD(getseqfokontany, 6, '0'), 'FKT-01', 'Analakely',    'Rakoto Jean');
INSERT INTO fokontany VALUES ('FKT' || LPAD(getseqfokontany, 6, '0'), 'FKT-02', 'Isoraka',      'Rabe Marie');
INSERT INTO fokontany VALUES ('FKT' || LPAD(getseqfokontany, 6, '0'), 'FKT-03', 'Ambohijatovo', 'Randria Paul');

-- Logements (coordonnées autour d'Antananarivo)
INSERT INTO logement VALUES ('LOG' || LPAD(getseqlogement, 6, '0'), 'LOT II A 12',
    (SELECT id FROM fokontany WHERE code = 'FKT-01'), 'Rue du marché', -18.905200, 47.525600);
INSERT INTO logement VALUES ('LOG' || LPAD(getseqlogement, 6, '0'), 'LOT II A 13',
    (SELECT id FROM fokontany WHERE code = 'FKT-01'), 'Rue du marché', -18.905500, 47.526100);
INSERT INTO logement VALUES ('LOG' || LPAD(getseqlogement, 6, '0'), 'LOT IVG 45',
    (SELECT id FROM fokontany WHERE code = 'FKT-02'), 'Avenue de l''Indépendance', -18.912300, 47.522400);
INSERT INTO logement VALUES ('LOG' || LPAD(getseqlogement, 6, '0'), 'LOT VB 7 BIS',
    (SELECT id FROM fokontany WHERE code = 'FKT-03'), 'Près du lac', -18.911000, 47.530800);

-- Personnes
INSERT INTO personne VALUES ('PRS' || LPAD(getseqpersonne, 6, '0'), 'RAKOTO',  'Hery',  'M', TO_DATE('12/03/1985','DD/MM/YYYY'), 'Antananarivo', '101211000001', '0340000001');
INSERT INTO personne VALUES ('PRS' || LPAD(getseqpersonne, 6, '0'), 'RAKOTO',  'Lalao', 'F', TO_DATE('25/07/1988','DD/MM/YYYY'), 'Antsirabe',    '101211000002', '0340000002');
INSERT INTO personne VALUES ('PRS' || LPAD(getseqpersonne, 6, '0'), 'RAKOTO',  'Mamy',  'M', TO_DATE('02/01/2012','DD/MM/YYYY'), 'Antananarivo', NULL,           NULL);
INSERT INTO personne VALUES ('PRS' || LPAD(getseqpersonne, 6, '0'), 'RANDRIA', 'Soa',   'F', TO_DATE('14/11/1990','DD/MM/YYYY'), 'Toamasina',    '101211000004', '0330000004');
INSERT INTO personne VALUES ('PRS' || LPAD(getseqpersonne, 6, '0'), 'RAZAFY',  'Tiana', 'M', TO_DATE('30/05/1979','DD/MM/YYYY'), 'Fianarantsoa', '101211000005', '0320000005');

-- Résidences
-- La famille RAKOTO habite le LOT II A 12
INSERT INTO residence VALUES ('RES' || LPAD(getseqresidence, 6, '0'),
    (SELECT id FROM personne WHERE nom = 'RAKOTO' AND prenom = 'Hery'),
    (SELECT id FROM logement WHERE lot = 'LOT II A 12'),
    TO_DATE('01/01/2015','DD/MM/YYYY'), NULL, 'Installation');
INSERT INTO residence VALUES ('RES' || LPAD(getseqresidence, 6, '0'),
    (SELECT id FROM personne WHERE nom = 'RAKOTO' AND prenom = 'Lalao'),
    (SELECT id FROM logement WHERE lot = 'LOT II A 12'),
    TO_DATE('01/01/2015','DD/MM/YYYY'), NULL, 'Installation');
INSERT INTO residence VALUES ('RES' || LPAD(getseqresidence, 6, '0'),
    (SELECT id FROM personne WHERE nom = 'RAKOTO' AND prenom = 'Mamy'),
    (SELECT id FROM logement WHERE lot = 'LOT II A 12'),
    TO_DATE('02/01/2012','DD/MM/YYYY'), NULL, 'Naissance');

-- RANDRIA Soa a déménagé d'Isoraka vers Ambohijatovo
INSERT INTO residence VALUES ('RES' || LPAD(getseqresidence, 6, '0'),
    (SELECT id FROM personne WHERE nom = 'RANDRIA' AND prenom = 'Soa'),
    (SELECT id FROM logement WHERE lot = 'LOT IVG 45'),
    TO_DATE('10/02/2018','DD/MM/YYYY'), TO_DATE('31/08/2023','DD/MM/YYYY'), 'Installation');
INSERT INTO residence VALUES ('RES' || LPAD(getseqresidence, 6, '0'),
    (SELECT id FROM personne WHERE nom = 'RANDRIA' AND prenom = 'Soa'),
    (SELECT id FROM logement WHERE lot = 'LOT VB 7 BIS'),
    TO_DATE('31/08/2023','DD/MM/YYYY'), NULL, 'Déménagement');

-- RAZAFY Tiana a quitté la commune (il est donc inactif)
INSERT INTO residence VALUES ('RES' || LPAD(getseqresidence, 6, '0'),
    (SELECT id FROM personne WHERE nom = 'RAZAFY' AND prenom = 'Tiana'),
    (SELECT id FROM logement WHERE lot = 'LOT II A 13'),
    TO_DATE('05/05/2010','DD/MM/YYYY'), TO_DATE('15/09/2024','DD/MM/YYYY'), 'Installation');

COMMIT;
