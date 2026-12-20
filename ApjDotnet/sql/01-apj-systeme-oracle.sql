-- =====================================================================================
-- APJ.NET — tables système du framework (Oracle)
-- Reconstituées à partir des classes d'apj-core / apj-core2 (attributs = colonnes).
-- Convention APJ : une séquence seqXXX + une FONCTION getseqXXX par table (le framework
-- appelle « select getseqxxx from dual »), clés texte PREFIXE000001.
-- =====================================================================================

-- Fonction utilitaire : crée séquence + fonction getseq en une ligne
CREATE OR REPLACE PROCEDURE apj_creer_sequence(p_sequence VARCHAR2, p_fonction VARCHAR2) AS
BEGIN
    EXECUTE IMMEDIATE 'CREATE SEQUENCE ' || p_sequence || ' START WITH 1 INCREMENT BY 1 NOCACHE';
    EXECUTE IMMEDIATE 'CREATE OR REPLACE FUNCTION ' || p_fonction || ' RETURN NUMBER IS r NUMBER; BEGIN SELECT '
        || p_sequence || '.NEXTVAL INTO r FROM DUAL; RETURN r; END;';
END;
/

-- ------------------------------------------------------------------ historique (historique.MapHistorique)
CREATE TABLE historique (
    idhistorique   VARCHAR2(100) PRIMARY KEY,
    datehistorique DATE,
    heure          VARCHAR2(20),
    objet          VARCHAR2(255),
    action         VARCHAR2(255),
    idutilisateur  VARCHAR2(100),
    refobjet       VARCHAR2(100)
);
EXEC apj_creer_sequence('seqhistorique', 'getSeqHistorique');

-- ------------------------------------------------------------------ rôles et utilisateurs
CREATE TABLE roles (                       -- historique.MapRoles / utilisateur.Role
    idrole   VARCHAR2(100) PRIMARY KEY,
    descrole VARCHAR2(255),
    rang     NUMBER(10) DEFAULT 1
);
EXEC apj_creer_sequence('seqroles', 'getSeqRoles');

CREATE TABLE utilisateur (                 -- historique.MapUtilisateur / utilisateur.Utilisateur
    refuser   NUMBER(10) PRIMARY KEY,      -- entier : cas particulier du framework
    loginuser VARCHAR2(100) UNIQUE NOT NULL,
    pwduser   VARCHAR2(255),
    idrole    VARCHAR2(100) REFERENCES roles(idrole),
    nomuser   VARCHAR2(255),
    adruser   VARCHAR2(255),               -- direction
    teluser   VARCHAR2(50)
);
EXEC apj_creer_sequence('sequtilisateur', 'getSeqUtilisateur');

-- vue lue par utilisateur.UtilisateurRole / historique.MapUtilisateurServiceDirection
CREATE OR REPLACE VIEW utilisateurrole AS
SELECT u.refuser, u.loginuser, u.pwduser, u.idrole, u.nomuser, u.adruser, u.teluser,
       r.rang, u.adruser AS direction, CAST(NULL AS VARCHAR2(100)) AS service,
       CAST(NULL AS VARCHAR2(100)) AS codeetablissement
FROM utilisateur u LEFT JOIN roles r ON r.idrole = u.idrole;

CREATE TABLE utilisateur_interim (         -- utilisateur.UtilisateurInterim
    id                 VARCHAR2(100) PRIMARY KEY,
    iduser_interim     VARCHAR2(100),
    iduser_a_remplacer VARCHAR2(100),
    daty               DATE,
    date_debut         DATE,
    date_fin           DATE,
    etat               NUMBER(10) DEFAULT 1,
    iduser             VARCHAR2(100)
);
EXEC apj_creer_sequence('sequtilisateurinterim', 'getSeqUtilisateurInterim');

CREATE TABLE cnaps_user (                  -- mg.cnaps.utilisateur.CNAPSUser (requis par le menu par service/direction)
    id               VARCHAR2(100) PRIMARY KEY,
    code_dr          VARCHAR2(100),
    user_init        VARCHAR2(100),
    agent_mo         VARCHAR2(100),
    agent_disponible VARCHAR2(100),
    username         VARCHAR2(100),
    code_service     VARCHAR2(100),
    id_utilisateur   VARCHAR2(100)
);
EXEC apj_creer_sequence('seqcnapsuser', 'getSeqcnapsuser');

