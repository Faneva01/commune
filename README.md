# Gestion de commune

Application web de gestion d'une commune : fokontany, logements, habitants, état civil, actes payants et recettes.

Elle est écrite en **C# / ASP.NET Core MVC (.NET 8)** avec **APJ.NET**, le portage en .NET du framework Java APJ. La base de données est **Oracle 11g**, qui tourne dans un conteneur Docker.

---

## 1. Ce que fait le programme

| Menu | Ce qu'on y fait |
|---|---|
| **Fokontany** | Liste des quartiers de la commune (code, nom, chef fokontany). |
| **Logements** | Chaque logement est identifié par son **LOT**, avec son fokontany et son adresse. La fiche liste les habitants actuels. |
| **Habitants** | Fiche de chaque personne : identité, adresse actuelle, famille, historique des logements et des demandes d'actes. Une personne est **active** si elle habite la commune, **inactive** si elle en est partie. |
| **État civil** | Déclarations de **naissance**, **mariage**, **divorce** et **décès**. |
| **Actes** | Demandes d'actes (certificat de résidence, copie d'acte de naissance, légalisation…), paiement au guichet et reçu imprimable. |
| **Recettes** | Tableau de bord de l'argent encaissé sur une période : par jour, par fokontany, par logement, par acte et par mode de paiement. |
| **Tarifs** | Liste des actes et de leurs prix. |

La page d'accueil résume la commune : nombre de fokontany, de logements et d'habitants, recettes du jour et du mois, demandes en attente de paiement.

---

## 2. Ce qu'il faut installer

- **Linux** : le script de lancement est un script bash.
- **Docker** : votre utilisateur doit pouvoir lancer `docker` sans `sudo`.
- **SDK .NET 8**. Pour vérifier : `dotnet --version` doit afficher `8.x`.
- Une connexion Internet au premier lancement, pour télécharger les paquets NuGet. Les pages chargent aussi Bootstrap depuis Internet.

### Le conteneur Oracle

Le programme utilise un conteneur Docker nommé **`oracle`** : Oracle 11g, SID `EE`, port `1521`.

S'il n'existe pas encore sur votre machine, créez-le une seule fois :

```bash
docker run -d --name oracle -p 1521:1521 obsmartsoft/orcl.db.11g
```

Le premier démarrage d'Oracle peut prendre plusieurs minutes. Si votre conteneur porte un autre nom, changez la ligne `CONTENEUR=oracle` au début de `GestionCommune/lancer.sh`.

---

## 3. Lancer le programme

```bash
cd GestionCommune
./lancer.sh
```

Le script fait tout seul les étapes suivantes :

1. il démarre le conteneur Oracle et attend que la base réponde ;
2. il crée l'utilisateur Oracle `commune` (mot de passe `commune`) s'il n'existe pas ;
3. il crée les tables et ajoute des données d'exemple, seulement s'il manque des tables : une base existante n'est jamais effacée ;
4. il lance le site.

Ouvrez ensuite **http://localhost:5080** et connectez-vous :

| Identifiant | Mot de passe |
|---|---|
| `admin` | `admin` |

Pour arrêter le site, faites **Ctrl+C** dans le terminal. La base Oracle continue de tourner dans Docker.

### Repartir d'une base propre

```bash
./lancer.sh --reset
```

⚠️ Cette commande **supprime toutes les données** de l'utilisateur `commune`, puis recrée la base avec les données d'exemple.

---

## 4. Guide d'utilisation

### Ajouter un habitant
**Habitants → Nouvelle personne.** Chaque personne doit avoir un logement : on choisit son logement et sa date d'arrivée dans le même formulaire. La personne et son logement sont enregistrés ensemble, ou pas du tout en cas d'erreur.

### Déménagement
Sur la fiche de la personne, cliquez sur **Déménager** :
- **autre logement** : l'ancienne résidence est fermée à la date choisie et la nouvelle commence le même jour. L'historique est conservé ;
- **aucun logement** (« Quitte la commune ») : la personne devient inactive ;
- une personne inactive peut être **réinstallée** dans la commune.

Un déménagement crée aussi l'acte payant correspondant :
- dans le même fokontany : *changement inter-logement* ;
- vers un autre fokontany, ou pour une arrivée ou un départ de la commune : *changement de résidence*.

Décochez la case seulement pour corriger une erreur de saisie.

### État civil
Chaque déclaration met les fiches à jour **immédiatement** et crée l'acte à payer au guichet.

- **Naissance** : on saisit l'enfant, au moins un parent et un déclarant (un parent ou un témoin). L'enfant habite le logement de sa mère, ou de son père si la mère n'habite pas la commune.
- **Mariage** : l'un des époux doit habiter la commune, et son logement devient celui du couple. Le conjoint peut être :
  - une personne déjà enregistrée ;
  - une personne venue de l'extérieur, qu'on saisit directement dans le formulaire.

  Le conjoint **emménage automatiquement** dans le logement du couple. Les époux doivent être de sexe différent, avoir au moins 18 ans et ne pas être déjà mariés.
- **Divorce** : le mariage prend fin. Les adresses ne changent pas : utilisez « Déménager » si l'un des deux part.
- **Décès** : la date de décès est enregistrée, la personne quitte son logement et son conjoint devient veuf ou veuve. La fiche est conservée.

On peut aussi lancer ces déclarations depuis la fiche d'une personne, avec le bouton **État civil**.

