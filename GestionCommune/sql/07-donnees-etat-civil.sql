-- -- =====================================================================
-- -- Données du lot 3 : la famille RAKOTO
-- --   Hery et Lalao sont mariés depuis le 12/06/2010, Mamy est leur fils.
-- -- =====================================================================
-- INSERT INTO lien (id, typelien, idpersonne1, idpersonne2, datedebut)
-- VALUES ('LIE' || LPAD(getseqlien, 6, '0'), 'CONJOINT',
--     (SELECT id FROM personne WHERE nom = 'RAKOTO' AND prenom = 'Hery'),
--     (SELECT id FROM personne WHERE nom = 'RAKOTO' AND prenom = 'Lalao'),
--     TO_DATE('12/06/2010', 'DD/MM/YYYY'));

-- INSERT INTO lien (id, typelien, idpersonne1, idpersonne2, datedebut)
-- VALUES ('LIE' || LPAD(getseqlien, 6, '0'), 'ENFANT',
--     (SELECT id FROM personne WHERE nom = 'RAKOTO' AND prenom = 'Hery'),
--     (SELECT id FROM personne WHERE nom = 'RAKOTO' AND prenom = 'Mamy'),
--     -- TO_DATE('02/01/2012', 'DD/MM/YYYY'));

-- INSERT INTO lien (id, typelien, idpersonne1, idpersonne2, datedebut)
-- VALUES ('LIE' || LPAD(getseqlien, 6, '0'), 'ENFANT',
--     (SELECT id FROM personne WHERE nom = 'RAKOTO' AND prenom = 'Lalao'),
--     (SELECT id FROM personne WHERE nom = 'RAKOTO' AND prenom = 'Mamy'),
--     TO_DATE('02/01/2012', 'DD/MM/YYYY'));

-- COMMIT;