CREATE TABLE userhomepage (                -- utilisateur.HomePageURL
    id          VARCHAR2(100) PRIMARY KEY,
    codeservice VARCHAR2(100),
    urlpage     VARCHAR2(500),
    idrole      VARCHAR2(100),
    codedir     VARCHAR2(100)
);
EXEC apj_creer_sequence('seqhomepageurl', 'getSeqHomePageURL');

-- ------------------------------------------------------------------ droits
CREATE TABLE action (                      -- utilisateur.Action (TypeObjet-like)
    id    VARCHAR2(100) PRIMARY KEY,
    val   VARCHAR2(255),
    desce VARCHAR2(255)
);
EXEC apj_creer_sequence('seqact', 'SEQ_ACT');

CREATE TABLE restriction (                 -- utilisateur.Restriction / modules.GestionRole
    id           VARCHAR2(100) PRIMARY KEY,
    idrole       VARCHAR2(100),
    idaction     VARCHAR2(100),
    tablename    VARCHAR2(100),
    autorisation VARCHAR2(20),
    description  VARCHAR2(255),
    iddirection  VARCHAR2(100)
);
EXEC apj_creer_sequence('seqrestriction', 'getSeqRestriction');

-- liste des tables proposées par l'écran des restrictions (config.Table / GestionRole)
CREATE OR REPLACE VIEW matable AS SELECT LOWER(table_name) AS table_name FROM user_tables;

-- ------------------------------------------------------------------ menu dynamique
CREATE TABLE menudynamique (               -- menu.MenuDynamique
    id      VARCHAR2(100) PRIMARY KEY,
    libelle VARCHAR2(100),
    icone   VARCHAR2(250),                  -- classe Font Awesome : 'fa fa-home'
    href    VARCHAR2(500),                  -- NULL pour un menu parent
    rang    NUMBER(10),                     -- ordre parmi les frères
    niveau  NUMBER(10),                     -- profondeur (1 = racine)
    id_pere VARCHAR2(100)
);
EXEC apj_creer_sequence('seqmenud', 'getSeqmenud');

CREATE TABLE usermenu (                    -- utilisateur.UserMenu
    id          VARCHAR2(100) PRIMARY KEY,
    idmenu      VARCHAR2(100) REFERENCES menudynamique(id),
    refuser     VARCHAR2(100),              -- un utilisateur, ou '*' pour tous
    idrole      VARCHAR2(100),
    codeservice VARCHAR2(100),
    codedir     VARCHAR2(100),
    interdit    NUMBER(1) DEFAULT 0         -- 0/NULL autorisé, 1 interdit
);
EXEC apj_creer_sequence('sequsermenu', 'getSeqUserMenu');

-- ------------------------------------------------------------------ organisation
CREATE TABLE direction (                   -- lc.Direction
    iddir       VARCHAR2(100) PRIMARY KEY,
    libelledir  VARCHAR2(255),
    descdir     VARCHAR2(500),
    iddirecteur NUMBER(10),
    abbrevdir   VARCHAR2(50)
);
EXEC apj_creer_sequence('seqdirection', 'getSeqDirection');

CREATE TABLE log_service (                 -- mg.cnaps.log.LogService
    id           VARCHAR2(100) PRIMARY KEY,
    libelle      VARCHAR2(255),
    code_dr      VARCHAR2(100),
    dr_rattache  VARCHAR2(100),
    code_service VARCHAR2(100)
);
EXEC apj_creer_sequence('seqlogservice', 'GETSEQLOGSERVICE');

CREATE TABLE responsable (                 -- responsable.Responsable
    id  VARCHAR2(100) PRIMARY KEY,
    nom VARCHAR2(255)
);
EXEC apj_creer_sequence('seqresponsable', 'getseqresponsable');

CREATE TABLE configuration (               -- mg.cnaps.configuration.Configuration
    id            VARCHAR2(100) PRIMARY KEY,
    valmin        VARCHAR2(255),
    valmax        VARCHAR2(255),
    desce         VARCHAR2(500),
    remarque      VARCHAR2(500),
    daty          DATE,
    typeconfig    VARCHAR2(100),
    compte_credit VARCHAR2(100)
);
EXEC apj_creer_sequence('seqconfiguration', 'getSeqConfiguration');