### Demander et payer un acte
1. **Actes → Nouvelle demande** : choisissez l'acte, le **demandeur** (la personne au guichet) et le **bénéficiaire** (la personne concernée). Exemple : un père demande une copie d'acte de naissance pour son fils.
2. Le montant est le prix de l'acte ce jour-là. Changer un tarif plus tard ne modifie pas les demandes déjà faites.
3. Sur la fiche de la demande, choisissez la date et le mode de paiement (espèces, mobile money, chèque), puis cliquez sur **Enregistrer le paiement**. Le **reçu** s'ouvre et peut être imprimé.
4. Une demande non payée peut être **annulée**. Une demande payée, ou un acte d'état civil déjà appliqué, ne peut pas l'être.

États d'une demande : **À payer**, puis **Payée** ou **Annulée**.

### Recettes
**Recettes** affiche par défaut le mois en cours. Changez les dates pour une autre période. Chaque recette est rattachée au logement du bénéficiaire au moment de la demande, ou classée « Hors commune » s'il n'habitait pas la commune.

---

## 5. Données d'exemple

Elles sont ajoutées au premier lancement et après `--reset` :

- **3 fokontany** : Analakely, Isoraka et Ambohijatovo.
- **4 logements**.
- **5 personnes** :
  - la famille RAKOTO : Hery et Lalao, mariés, avec leur fils Mamy ;
  - RANDRIA Soa, qui a déjà déménagé une fois ;
  - RAZAFY Tiana, parti de la commune.
- **12 actes** avec des **prix d'exemple** : remplacez-les par les vrais tarifs dans **Tarifs**.
- Quelques demandes payées et une demande à payer.

---

## 6. Accéder directement à la base

`sqlplus` est fourni dans le conteneur. Pour ouvrir une console avec l'utilisateur de l'application :

```bash
docker exec -it oracle bash -c "su oracle -c 'export NLS_LANG=AMERICAN_AMERICA.AL32UTF8; sqlplus commune/commune'"
```

Pour la console administrateur, remplacez `commune/commune` par `/ as sysdba`.

Avec un outil graphique (SQL Developer, DBeaver…) :

| Hôte | Port | SID | Utilisateur | Mot de passe |
|---|---|---|---|---|
| localhost | 1521 | EE | commune | commune |

Tables principales :
- `fokontany`, `logement`, `personne`, `residence` (historique des logements) ;
- `lien` (conjoint et enfants) ;
- `typeacte`, `demandeacte`, `paiement` ;
- `historique` : toutes les actions faites dans l'application, avec leur auteur.

N'oubliez pas `COMMIT;` après une modification faite à la main.

---

## 7. Configuration

| Fichier | Rôle |
|---|---|
| `GestionCommune/apj.properties` | Connexion à la base : `url=jdbc:oracle:thin:@localhost:1521:EE`, `user`, `password`. |
| `GestionCommune/appsettings.json` | `"Carte": { "Active": false }` : la carte (Leaflet / OpenStreetMap) des logements est **désactivée**. Mettez `true` pour l'afficher sur les fiches. |
| `GestionCommune/lancer.sh` | Nom du conteneur, utilisateur Oracle et port du site (5080). |

---

## 8. Organisation du code

```
commune/
├── README.md               ce fichier
├── note.txt                cahier des charges et notes de travail
├── ApjDotnet/              framework APJ.NET (voir ApjDotnet/README.md)
│   ├── src/Apj.Core/       socle : accès aux données, recherche, états, historique, utilisateur
│   ├── src/Apj.Core2/      portage d'apj-core2 (menus, rapports, import Excel, QR code…)
│   ├── tests/              tests automatiques (dotnet test)
│   └── sql/                tables système du framework
└── GestionCommune/         l'application
    ├── Modeles/            une classe par table (Personne, Logement, DemandeActe…)
    ├── Services/           règles métier (déménagement, paiement, état civil)
    ├── Controllers/        une page = une action
    ├── Views/              pages HTML (Razor + Bootstrap)
    ├── sql/                création des tables (02, 04, 06) et données d'exemple (03, 05, 07)
    └── lancer.sh           script de lancement
```

Le principe APJ en bref :
- une classe du dossier `Modeles` correspond à une table ;
- ses propriétés correspondent aux colonnes ;
- les identifiants sont générés avec un préfixe : `PRS000001` pour une personne, `DAC000001` pour une demande ;
- l'enregistrement, la recherche et l'historique sont fournis par le framework.

---

## 9. Problèmes fréquents

| Problème | Solution |
|---|---|
| `address already in use` sur le port 5080 | Le site tourne déjà dans un autre terminal : arrêtez-le, ou lancez sur un autre port avec `cd GestionCommune && dotnet run --urls http://localhost:5090`. |
| Le script s'arrête au premier lancement d'Oracle | Oracle n'avait pas fini de démarrer. Attendez une ou deux minutes, puis relancez `./lancer.sh`. |
| `permission denied` avec docker | Ajoutez votre utilisateur au groupe `docker` (`sudo usermod -aG docker $USER`), puis reconnectez-vous. |
| Accents mal affichés dans sqlplus | Utilisez la commande de la section 6, qui contient `NLS_LANG`. |
| Une page renvoie vers la connexion | La session a expiré (2 h) : reconnectez-vous. |

---

## 10. Limites actuelles

- Les **prix des actes** sont des exemples.
- Un **acte d'état civil** (naissance, mariage, divorce, décès) ne peut pas être annulé depuis l'application. Une erreur de saisie se corrige pour l'instant directement en base.
- La **carte** est désactivée par défaut.
- Il n'y a qu'un seul compte, `admin`. La gestion des utilisateurs et des droits du framework existe, mais elle n'a pas encore d'écran.
