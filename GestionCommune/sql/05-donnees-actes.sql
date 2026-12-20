-- -- =====================================================================
-- -- Données du lot 2 : types d'actes + quelques demandes et paiements
-- -- ATTENTION : les prix sont des exemples, à remplacer par les vrais tarifs
-- -- de la commune (modifiables dans l'application : menu Actes > Types d'actes).
-- -- =====================================================================

-- -- Types d'actes (liste de la note)
-- INSERT INTO typeacte VALUES ('TAC' || LPAD(getseqtypeacte, 6, '0'), 'NAIS_BULL',  'Bulletin de naissance', 1000, NULL);
-- INSERT INTO typeacte VALUES ('TAC' || LPAD(getseqtypeacte, 6, '0'), 'NAIS_COPIE', 'Copie d''acte de naissance', 2000, NULL);
-- INSERT INTO typeacte VALUES ('TAC' || LPAD(getseqtypeacte, 6, '0'), 'NAIS_DECL',  'Déclaration de naissance', 2000, 'Déclaration par les parents ou un témoin');
-- INSERT INTO typeacte VALUES ('TAC' || LPAD(getseqtypeacte, 6, '0'), 'DECES',      'Acte de décès', 2000, NULL);
-- INSERT INTO typeacte VALUES ('TAC' || LPAD(getseqtypeacte, 6, '0'), 'RESID',      'Certificat de résidence', 1500, NULL);
-- INSERT INTO typeacte VALUES ('TAC' || LPAD(getseqtypeacte, 6, '0'), 'MARIAGE',    'Acte de mariage', 10000, 'Mariage civil');
-- INSERT INTO typeacte VALUES ('TAC' || LPAD(getseqtypeacte, 6, '0'), 'DIVORCE',    'Transcription de divorce', 10000, NULL);
-- INSERT INTO typeacte VALUES ('TAC' || LPAD(getseqtypeacte, 6, '0'), 'CERTIF',     'Certification de copie conforme', 500, 'Copie comparée à l''original');
-- INSERT INTO typeacte VALUES ('TAC' || LPAD(getseqtypeacte, 6, '0'), 'LEGAL',      'Légalisation de signature', 500, 'Signature comparée à la signature originale');
-- INSERT INTO typeacte VALUES ('TAC' || LPAD(getseqtypeacte, 6, '0'), 'CHG_RES',    'Changement de résidence (inter-commune / inter-fokontany)', 3000, NULL);
-- INSERT INTO typeacte VALUES ('TAC' || LPAD(getseqtypeacte, 6, '0'), 'CHG_LOG',    'Changement de résidence inter-logement', 2000, NULL);
-- INSERT INTO typeacte VALUES ('TAC' || LPAD(getseqtypeacte, 6, '0'), 'CIN',        'Demande de CIN', 5000, NULL);

-- -- Demandes : (type, demandeur, bénéficiaire, date, logement du bénéficiaire, état)
-- -- Hery demande une copie d'acte de naissance pour son fils Mamy (payée il y a 5 jours)
-- INSERT INTO demandeacte VALUES ('DAC' || LPAD(getseqdemandeacte, 6, '0'),
--     (SELECT id FROM typeacte WHERE code = 'NAIS_COPIE'),
--     (SELECT id FROM personne WHERE nom = 'RAKOTO' AND prenom = 'Hery'),
--     (SELECT id FROM personne WHERE nom = 'RAKOTO' AND prenom = 'Mamy'),
--     TRUNC(SYSDATE) - 5, 2000, (SELECT id FROM logement WHERE lot = 'LOT II A 12'), 'Pour inscription scolaire', 11, '1');

-- -- Lalao : certificat de résidence pour elle-même (payée il y a 2 jours)
-- INSERT INTO demandeacte VALUES ('DAC' || LPAD(getseqdemandeacte, 6, '0'),
--     (SELECT id FROM typeacte WHERE code = 'RESID'),
--     (SELECT id FROM personne WHERE nom = 'RAKOTO' AND prenom = 'Lalao'),
--     (SELECT id FROM personne WHERE nom = 'RAKOTO' AND prenom = 'Lalao'),
--     TRUNC(SYSDATE) - 2, 1500, (SELECT id FROM logement WHERE lot = 'LOT II A 12'), NULL, 11, '1');

-- -- Soa : demande de CIN (payée aujourd'hui)
-- INSERT INTO demandeacte VALUES ('DAC' || LPAD(getseqdemandeacte, 6, '0'),
--     (SELECT id FROM typeacte WHERE code = 'CIN'),
--     (SELECT id FROM personne WHERE nom = 'RANDRIA' AND prenom = 'Soa'),
--     (SELECT id FROM personne WHERE nom = 'RANDRIA' AND prenom = 'Soa'),
--     TRUNC(SYSDATE), 5000, (SELECT id FROM logement WHERE lot = 'LOT VB 7 BIS'), 'Renouvellement', 11, '1');

-- -- Soa : légalisation de signature (pas encore payée)
-- INSERT INTO demandeacte VALUES ('DAC' || LPAD(getseqdemandeacte, 6, '0'),
--     (SELECT id FROM typeacte WHERE code = 'LEGAL'),
--     (SELECT id FROM personne WHERE nom = 'RANDRIA' AND prenom = 'Soa'),
--     (SELECT id FROM personne WHERE nom = 'RANDRIA' AND prenom = 'Soa'),
--     TRUNC(SYSDATE), 500, (SELECT id FROM logement WHERE lot = 'LOT VB 7 BIS'), NULL, 1, '1');

-- -- Tiana (parti de la commune) : certification de copie conforme, payée hier -> "Hors commune"
-- INSERT INTO demandeacte VALUES ('DAC' || LPAD(getseqdemandeacte, 6, '0'),
--     (SELECT id FROM typeacte WHERE code = 'CERTIF'),
--     (SELECT id FROM personne WHERE nom = 'RAZAFY' AND prenom = 'Tiana'),
--     (SELECT id FROM personne WHERE nom = 'RAZAFY' AND prenom = 'Tiana'),
--     TRUNC(SYSDATE) - 1, 500, NULL, NULL, 11, '1');

-- -- Paiements des demandes payées (état 11)
-- INSERT INTO paiement
-- SELECT 'PAI' || LPAD(getseqpaiement, 6, '0'), d.id, d.datedemande, d.montant, 'ESPECES', '1'
-- FROM demandeacte d
-- WHERE d.etat = 11;

-- COMMIT;