-- ------------------------------------------------------------------ messagerie / notifications
CREATE TABLE message (                     -- mg.cnaps.messagecommunication.Message
    id             VARCHAR2(100) PRIMARY KEY,
    idconversation VARCHAR2(100),
    sender         VARCHAR2(100),
    receiver       VARCHAR2(100),
    msg            VARCHAR2(2000),
    dateheure      TIMESTAMP,
    statut         VARCHAR2(50)
);
EXEC apj_creer_sequence('seqmessage', 'getSeqmessage');

CREATE TABLE notification (                -- mg.cnaps.notification.NotificationMessage
    id              VARCHAR2(100) PRIMARY KEY,
    message         VARCHAR2(2000),
    daty            DATE,
    objet           VARCHAR2(255),
    destinataire    VARCHAR2(255),
    idobjet         VARCHAR2(100),
    lien            VARCHAR2(500),
    service         VARCHAR2(100),
    direction       VARCHAR2(100),
    priorite        NUMBER(10) DEFAULT 0,
    classee         NUMBER(10) DEFAULT 0,
    heure           VARCHAR2(20),
    iduser_recevant VARCHAR2(100),
    prestation      VARCHAR2(255),
    iduser          VARCHAR2(100),
    etat            NUMBER(10) DEFAULT 0
);
EXEC apj_creer_sequence('seqnotification', 'getSeqNotification');

CREATE TABLE notif_detail (                -- mg.cnaps.notification.NotificationDetail (lecture par utilisateur)
    id      VARCHAR2(100) PRIMARY KEY,
    idnotif VARCHAR2(100) REFERENCES notification(id),
    refuser VARCHAR2(100),
    nom     VARCHAR2(255),
    prenom  VARCHAR2(255),
    iduser  VARCHAR2(100),
    idobjet VARCHAR2(100)
);
EXEC apj_creer_sequence('seqnotifdetail', 'getSeqNOTIFDETAIL');

-- ------------------------------------------------------------------ fichiers, PDF, QR codes
CREATE TABLE attacher_fichier (            -- mg.spat.AttacherFichier / service.UploadService
    id      VARCHAR2(100) PRIMARY KEY,
    chemin  VARCHAR2(1000),
    libelle VARCHAR2(255),
    mere    VARCHAR2(100)
);
EXEC apj_creer_sequence('seqattacherfichier', 'GETSEQ_ATTACHER_FICHIER');

CREATE TABLE serveur_pdf_cnaps (           -- reporting.ServeurPDF / UtilitaireServeurPDF
    id        VARCHAR2(100) PRIMARY KEY,
    nom_objet VARCHAR2(255),
    idobjet   VARCHAR2(100),
    remarque  VARCHAR2(500),
    etat      NUMBER(10) DEFAULT 1,
    iduser    VARCHAR2(100)
);
EXEC apj_creer_sequence('seqserveurpdfcnaps', 'getSeqServeurPdfCnaps');

CREATE TABLE cnaps_qr_code (               -- qrcode.generator.UtilitaireQrCode
    id     VARCHAR2(100) PRIMARY KEY,
    objet  VARCHAR2(255),
    qrcode BLOB
);

-- ------------------------------------------------------------------ données minimales
INSERT INTO roles (idrole, descrole, rang) VALUES ('admin', 'Administrateur', 10);
INSERT INTO roles (idrole, descrole, rang) VALUES ('agent', 'Agent de saisie', 1);
-- mot de passe en clair ici : remplacez par votre mécanisme (UserEJBBean.VerifierMotDePasse)
INSERT INTO utilisateur (refuser, loginuser, pwduser, idrole, nomuser) VALUES (getSeqUtilisateur, 'admin', 'admin', 'admin', 'Administrateur');
INSERT INTO menudynamique (id, libelle, icone, href, rang, niveau, id_pere) VALUES ('MENUDYN_ACC', 'Accueil', 'fa fa-home', 'module?but=accueil', 1, 1, NULL);
INSERT INTO usermenu (id, idmenu, refuser, interdit) VALUES ('UM_ACC_ALL', 'MENUDYN_ACC', '*', 0);
COMMIT;
