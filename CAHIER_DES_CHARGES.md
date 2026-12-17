# CAHIER DES CHARGES GÉNÉRAL ET TECHNIQUE
# ALP — AUDIT LOGS PLATFORM

**Version :** 1.0  
**Date :** Décembre 2026  
**Nom du projet :** ALP (Audit Logs Platform)  
**Type de produit :** Plateforme centralisée de collecte, de gestion, de consultation et de vérification des journaux d'audit.  
**Architecture :** Microservices  
**Nature :** Plateforme indépendante, extensible et multi-langage.

---

# 1. PRÉSENTATION DU PROJET

## 1.1. Contexte

Les applications informatiques produisent de nombreuses informations relatives aux opérations réalisées par leurs utilisateurs, leurs administrateurs et leurs composants internes.

Ces informations permettent notamment de savoir :

- Qui a réalisé une action ?
- Quelle action a été effectuée ?
- Sur quelle ressource ?
- À quelle date et à quelle heure ?
- Quelle était la valeur avant modification ?
- Quelle est la nouvelle valeur ?
- L'opération a-t-elle réussi ou échoué ?
- Depuis quelle application ou quel environnement l'action a-t-elle été effectuée ?

Cependant, ces informations sont souvent dispersées dans différentes applications, bases de données et fichiers.

Leur centralisation, leur conservation, leur recherche et leur vérification représentent un enjeu important pour la sécurité, la traçabilité et la gouvernance des systèmes d'information.

ALP vise à répondre à ce besoin en proposant une plateforme spécialisée dans la gestion des journaux d'audit.

## 1.2. Présentation de la solution

ALP est une plateforme indépendante permettant aux organisations et aux développeurs de centraliser les événements d'audit provenant de plusieurs applications, indépendamment de leurs langages et frameworks de développement.

La plateforme fournit :

- Un système centralisé de réception des événements d'audit.
- Des SDK pour faciliter l'intégration dans différentes applications.
- Des mécanismes de collecte automatique des événements compatibles.
- Une API pour l'enregistrement explicite des actions métier.
- Un système de stockage et de conservation.
- Un explorateur permettant de rechercher et consulter les historiques.
- Des mécanismes de protection et de vérification de l'intégrité des journaux.
- Des outils de génération de rapports et d'exportation.
- Une gestion des organisations, projets, applications et environnements.
- Des mécanismes de contrôle d'accès et de politiques d'audit.

## 1.3. Vision du produit

Faire d'ALP une infrastructure universelle et réutilisable de traçabilité des actions applicatives, intégrable dans des projets de différentes technologies avec un minimum de code côté développeur.

ALP doit pouvoir accompagner aussi bien une petite application qu'un système d'information composé de plusieurs applications et services distribués.

---

# 2. OBJECTIFS DU PROJET

## 2.1. Objectif général

Développer une plateforme spécialisée permettant de collecter, centraliser, traiter, stocker, rechercher, consulter, conserver et vérifier les événements d'audit issus de différentes applications.

## 2.2. Objectifs spécifiques

1. Proposer une API centralisée de réception des événements d'audit.
2. Développer des SDK multi-langages.
3. Faciliter la capture des actions utilisateurs et des modifications de données.
4. Permettre la traçabilité des opérations administratives et métier.
5. Centraliser les événements provenant de plusieurs applications.
6. Identifier précisément l'acteur, la ressource et l'opération concernée.
7. Permettre la reconstitution chronologique des opérations.
8. Protéger les journaux contre les modifications non autorisées.
9. Fournir des mécanismes de vérification de l'intégrité.
10. Gérer les politiques de conservation et de masquage des données.
11. Permettre la consultation et l'exportation des journaux.
12. Garantir l'isolation des données entre organisations.
13. Proposer plusieurs modes de déploiement.
14. Permettre l'évolution indépendante des composants grâce aux microservices.

## 2.3. Principes fondamentaux

ALP doit respecter les principes suivants :

- Universalité : intégration possible avec plusieurs langages.
- Interopérabilité : contrats d'événements indépendants des technologies clientes.
- Modularité : services autonomes et spécialisés.
- Sécurité : protection des données et des accès.
- Intégrité : vérification des journaux conservés.
- Traçabilité : identification des acteurs et des opérations.
- Extensibilité : ajout progressif de fonctionnalités et de connecteurs.
- Fiabilité : gestion des erreurs de transmission et des doublons.
- Indépendance : possibilité de déploiement dans différentes infrastructures.

---

# 3. PÉRIMÈTRE FONCTIONNEL

## 3.1. Fonctionnalités incluses

ALP couvre exclusivement les fonctionnalités liées aux journaux d'audit.

### A. Audit des actions utilisateurs

La plateforme doit permettre d'enregistrer :

- Les connexions et déconnexions.
- Les tentatives d'authentification.
- Les créations d'enregistrements.
- Les modifications d'informations.
- Les suppressions.
- Les consultations sensibles lorsqu'elles sont instrumentées.
- Les opérations administratives.
- Les changements de permissions.
- Les validations et approbations.
- Les opérations métier importantes.

### B. Audit des modifications de données

Pour les opérations concernées, ALP doit pouvoir conserver :

- L'identifiant de l'acteur.
- Le type de ressource.
- L'identifiant de la ressource.
- Le type d'opération.
- Les anciennes valeurs.
- Les nouvelles valeurs.
- La date de l'opération.
- L'application source.
- Le résultat de l'opération.

Exemple :

Un administrateur modifie le numéro de téléphone d'un client.

ALP doit pouvoir enregistrer :

- Acteur : administrateur 42.
- Action : CUSTOMER_UPDATED.
- Ressource : Customer.
- Identifiant : 125.
- Ancienne valeur : numéro précédent.
- Nouvelle valeur : numéro actualisé.
- Date : date de l'opération.
- Source : application de gestion commerciale.

Les valeurs sensibles doivent être masquées ou exclues selon les politiques définies.

### C. Audit de sécurité

ALP doit pouvoir recevoir et conserver des événements tels que :

- Connexion réussie.
- Échec d'authentification.
- Déconnexion.
- Changement de mot de passe, sans enregistrer le mot de passe.
- Modification des rôles.
- Modification des permissions.
- Révocation d'une session.
- Tentative d'accès refusée.
- Modification des paramètres de sécurité.

### D. Audit inter-applications

La plateforme doit permettre de centraliser les événements provenant de plusieurs applications et de les associer à une même organisation, un même projet ou un même environnement.

Elle doit également permettre de corréler les événements associés à une même opération métier lorsqu'un identifiant de corrélation est fourni.

### E. Consultation et recherche

Les utilisateurs autorisés doivent pouvoir :

- Consulter les événements.
- Rechercher par acteur.
- Rechercher par application.
- Rechercher par ressource.
- Rechercher par action.
- Filtrer par période.
- Filtrer par environnement.
- Filtrer par résultat.
- Consulter les détails d'un événement.
- Reconstituer l'historique d'une ressource.
- Reconstituer l'activité d'un utilisateur.

### F. Intégrité et preuve

La plateforme doit proposer des mécanismes permettant de vérifier que les événements conservés n'ont pas été altérés.

Elle doit également permettre de produire des exports accompagnés de preuves de vérification.

---

# 4. FONCTIONNALITÉS EXCLUES

ALP n'a pas vocation à devenir une plateforme générale d'observabilité.

Les éléments suivants ne font pas partie de son périmètre :

- Monitoring général des serveurs.
- Surveillance des performances des applications.
- Gestion générale des métriques.
- Agrégation de tous les fichiers de logs techniques.
- Analyse avancée des exceptions.
- Remplacement de Grafana, Datadog ou Sentry.
- Création d'applications sans programmation.
- Constructeur visuel de workflows.
- Plateforme de gestion générale des infrastructures.

Les erreurs et exceptions peuvent être enregistrées lorsqu'elles représentent un événement d'audit pertinent, mais ALP ne doit pas devenir un outil spécialisé dans leur diagnostic.

---

# 5. ARCHITECTURE GÉNÉRALE

## 5.1. Choix architectural

L'architecture retenue est une architecture distribuée basée sur les microservices.

Chaque microservice possède :

- Une responsabilité métier clairement définie.
- Son propre code.
- Ses propres règles métier.
- Sa propre configuration.
- Sa propre base de données ou son propre espace de persistance.
- Ses propres interfaces de communication.
- Son propre cycle de développement et de déploiement.

Les communications seront organisées autour de deux mécanismes :

**Communication synchrone :**
- REST API pour les opérations nécessitant une réponse immédiate.
- gRPC pourra être introduit ultérieurement si certains échanges internes le justifient.

**Communication asynchrone :**
- RabbitMQ pour la transmission des événements entre services.

## 5.2. Architecture logique

Le système sera organisé autour des composants suivants :

1. Applications clientes.
2. SDK et connecteurs.
3. API Gateway.
4. Microservices métier.
5. Message Broker.
6. Stockage des données.
7. Interface d'administration.
8. Infrastructure de déploiement.

Flux général :

Applications clientes → SDK → API Gateway → Ingestion Service → RabbitMQ → Processing Service → Storage Service → Query Service → Dashboard.

Le service d'intégrité intervient dans le processus de protection et de vérification des événements.

---

# 6. DESCRIPTION DES MICROSERVICES

## 6.1. API Gateway

**Responsabilité :** fournir le point d'entrée central des API ALP.

Fonctionnalités :

- Routage des requêtes.
- Authentification des requêtes.
- Vérification des jetons et des clés API.
- Limitation du nombre de requêtes.
- Gestion des versions d'API.
- Transmission des requêtes vers les services concernés.
- Gestion des erreurs communes.
- Propagation des identifiants de corrélation.

L'API Gateway ne doit pas contenir les règles métier des autres services.

## 6.2. Identity Service

**Responsabilité :** gérer les identités et les accès des utilisateurs et des services.

Fonctionnalités :

- Inscription et authentification.
- Gestion des comptes.
- Gestion des sessions.
- Réinitialisation des accès.
- Gestion des rôles.
- Gestion des permissions.
- Authentification des services.
- Gestion des clés et identifiants d'accès selon leur cycle de vie.
- Révocation des accès.

Le service doit prendre en charge un système RBAC (Role-Based Access Control).

## 6.3. Tenant Service

**Responsabilité :** gérer les organisations clientes.

Fonctionnalités :

- Création d'une organisation.
- Modification des informations.
- Activation et désactivation.
- Gestion des membres.
- Gestion des paramètres organisationnels.
- Isolation des données.
- Gestion des limites et quotas éventuels.

Chaque événement d'audit doit être associé à une organisation.

## 6.4. Project Service

**Responsabilité :** gérer les projets et les applications enregistrés dans ALP.

Fonctionnalités :

- Création de projets.
- Enregistrement des applications.
- Gestion des environnements.
- Gestion des identifiants d'application.
- Gestion des configurations d'intégration.
- Activation et désactivation d'une application.
- Consultation de l'activité de collecte.

Les environnements minimums sont :

- Development.
- Testing.
- Staging.
- Production.

## 6.5. Ingestion Service

**Responsabilité :** recevoir les événements d'audit envoyés par les SDK et connecteurs.

Fonctionnalités :

- Réception des événements.
- Réception des lots d'événements.
- Validation du schéma.
- Vérification de l'authenticité de la source.
- Vérification de l'organisation et du projet.
- Contrôle des tailles de requêtes.
- Vérification des identifiants d'événements.
- Application des limites de réception.
- Publication des événements valides dans RabbitMQ.
- Retour d'un accusé de réception.

Le service doit gérer les événements invalides et les rejeter avec une réponse explicite.

Il doit distinguer :

- Événement reçu.
- Événement accepté.
- Événement transmis au traitement.
- Événement effectivement persisté.

Un accusé d'acceptation ne doit jamais être présenté comme une preuve de persistance définitive.

## 6.6. Processing Service

**Responsabilité :** préparer les événements avant leur stockage.

Fonctionnalités :

- Normalisation des événements.
- Enrichissement avec les informations disponibles.
- Classification des événements.
- Application des règles de masquage.
- Détection des doublons.
- Vérification des métadonnées.
- Gestion des identifiants de corrélation.
- Préparation des informations nécessaires à l'intégrité.
- Transmission vers le stockage.

Les événements doivent conserver leur provenance et leur identité d'origine.

## 6.7. Storage Service

**Responsabilité :** assurer la persistance des journaux d'audit.

Fonctionnalités :

- Enregistrement des événements.
- Gestion des transactions de stockage.
- Gestion des identifiants uniques.
- Indexation des informations utiles.
- Partitionnement des données.
- Gestion des métadonnées.
- Gestion de la rétention.
- Transmission vers les mécanismes d'archivage.

Les événements conservés ne doivent pas être modifiables directement par les utilisateurs.

Les corrections éventuelles doivent passer par des événements complémentaires traçables, jamais par une réécriture silencieuse de l'historique.

## 6.8. Query Service

**Responsabilité :** fournir les mécanismes de recherche et de consultation.

Fonctionnalités :

- Recherche multicritère.
- Pagination.
- Filtrage temporel.
- Consultation détaillée.
- Historique d'une ressource.
- Historique d'un utilisateur.
- Historique d'une application.
- Recherche par identifiant de corrélation.
- Recherche par type d'événement.
- Recherche par résultat.

Le service doit respecter les permissions et l'isolation organisationnelle.

## 6.9. Integrity Service

**Responsabilité :** garantir les mécanismes de vérification de l'intégrité des journaux.

Fonctionnalités :

- Calcul d'empreintes cryptographiques.
- Construction de chaînes de hachage ou d'arbres de Merkle.
- Signature des preuves ou des lots.
- Gestion des clés de signature.
- Création de points de contrôle.
- Vérification de l'intégrité.
- Production de preuves vérifiables.
- Vérification des exports.

Un simple hash stocké dans la même base de données ne suffit pas à garantir l'intégrité contre un attaquant disposant d'un accès privilégié à cette base.

Les points de contrôle doivent donc être protégés indépendamment, notamment par des signatures et un ancrage externe ou un archivage immuable.

## 6.10. Policy Service

**Responsabilité :** gérer les politiques applicables aux événements d'audit.

Fonctionnalités :

- Définition des règles de collecte.
- Définition des événements à conserver.
- Exclusion des champs sensibles.
- Masquage des informations.
- Gestion des durées de conservation.
- Gestion des politiques par organisation.
- Gestion des politiques par projet.
- Gestion des politiques par environnement.

## 6.11. Reporting Service

**Responsabilité :** générer des rapports à partir des journaux disponibles.

Fonctionnalités :

- Rapports d'activité.
- Rapports par utilisateur.
- Rapports par application.
- Rapports par période.
- Rapports sur les opérations administratives.
- Rapports d'intégrité.
- Export CSV.
- Export JSON.
- Export PDF.
- Génération de rapports signés ou accompagnés de preuves d'intégrité.

---

# 7. GESTION DES ORGANISATIONS ET DES UTILISATEURS

ALP doit prendre en charge plusieurs organisations indépendantes.

Structure logique :

Organisation → Projets → Applications → Environnements → Événements d'audit.

Exemple :

Organisation : Entreprise A

Projet : Système de gestion

Applications :
- Application Web.
- Application Mobile.
- API Backend.
- Application Desktop.

Environnements :
- Development.
- Testing.
- Production.

Chaque utilisateur dispose de permissions adaptées à son rôle.

## 7.1. Rôles proposés

- Platform Super Admin : administration globale de la plateforme.
- Organization Owner : propriétaire d'une organisation.
- Organization Admin : administration de l'organisation.
- Security Auditor : consultation et vérification des journaux.
- Project Admin : administration d'un projet.
- Developer : gestion des intégrations.
- Viewer : consultation limitée.

Les permissions doivent être granulaires et configurables.

## 7.2. Isolation des organisations

Un utilisateur ne doit jamais pouvoir consulter les événements d'une organisation à laquelle il n'a pas accès.

L'isolation doit être appliquée dans les API, les services métier et les requêtes de stockage.

---

# 8. CONTRAT UNIVERSEL DES ÉVÉNEMENTS D'AUDIT

## 8.1. Objectif

Pour garantir l'interopérabilité, ALP doit définir un format commun d'événements.

Les SDK de différents langages doivent produire des événements compatibles avec ce contrat.

Le format pourra s'appuyer sur CloudEvents pour l'enveloppe et utiliser un schéma métier ALP versionné pour les données d'audit.

## 8.2. Structure conceptuelle

Chaque événement doit contenir :

- Identifiant unique.
- Version du schéma.
- Source.
- Organisation.
- Projet.
- Application.
- Environnement.
- Acteur.
- Action.
- Ressource concernée.
- Date de l'opération.
- Date de réception.
- Résultat.
- Modifications éventuelles.
- Informations de contexte.
- Identifiant de corrélation.
- Métadonnées d'intégrité.

## 8.3. Exemple de contrat

```json
{
  "specversion": "1.0",
  "id": "evt_0192a45b",
  "source": "billing-service",
  "type": "alp.audit.entity.updated",
  "subject": "customer/125",
  "time": "2026-12-17T10:35:42Z",
  "datacontenttype": "application/json",
  "data": {
    "schemaVersion": "1.0",
    "tenantId": "tenant_001",
    "projectId": "project_001",
    "applicationId": "billing",
    "environment": "production",
    "actor": {
      "id": "user_45",
      "type": "human"
    },
    "action": {
      "name": "CUSTOMER_UPDATED",
      "category": "DATA_MODIFICATION"
    },
    "resource": {
      "type": "Customer",
      "id": "125"
    },
    "changes": {
      "phone": {
        "old": "90XXXXXX",
        "new": "91XXXXXX"
      }
    },
    "outcome": "SUCCESS",
    "correlationId": "corr_001"
  }
}
```

Cet exemple est une structure de référence à formaliser dans un JSON Schema versionné.

## 8.4. Catégories d'événements

- AUTHENTICATION.
- AUTHORIZATION.
- DATA_ACCESS.
- DATA_CREATION.
- DATA_MODIFICATION.
- DATA_DELETION.
- ADMINISTRATION.
- SECURITY.
- BUSINESS_OPERATION.
- SYSTEM_AUDIT.

Les catégories ne doivent pas remplacer le nom précis de l'action.

## 8.5. Protection des données

Les SDK et les services de traitement doivent empêcher la conservation involontaire de :

- Mots de passe.
- Jetons d'accès.
- Clés privées.
- Secrets applicatifs.
- Informations bancaires sensibles.
- Données personnelles non nécessaires.

Les anciennes et nouvelles valeurs doivent être limitées aux champs autorisés par la politique applicable.

---

# 9. SDK ET MÉCANISMES D'INTÉGRATION

## 9.1. Objectif

Permettre aux développeurs d'intégrer ALP dans leurs applications sans devoir écrire manuellement un système complet de journalisation d'audit.

L'intégration reste programmatique.

## 9.2. Langages prioritaires

1. C# / .NET.
2. JavaScript / TypeScript.
3. Python.
4. PHP.
5. Java.
6. Go.
7. Rust.
8. Flutter / Dart.

Les SDK seront développés progressivement.

## 9.3. Fonctionnalités communes des SDK

Chaque SDK doit proposer :

- Initialisation centralisée.
- Configuration de l'endpoint.
- Authentification auprès d'ALP.
- Enregistrement explicite d'événements.
- Capture automatique des événements compatibles.
- Transmission en lots.
- Mise en file d'attente locale.
- Retry avec backoff.
- Gestion des erreurs de transmission.
- Gestion des identifiants de corrélation.
- Masquage des champs sensibles.
- Arrêt propre et vidage de la file d'attente.
- Configuration par environnement.

## 9.4. Mécanismes d'intégration

### Middleware

Capture des événements compatibles au niveau des requêtes HTTP et de l'authentification.

### ORM Interceptors

Capture des modifications de données au niveau des ORM compatibles.

### API explicite

Permet au développeur d'enregistrer les opérations métier qui ne peuvent pas être déduites automatiquement.

### Connecteurs

Permettent d'intégrer des applications existantes par des mécanismes documentés.

## 9.5. Exemple d'intégration .NET

Installation :

```bash
dotnet add package Alp.AspNetCore
```

Configuration illustrative :

```csharp
builder.Services.AddAlp(options =>
{
    options.Endpoint = "https://alp.example.com";
    options.ApiKey = "...";
    options.CaptureAuthentication = true;
    options.CaptureChanges = true;
});

app.UseAlpAudit();
```

Enregistrement explicite d'une action métier :

```csharp
await audit.LogAsync(
    action: "Invoice.Approved",
    resourceType: "Invoice",
    resourceId: invoice.Id
);
```

Ces exemples représentent le comportement attendu. Les interfaces définitives seront établies lors de la conception du SDK.

## 9.6. Limites de la capture automatique

La capture automatique ne peut pas identifier avec certitude toutes les intentions métier.

Par exemple, une mise à jour SQL ne permet pas nécessairement de savoir si l'utilisateur a approuvé une facture, validé une commande ou modifié un dossier.

Le SDK doit donc distinguer :

- Les événements capturés automatiquement.
- Les événements enregistrés explicitement.
- Les événements non couverts par l'instrumentation.

ALP ne doit jamais prétendre enregistrer toutes les opérations si les sources ne sont pas correctement instrumentées.

---

# 10. API REST

## 10.1. Principes

L'API doit être :

- Versionnée.
- Documentée avec OpenAPI.
- Sécurisée.
- Compatible avec les SDK.
- Stable autant que possible.
- Accompagnée de codes d'erreur cohérents.

Préfixe proposé :

`/api/v1/`

## 10.2. Endpoints principaux

### Authentification

- POST `/api/v1/auth/register`
- POST `/api/v1/auth/login`
- POST `/api/v1/auth/refresh`
- POST `/api/v1/auth/logout`
- POST `/api/v1/auth/password/reset`

### Organisations

- POST `/api/v1/tenants`
- GET `/api/v1/tenants`
- GET `/api/v1/tenants/{tenantId}`
- PUT `/api/v1/tenants/{tenantId}`

### Projets

- POST `/api/v1/projects`
- GET `/api/v1/projects`
- GET `/api/v1/projects/{projectId}`
- PUT `/api/v1/projects/{projectId}`
- DELETE `/api/v1/projects/{projectId}`

### Applications

- POST `/api/v1/applications`
- GET `/api/v1/applications`
- GET `/api/v1/applications/{applicationId}`
- PUT `/api/v1/applications/{applicationId}`

### Ingestion

- POST `/api/v1/audit/events`
- POST `/api/v1/audit/events/batch`

### Consultation

- GET `/api/v1/audit/events`
- GET `/api/v1/audit/events/{eventId}`
- GET `/api/v1/audit/resources/{resourceType}/{resourceId}/history`
- GET `/api/v1/audit/actors/{actorId}/history`

### Intégrité

- POST `/api/v1/integrity/verify`
- GET `/api/v1/integrity/checkpoints`
- GET `/api/v1/integrity/checkpoints/{checkpointId}`

### Rapports

- POST `/api/v1/reports`
- GET `/api/v1/reports`
- GET `/api/v1/reports/{reportId}`
- GET `/api/v1/reports/{reportId}/download`

Ces routes constituent une proposition initiale. Les contrats définitifs devront préciser les permissions, paramètres, réponses et erreurs de chaque endpoint.

---

# 11. COMMUNICATION INTER-SERVICES

## 11.1. Communication REST

Utilisée pour :

- Les opérations administratives.
- Les consultations.
- Les vérifications nécessitant une réponse immédiate.
- Les échanges de données de référence.

## 11.2. RabbitMQ

Utilisé pour :

- La transmission des événements d'audit.
- Le traitement asynchrone.
- Les notifications internes entre services.
- Les traitements d'archivage.
- Les demandes de génération de rapports.

## 11.3. Événements internes proposés

- `audit.event.received`
- `audit.event.accepted`
- `audit.event.processed`
- `audit.event.persisted`
- `audit.integrity.verified`
- `audit.integrity.failed`
- `audit.report.requested`
- `audit.report.generated`
- `tenant.created`
- `project.created`

Les événements internes doivent être versionnés et documentés.

## 11.4. Fiabilité

Le système doit prévoir :

- Identifiants uniques.
- Idempotence.
- Retry.
- Dead Letter Queue.
- Gestion des messages invalides.
- Gestion des indisponibilités.
- Traçabilité des traitements.

Le système doit viser une livraison au moins une fois avec traitement idempotent, plutôt que de promettre une livraison exactement une fois de bout en bout.

---

# 12. MODÈLE DE DONNÉES

## 12.1. Entités principales

### Tenant
- Id
- Name
- Status
- CreatedAt
- UpdatedAt

### User
- Id
- Email
- PasswordHash ou référence au fournisseur d'identité
- Status
- CreatedAt

### Membership
- Id
- TenantId
- UserId
- RoleId

### Project
- Id
- TenantId
- Name
- Description
- Status

### Application
- Id
- ProjectId
- Name
- Technology
- Status

### Environment
- Id
- ApplicationId
- Name

### AuditEvent
- Id
- TenantId
- ProjectId
- ApplicationId
- EnvironmentId
- ActorId
- Action
- ResourceType
- ResourceId
- Outcome
- OccurredAt
- ReceivedAt
- CorrelationId
- SchemaVersion
- Payload

### AuditChange
- Id
- AuditEventId
- FieldName
- OldValue
- NewValue

### AuditPolicy
- Id
- TenantId
- ProjectId
- PolicyType
- Configuration
- Status

### IntegrityCheckpoint
- Id
- Period
- Hash
- Signature
- Algorithm
- CreatedAt
- VerificationStatus

### ApiCredential
- Id
- ApplicationId
- CredentialHash
- CreatedAt
- ExpiresAt
- RevokedAt

### AuditExport
- Id
- TenantId
- RequestedBy
- Format
- Status
- CreatedAt
- CompletedAt

## 12.2. Règle de propriété des données

Chaque service est propriétaire de ses entités.

Exemple :

- Identity Service : utilisateurs, identifiants et rôles.
- Tenant Service : organisations et adhésions.
- Project Service : projets, applications et environnements.
- Storage Service : événements d'audit.
- Policy Service : politiques.
- Integrity Service : preuves et checkpoints.
- Reporting Service : demandes et résultats de rapports.

Les données partagées sont communiquées par API ou événements, et non par accès direct aux bases d'autres services.

---

# 13. STOCKAGE ET CONSERVATION

## 13.1. Base principale

PostgreSQL sera utilisé pour le MVP.

Il servira à conserver les données organisationnelles, les métadonnées et les événements d'audit.

## 13.2. Organisation du stockage

Le système devra prévoir :

- Indexation des champs fréquemment recherchés.
- Partitionnement temporel des événements.
- Isolation logique des organisations.
- Pagination efficace.
- Gestion des volumes importants.
- Sauvegardes régulières.
- Stratégies de rétention.

## 13.3. Évolution du stockage

L'architecture doit permettre l'ajout ultérieur de :

- Stockage objet.
- Archivage immuable avec Object Lock/WORM.
- ClickHouse pour des besoins de recherche analytique à grande échelle, si justifié.

Ces technologies ne sont pas des dépendances obligatoires du MVP.

## 13.4. Conservation

Chaque organisation doit pouvoir définir des durées de conservation adaptées à ses besoins et obligations.

Les politiques de suppression doivent être documentées et tenir compte des obligations légales, des besoins de preuve et des éventuelles obligations de conservation.

---

# 14. SÉCURITÉ ET INTÉGRITÉ

La sécurité constitue une exigence fondamentale du produit.

## 14.1. Authentification

- Authentification des utilisateurs.
- Authentification des applications.
- Gestion des sessions.
- Révocation des accès.
- Protection des clés API.
- Gestion des secrets.

Les clés API ne doivent jamais être conservées en clair.

## 14.2. Autorisation

- RBAC.
- Permissions granulaires.
- Contrôle d'accès par organisation.
- Contrôle d'accès par projet.
- Contrôle d'accès aux exports.
- Contrôle des opérations administratives.

## 14.3. Chiffrement

- TLS pour les communications.
- Chiffrement des données au repos.
- Protection des secrets.
- Gestion des clés cryptographiques.
- Rotation des clés.

## 14.4. Intégrité cryptographique

Le système doit mettre en œuvre :

1. Le calcul d'empreintes SHA-256 ou d'un algorithme adapté.
2. La construction de chaînes de hachage ou de Merkle trees.
3. La signature des checkpoints.
4. La protection des clés de signature.
5. La conservation indépendante des checkpoints.
6. La vérification périodique ou à la demande.
7. La génération de preuves vérifiables.

Une modification d'un événement doit pouvoir être détectée.

## 14.5. Protection contre les abus

- Rate limiting.
- Validation stricte des entrées.
- Protection contre les injections.
- Limitation des tailles de lots.
- Détection des identifiants dupliqués.
- Isolation des tenants.
- Contrôle des permissions.
- Journalisation des accès à ALP lui-même.

## 14.6. Méta-audit

ALP doit également auditer ses propres opérations sensibles :

- Connexion à la plateforme.
- Consultation des journaux sensibles.
- Exportation.
- Modification des politiques.
- Modification des permissions.
- Révocation des clés API.
- Administration des organisations.
- Vérification d'intégrité.

Les événements de méta-audit doivent bénéficier des mêmes garanties de protection.

---

# 15. INTERFACE WEB

## 15.1. Objectif

Développer une interface centralisée permettant aux utilisateurs autorisés de gérer leurs organisations, leurs applications et leurs journaux d'audit.

Technologie proposée : Next.js et TypeScript.

## 15.2. Modules de l'interface

### A. Authentification
- Connexion.
- Inscription si autorisée.
- Récupération du compte.
- Gestion du profil.

### B. Tableau de bord
- Activité d'audit récente.
- Nombre d'événements reçus et persistés.
- Répartition par application.
- Répartition par environnement.
- Dernières activités importantes.
- État des checkpoints d'intégrité.

Ces indicateurs concernent exclusivement la collecte et la gestion des audit logs, pas le monitoring général des infrastructures.

### C. Organisations
- Liste des organisations.
- Détails.
- Membres.
- Rôles.
- Paramètres.

### D. Projets et applications
- Création.
- Configuration.
- Gestion des environnements.
- Gestion des clés d'intégration.
- Documentation SDK.

### E. Audit Explorer
- Liste des événements.
- Filtres.
- Recherche.
- Pagination.
- Consultation détaillée.
- Historique des ressources.
- Historique des acteurs.
- Corrélation entre événements.

### F. Intégrité
- Liste des checkpoints.
- État de vérification.
- Vérification à la demande.
- Consultation des preuves.

### G. Politiques
- Règles de collecte.
- Masquage des données.
- Conservation.
- Paramètres par projet.

### H. Rapports
- Création de rapports.
- Consultation.
- Export.
- Vérification des preuves.

### I. Administration
- Gestion des utilisateurs.
- Gestion des rôles.
- Historique des actions administratives.
- Paramètres de la plateforme.

---

# 16. MODES DE DÉPLOIEMENT

ALP doit proposer trois modes de déploiement.

## 16.1. Local

Permet de déployer ALP dans un environnement local ou isolé.

Cas d'utilisation :
- Développement.
- Tests.
- Démonstration.
- Environnements sans accès Internet.

## 16.2. Self-hosted

Permet aux organisations d'héberger ALP sur leur propre infrastructure.

L'organisation conserve le contrôle de ses données et de son infrastructure.

## 16.3. Cloud SaaS

ALP est hébergé sur une infrastructure administrée par l'éditeur.

Les organisations disposent d'espaces isolés et de projets indépendants.

## 16.4. Infrastructure commune

Les trois modes doivent utiliser les mêmes contrats d'événements et la même logique métier.

Les différences concernent essentiellement la configuration, les ressources, le stockage et l'exploitation.

---

# 17. TECHNOLOGIES RETENUES

| Domaine | Technologie |
|---|---|
| Backend | C# / ASP.NET Core |
| Architecture | Microservices |
| Architecture interne | Clean Architecture + DDD |
| Communication synchrone | REST |
| Communication asynchrone | RabbitMQ |
| Base de données initiale | PostgreSQL |
| Cache éventuel | Redis |
| Frontend | Next.js / TypeScript |
| Contrats API | OpenAPI |
| Contrats d'événements | CloudEvents + JSON Schema ALP |
| Conteneurisation | Docker |
| Orchestration initiale | Docker Compose |
| Orchestration future | Kubernetes |
| SDK initial | .NET |
| Contrôle de version | Git / GitHub |
| Tests | xUnit et outils adaptés à chaque SDK |
| CI/CD | GitHub Actions ou solution équivalente |

Les versions exactes des dépendances devront être fixées au démarrage du développement.

---

# 18. QUALITÉ DE SERVICE ET EXIGENCES NON FONCTIONNELLES

## 18.1. Performance

La plateforme devra être conçue pour :

- Accepter des événements individuels et des lots.
- Traiter des volumes importants de journaux.
- Effectuer des recherches avec pagination.
- Limiter les opérations coûteuses.
- Utiliser des index adaptés.
- Évoluer horizontalement pour les services sollicités.

Les objectifs chiffrés de latence et de débit seront définis après des tests de charge et selon l'infrastructure cible.

## 18.2. Disponibilité

- Redémarrage des services après incident.
- Gestion des interruptions du broker.
- Conservation des événements en attente.
- Reprise des traitements.
- Sauvegardes.
- Procédures de restauration.

## 18.3. Fiabilité de collecte

Le système doit documenter les états suivants :

- Détecté par le SDK.
- Mis en file d'attente.
- Transmis.
- Reçu par ALP.
- Accepté.
- Persisté.
- Archivé, si applicable.
- Vérifié cryptographiquement.

Les SDK doivent prévoir une file locale et une politique de retry. Ils doivent également exposer les limites de cette protection, notamment en cas de perte de l'appareil ou de suppression de la file locale.

## 18.4. Évolutivité

- Ajout de nouveaux SDK.
- Ajout de nouveaux services.
- Versionnement des API.
- Versionnement des contrats.
- Extension du stockage.
- Déploiement indépendant.

## 18.5. Maintenabilité

- Code documenté.
- Tests automatisés.
- Conventions communes.
- Gestion des dépendances.
- Architecture interne cohérente.
- Documentation technique.

---

# 19. TESTS ET VALIDATION

## 19.1. Tests unitaires

Vérifier les règles métier de chaque microservice.

## 19.2. Tests d'intégration

Vérifier les communications entre services, RabbitMQ et PostgreSQL.

## 19.3. Tests de contrats

Vérifier la compatibilité des API et des événements entre producteurs et consommateurs.

## 19.4. Tests de sécurité

Vérifier :

- L'isolation des organisations.
- Les autorisations.
- La protection des clés.
- Les accès non autorisés.
- Les injections.
- La protection des données sensibles.
- Les mécanismes d'intégrité.

## 19.5. Tests de charge

Mesurer :

- Le débit d'ingestion.
- La latence de réception.
- La capacité de traitement.
- Les performances de recherche.
- Le comportement sous forte charge.
- La capacité de reprise après incident.

## 19.6. Tests de bout en bout

Scénario de référence :

1. Création d'une organisation.
2. Création d'un projet.
3. Enregistrement d'une application.
4. Génération d'une clé d'intégration.
5. Installation du SDK.
6. Envoi d'un événement.
7. Réception par ALP.
8. Traitement.
9. Persistance.
10. Consultation dans le dashboard.
11. Vérification de l'intégrité.
12. Exportation du journal.

---

# 20. ORGANISATION DU PROJET

## 20.1. Structure du dépôt

```text
ALP/
│
├── docs/
│   ├── architecture/
│   ├── specifications/
│   ├── security/
│   ├── api/
│   └── decisions/
│
├── contracts/
│   ├── events/
│   ├── schemas/
│   ├── openapi/
│   └── protobuf/
│
├── services/
│   ├── api-gateway/
│   ├── identity-service/
│   ├── tenant-service/
│   ├── project-service/
│   ├── ingestion-service/
│   ├── processing-service/
│   ├── storage-service/
│   ├── query-service/
│   ├── integrity-service/
│   ├── policy-service/
│   └── reporting-service/
│
├── sdks/
│   ├── dotnet/
│   ├── javascript/
│   ├── python/
│   ├── php/
│   ├── java/
│   ├── go/
│   ├── rust/
│   └── flutter/
│
├── dashboard/
│   └── web/
│
├── infrastructure/
│   ├── docker/
│   ├── rabbitmq/
│   ├── postgres/
│   └── kubernetes/
│
├── tests/
│   ├── unit/
│   ├── integration/
│   ├── contract/
│   ├── security/
│   └── e2e/
│
├── examples/
├── scripts/
├── .github/
├── docker-compose.yml
└── README.md
```

## 20.2. Organisation du développement

Chaque microservice doit disposer de son propre projet, de ses tests, de sa configuration et de ses mécanismes de déploiement.

Les contrats communs seront centralisés dans le répertoire `contracts`.

Le monorepo permettra de conserver une vue globale du produit tout en maintenant l'autonomie des services.

---

# 21. PLAN DE DÉVELOPPEMENT

## Phase 1 — Fondations architecturales

- Définition des contrats.
- Définition du modèle d'événements.
- Définition des frontières des services.
- Mise en place du dépôt.
- Configuration Docker.
- Configuration PostgreSQL.
- Configuration RabbitMQ.
- Mise en place de l'API Gateway.
- Définition des mécanismes d'authentification interservices.

**Livrable :** infrastructure technique initiale et documentation d'architecture.

## Phase 2 — Gestion des identités et des projets

- Identity Service.
- Tenant Service.
- Project Service.
- Gestion des applications.
- Gestion des environnements.
- Gestion des rôles et permissions.
- Gestion des clés API.

**Livrable :** système fonctionnel de gestion des organisations et applications.

## Phase 3 — Ingestion et SDK .NET

- Ingestion Service.
- Validation des événements.
- Gestion des lots.
- RabbitMQ.
- Idempotence.
- SDK .NET.
- Middleware ASP.NET Core.
- Intercepteur EF Core.
- Enregistrement explicite des événements métier.

**Livrable :** première application externe capable d'envoyer des audit logs à ALP.

## Phase 4 — Traitement et stockage

- Processing Service.
- Normalisation.
- Masquage des données.
- Storage Service.
- Persistance PostgreSQL.
- Gestion des doublons.
- Gestion des erreurs.
- Reprise des traitements.

**Livrable :** pipeline de collecte et de stockage fonctionnel.

## Phase 5 — Consultation et interface web

- Query Service.
- Audit Explorer.
- Historique des ressources.
- Historique des utilisateurs.
- Recherche multicritère.
- Dashboard.
- Gestion des applications.

**Livrable :** interface fonctionnelle de consultation des audit logs.

## Phase 6 — Intégrité et sécurité

- Integrity Service.
- Chaînes de hachage ou Merkle trees.
- Signatures.
- Checkpoints indépendants.
- Vérification.
- Méta-audit.
- Exports vérifiables.

**Livrable :** mécanismes de protection et de vérification des journaux.

## Phase 7 — Politiques et rapports

- Policy Service.
- Règles de masquage.
- Règles de conservation.
- Reporting Service.
- Export CSV, JSON et PDF.

**Livrable :** gestion avancée des politiques et des rapports.

## Phase 8 — Extension de l'écosystème

- SDK JavaScript/TypeScript.
- SDK Python.
- SDK PHP.
- SDK Java.
- SDK Go.
- SDK Rust.
- SDK Flutter.
- Connecteurs supplémentaires.

**Livrable :** écosystème d'intégration multi-langage.

## Phase 9 — Industrialisation

- Tests de charge.
- Tests de sécurité.
- Durcissement des services.
- Documentation utilisateur.
- Documentation développeur.
- Déploiement self-hosted.
- Déploiement cloud.
- Procédures de sauvegarde et de restauration.

**Livrable :** ALP version 1.0.

---

# 22. CRITÈRES D'ACCEPTATION DU PRODUIT

La version 1.0 sera considérée comme fonctionnellement acceptable lorsque les conditions suivantes seront réunies :

1. Une organisation peut être créée et administrée.
2. Plusieurs projets peuvent être créés.
3. Plusieurs applications peuvent être enregistrées.
4. Les accès sont isolés entre organisations.
5. Une application externe peut être intégrée avec un SDK.
6. Un événement d'audit peut être envoyé à ALP.
7. Les événements sont validés avant traitement.
8. Les événements acceptés peuvent être persistés.
9. Les doublons sont gérés de manière idempotente.
10. Les événements peuvent être consultés.
11. Les recherches multicritères fonctionnent.
12. Les anciennes et nouvelles valeurs sont consultables lorsque leur collecte est autorisée.
13. Les permissions sont respectées.
14. Les données sensibles sont masquées selon les politiques.
15. Les événements disposent de mécanismes de vérification d'intégrité.
16. Les exports peuvent être générés et vérifiés.
17. Les accès sensibles à ALP sont eux-mêmes audités.
18. Les services peuvent être déployés indépendamment.
19. Une procédure de sauvegarde et de restauration est disponible.
20. La documentation d'intégration est utilisable par un développeur externe.

---

# 23. RISQUES ET MESURES DE PRÉVENTION

| Risque | Mesure de prévention |
|---|---|
| Perte d'événements | Files durables, retry, accusés de réception précis |
| Doublons | Idempotence et identifiants uniques |
| Accès non autorisé | RBAC, isolation des tenants, authentification |
| Altération des journaux | Signatures, checkpoints et archivage indépendant |
| Collecte de données sensibles | Masquage et minimisation |
| Incompatibilité des SDK | Contrats versionnés et tests de compatibilité |
| Complexité des microservices | Responsabilités strictes et documentation |
| Défaillance du broker | Files durables et mécanismes de reprise |
| Recherche lente | Indexation et partitionnement |
| Perte des clés cryptographiques | Sauvegarde sécurisée et rotation des clés |

---

# 24. ÉVOLUTIONS FUTURES

Les évolutions envisagées, sans être obligatoires pour la première version, comprennent :

- SDK supplémentaires.
- Agents de collecte spécialisés.
- Connecteurs pour bases de données et systèmes existants.
- Archivage immuable.
- Gestion avancée des preuves cryptographiques.
- Fédération de plusieurs installations ALP.
- Recherche à grande échelle.
- Stockage analytique spécialisé.
- Politiques de conformité personnalisables.
- Intégrations avec des systèmes externes de gestion des identités.

Chaque évolution devra rester dans le périmètre des journaux d'audit.

---

# 25. CONCLUSION

ALP a pour ambition de devenir une plateforme spécialisée et universelle de gestion des journaux d'audit.

Son architecture microservices doit permettre de faire évoluer indépendamment les fonctions de collecte, de traitement, de stockage, de consultation, de sécurité et d'intégrité.

Son système de SDK doit simplifier l'intégration dans les applications développées avec différents langages, sans imposer une technologie particulière aux développeurs.

La priorité du projet est de garantir quatre capacités fondamentales :

1. **Collecter :** recevoir des événements d'audit provenant de différentes applications.
2. **Centraliser :** regrouper les journaux dans une plateforme commune.
3. **Tracer :** reconstruire les actions et les modifications de manière chronologique.
4. **Vérifier :** protéger l'intégrité et la provenance des événements conservés.

ALP doit rester fidèle à son domaine : l'audit logging, la traçabilité des opérations et la conservation de preuves fiables.

**Fin du cahier des charges — Version 1.0**


---

# ARCHITECTURE DESIGN DOCUMENT (ADD) — INTÉGRÉ AU CAHIER DES CHARGES

# ALP — ARCHITECTURE DESIGN DOCUMENT (ADD)

**Nom du produit :** ALP — Audit Logs Platform  
**Version du document :** 1.0  
**Date :** Décembre 2026  
**Statut :** Architecture de référence proposée  
**Architecture :** Microservices distribués  
**Backend :** C# / ASP.NET Core  
**Frontend :** Next.js / TypeScript  
**Communication :** REST API + RabbitMQ  
**Base de données principale :** PostgreSQL  
**Conteneurisation :** Docker  
**Orchestration initiale :** Docker Compose  
**Déploiement cible :** Local, Self-hosted et Cloud SaaS.

---

# PARTIE I — FONDEMENTS ARCHITECTURAUX

# 1. OBJECTIF DU DOCUMENT

Ce document définit l'architecture technique détaillée d'ALP.

Il sert de référence pour :

- La création des microservices.
- La définition des responsabilités métier.
- La conception des bases de données.
- La communication interservices.
- La définition des API REST.
- La définition des messages RabbitMQ.
- Le développement des SDK.
- La sécurisation des communications.
- Le déploiement de l'infrastructure.
- Les tests et la validation technique.

Toute implémentation doit respecter les responsabilités et les contrats définis dans ce document.

Les modifications architecturales importantes doivent être documentées sous forme d'ADR (Architecture Decision Records).

# 2. PRINCIPES ARCHITECTURAUX

## 2.1. Architecture microservices

Chaque microservice représente une capacité métier indépendante.

Un service doit :

1. Posséder sa logique métier.
2. Posséder ses propres données.
3. Exposer des interfaces documentées.
4. Communiquer avec les autres services par API ou événements.
5. Être déployable indépendamment.
6. Posséder ses propres tests.
7. Gérer ses erreurs et ses dépendances.
8. Respecter les règles de sécurité communes.

## 2.2. Architecture interne des services

Chaque microservice backend adoptera une organisation inspirée de Clean Architecture et DDD.

```
Service/
│
├── Domain/
│   ├── Entities/
│   ├── ValueObjects/
│   ├── Enums/
│   ├── Events/
│   ├── Exceptions/
│   └── Interfaces/
│
├── Application/
│   ├── UseCases/
│   ├── Commands/
│   ├── Queries/
│   ├── DTOs/
│   ├── Validators/
│   └── Interfaces/
│
├── Infrastructure/
│   ├── Persistence/
│   ├── Messaging/
│   ├── Security/
│   ├── ExternalServices/
│   └── Configurations/
│
├── Presentation/
│   ├── Controllers/
│   ├── Middleware/
│   ├── Filters/
│   └── Extensions/
│
└── Tests/
```

Règle de dépendance :

- Domain ne dépend d'aucune couche externe.
- Application dépend de Domain.
- Infrastructure implémente les interfaces définies par les couches internes.
- Presentation expose les fonctionnalités et appelle Application.

Les détails d'infrastructure ne doivent pas contaminer les règles métier.

## 2.3. Communication

Deux mécanismes sont retenus.

**REST API :**
- Requêtes nécessitant une réponse immédiate.
- Gestion des organisations.
- Gestion des projets.
- Authentification.
- Consultation des événements.
- Administration.

**RabbitMQ :**
- Transmission des événements d'audit.
- Traitement asynchrone.
- Publication des changements métier.
- Synchronisation des projections de consultation.
- Traitement des preuves d'intégrité.
- Génération des rapports.

gRPC n'est pas obligatoire pour la première version. Il pourra être ajouté si les besoins de communication interne le justifient.

## 2.4. Principe Database per Service

Chaque service possède sa base de données.

Aucun service ne doit lire ou modifier directement la base de données d'un autre service.

Les échanges de données passent par :

- Des API internes.
- Des événements RabbitMQ.
- Des contrats partagés.

Les schémas de bases de données sont privés à leurs services propriétaires.

---

# PARTIE II — VUE D'ENSEMBLE DU SYSTÈME

# 3. DÉCOMPOSITION DES COMPOSANTS

ALP comprend les composants suivants :

| Composant | Responsabilité principale |
|---|---|
| API Gateway | Routage et sécurité des requêtes |
| Identity Service | Identités, authentification et autorisations |
| Tenant Service | Organisations et adhésions |
| Project Service | Projets, applications et environnements |
| Ingestion Service | Réception des événements d'audit |
| Processing Service | Normalisation et préparation des événements |
| Storage Service | Persistance des événements |
| Query Service | Recherche et consultation |
| Integrity Service | Preuves et vérification cryptographique |
| Policy Service | Politiques de collecte et conservation |
| Reporting Service | Rapports et exports |

Le Dashboard est une application frontend qui consomme les API ALP. Ce n'est pas un microservice métier supplémentaire.

Les SDK sont des bibliothèques clientes distribuées indépendamment.

# 4. DIAGRAMME GLOBAL DES COMPOSANTS

Les applications clientes utilisent les SDK pour envoyer leurs événements. Les requêtes traversent l'API Gateway. Le traitement des événements est asynchrone. Les services de consultation, d'intégrité et de reporting exploitent les événements persistés par le service de stockage.

Le diagramme représente les principales responsabilités logiques. Les communications exactes sont définies dans les sections suivantes.

# 5. FLUX GLOBAL D'UN ÉVÉNEMENT D'AUDIT

Les états d'un événement ALP sont :

| État | Signification |
|---|---|
| DETECTED | Événement détecté par le SDK |
| QUEUED | Événement placé dans la file locale du SDK |
| TRANSMITTED | Événement transmis à ALP |
| RECEIVED | Requête reçue par Ingestion |
| ACCEPTED | Événement accepté et placé dans le broker durable |
| PROCESSED | Événement traité |
| PERSISTED | Événement enregistré durablement |
| VERIFIED | Intégrité vérifiée |
| ARCHIVED | Événement archivé selon la politique |

Un événement peut être accepté sans être encore persisté.

L'interface doit présenter cette distinction.

---

# PARTIE III — SPÉCIFICATIONS DES MICROSERVICES

# 6. API GATEWAY

## 6.1. Responsabilité

L'API Gateway constitue le point d'entrée des requêtes externes.

Elle ne doit pas contenir de règles métier propres aux services.

## 6.2. Fonctions

- Routage HTTP.
- Validation des requêtes communes.
- Vérification des jetons d'accès.
- Gestion des clés API.
- Rate limiting.
- Gestion CORS.
- Propagation des identifiants de corrélation.
- Gestion des versions d'API.
- Centralisation des erreurs HTTP.
- Protection contre les requêtes trop volumineuses.

## 6.3. Technologie

ASP.NET Core avec un reverse proxy adapté, par exemple YARP.

## 6.4. Routage

| Route publique | Service cible |
|---|---|
| `/api/v1/auth/*` | Identity |
| `/api/v1/tenants/*` | Tenant |
| `/api/v1/projects/*` | Project |
| `/api/v1/applications/*` | Project |
| `/api/v1/audit/events*` | Ingestion |
| `/api/v1/audit/resources/*` | Query |
| `/api/v1/audit/actors/*` | Query |
| `/api/v1/integrity/*` | Integrity |
| `/api/v1/policies/*` | Policy |
| `/api/v1/reports/*` | Reporting |

## 6.5. Sécurité

Le Gateway doit transmettre au service cible un contexte d'identité vérifiable.

Les services doivent néanmoins appliquer eux-mêmes les contrôles d'autorisation métier. Il ne faut pas considérer le réseau interne comme une frontière de confiance.

# 7. IDENTITY SERVICE

## 7.1. Responsabilité

Gérer les identités, les sessions, les rôles et les autorisations.

## 7.2. Entités

**User**
- Id
- Email
- PasswordHash
- DisplayName
- Status
- CreatedAt
- UpdatedAt

**Role**
- Id
- Name
- Description

**Permission**
- Id
- Code
- Description

**RolePermission**
- RoleId
- PermissionId

**Session**
- Id
- UserId
- CreatedAt
- ExpiresAt
- RevokedAt

**RefreshToken**
- Id
- UserId
- TokenHash
- ExpiresAt
- RevokedAt

**ServiceCredential**
- Id
- ClientId
- SecretHash
- Status
- ExpiresAt
- CreatedAt

Les adhésions à une organisation sont gérées par Tenant Service. Identity conserve l'identité globale et les mécanismes d'authentification.

## 7.3. Base de données

Nom : `alp_identity_db`

Tables :

```
users
roles
permissions
role_permissions
sessions
refresh_tokens
service_credentials
identity_audit_events
```

## 7.4. API

| Méthode | Endpoint | Description |
|---|---|---|
| POST | `/auth/register` | Créer un compte |
| POST | `/auth/login` | Authentifier |
| POST | `/auth/refresh` | Renouveler un accès |
| POST | `/auth/logout` | Déconnecter |
| GET | `/users/me` | Consulter son profil |
| PUT | `/users/me` | Modifier son profil |
| GET | `/users/{id}` | Consulter un utilisateur |
| POST | `/service-credentials` | Créer un identifiant de service |
| DELETE | `/service-credentials/{id}` | Révoquer un identifiant |

## 7.5. Événements publiés

- `identity.user.created`
- `identity.user.updated`
- `identity.user.disabled`
- `identity.credentials.revoked`

Les événements de sécurité sensibles doivent être audités.

# 8. TENANT SERVICE

## 8.1. Responsabilité

Gérer les organisations et leurs membres.

## 8.2. Entités

**Tenant**
- Id
- Name
- Slug
- Status
- CreatedAt
- UpdatedAt

**Membership**
- Id
- TenantId
- UserId
- Role
- Status
- JoinedAt

**TenantSettings**
- Id
- TenantId
- Timezone
- DefaultRetention
- Configuration

## 8.3. Base de données

Nom : `alp_tenant_db`

Tables :

```
tenants
memberships
tenant_settings
tenant_audit_events
```

## 8.4. API

| Méthode | Endpoint | Description |
|---|---|---|
| POST | `/tenants` | Créer une organisation |
| GET | `/tenants` | Lister les organisations accessibles |
| GET | `/tenants/{id}` | Consulter une organisation |
| PUT | `/tenants/{id}` | Modifier une organisation |
| POST | `/tenants/{id}/members` | Ajouter un membre |
| GET | `/tenants/{id}/members` | Lister les membres |
| DELETE | `/tenants/{id}/members/{userId}` | Retirer un membre |

## 8.5. Événements publiés

- `tenant.created`
- `tenant.updated`
- `tenant.member.added`
- `tenant.member.removed`

# 9. PROJECT SERVICE

## 9.1. Responsabilité

Gérer les projets, les applications clientes et leurs environnements.

## 9.2. Entités

**Project**
- Id
- TenantId
- Name
- Description
- Status
- CreatedAt

**Application**
- Id
- ProjectId
- Name
- Technology
- Status
- CreatedAt

**Environment**
- Id
- ApplicationId
- Name
- Status

**ApplicationCredential**
- Id
- ApplicationId
- KeyIdentifier
- SecretHash
- CreatedAt
- ExpiresAt
- RevokedAt

La valeur secrète d'une clé ne doit être présentée qu'au moment de sa création.

## 9.3. Base de données

Nom : `alp_project_db`

Tables :

```
projects
applications
environments
application_credentials
project_audit_events
```

## 9.4. API

| Méthode | Endpoint | Description |
|---|---|---|
| POST | `/projects` | Créer un projet |
| GET | `/projects` | Lister les projets |
| GET | `/projects/{id}` | Consulter un projet |
| PUT | `/projects/{id}` | Modifier un projet |
| POST | `/projects/{id}/applications` | Créer une application |
| GET | `/projects/{id}/applications` | Lister les applications |
| POST | `/applications/{id}/environments` | Ajouter un environnement |
| POST | `/applications/{id}/credentials` | Créer une clé |
| DELETE | `/applications/{id}/credentials/{keyId}` | Révoquer une clé |

## 9.5. Événements publiés

- `project.created`
- `project.updated`
- `application.created`
- `application.disabled`
- `application.credential.created`
- `application.credential.revoked`

# 10. INGESTION SERVICE

## 10.1. Responsabilité

Recevoir les événements d'audit et assurer leur entrée fiable dans ALP.

C'est l'un des services les plus critiques du système.

## 10.2. Fonctionnalités

- Réception individuelle.
- Réception en lot.
- Authentification de l'application source.
- Vérification du projet et de l'environnement.
- Validation du contrat.
- Contrôle de taille.
- Contrôle de volume.
- Détection des identifiants invalides.
- Détection des doublons.
- Publication durable dans RabbitMQ.
- Enregistrement du statut d'acceptation.

## 10.3. Base de données

Nom : `alp_ingestion_db`

Tables :

**ingestion_batches**
- Id
- TenantId
- ApplicationId
- ReceivedAt
- EventCount
- AcceptedCount
- RejectedCount
- Status

**ingestion_receipts**
- Id
- EventId
- TenantId
- ApplicationId
- ReceivedAt
- Status
- ErrorCode

**ingestion_idempotency**
- Id
- ApplicationId
- EventId
- FirstSeenAt
- Status

La base d'ingestion conserve des reçus et métadonnées de traitement, pas une deuxième copie complète des journaux.

## 10.4. API

| Méthode | Endpoint | Description |
|---|---|---|
| POST | `/audit/events` | Envoyer un événement |
| POST | `/audit/events/batch` | Envoyer un lot |
| GET | `/audit/receipts/{id}` | Consulter un reçu |

## 10.5. Réponse d'acceptation

Code HTTP : `202 Accepted`.

```json
{
  "receiptId": "rcpt_001",
  "eventId": "evt_001",
  "status": "ACCEPTED",
  "receivedAt": "2026-12-17T10:35:42Z"
}
```

Cette réponse signifie que l'événement a été accepté par le pipeline d'ingestion et que la publication durable dans le broker a été confirmée.

Elle ne signifie pas que l'événement est déjà stocké dans PostgreSQL.

## 10.6. Gestion des erreurs

| Code | Signification |
|---|---|
| 400 | Contrat invalide |
| 401 | Authentification invalide |
| 403 | Application non autorisée |
| 409 | Conflit d'identifiant ou idempotence |
| 413 | Lot trop volumineux |
| 422 | Données non conformes |
| 429 | Limite de requêtes dépassée |
| 503 | Service ou broker indisponible |

Les événements invalides doivent être rejetés explicitement.

## 10.7. Fiabilité

Le service doit utiliser :

- Publisher confirms RabbitMQ.
- Persistance des messages.
- Identifiants uniques.
- Déduplication.
- Retry.
- Dead Letter Exchange.
- Protection contre les doubles publications.

Si une publication échoue, le service ne doit pas retourner un accusé d'acceptation.

# 11. PROCESSING SERVICE

## 11.1. Responsabilité

Préparer les événements avant leur persistance.

## 11.2. Fonctionnalités

- Lecture des messages RabbitMQ.
- Validation du schéma.
- Normalisation.
- Application des règles de masquage.
- Enrichissement autorisé.
- Vérification des métadonnées.
- Gestion des doublons.
- Préparation des données de stockage.
- Transmission au Storage Service.

## 11.3. Base de données

Nom : `alp_processing_db`

Tables :

```
processing_jobs
processing_failures
processing_idempotency
schema_versions
```

Les données complètes des événements ne sont pas dupliquées dans cette base.

## 11.4. Comportement

Le traitement doit être déterministe autant que possible.

Une même entrée et une même version de politique doivent produire un résultat cohérent.

Les transformations appliquées doivent être identifiables et traçables.

# 12. STORAGE SERVICE

## 12.1. Responsabilité

Stocker les événements d'audit de manière durable.

## 12.2. Entités

**AuditEvent**
- Id
- TenantId
- ProjectId
- ApplicationId
- Environment
- ActorId
- ActorType
- Action
- Category
- ResourceType
- ResourceId
- Outcome
- OccurredAt
- ReceivedAt
- CorrelationId
- SchemaVersion
- Payload
- IntegrityReference

**AuditChange**
- Id
- EventId
- FieldName
- OldValue
- NewValue

**StorageOutbox**
- Id
- EventId
- EventType
- Payload
- CreatedAt
- PublishedAt
- Status

## 12.3. Base de données

Nom : `alp_audit_db`

Tables :

```
audit_events
audit_changes
storage_outbox
storage_metadata
```

Les événements sont append-only du point de vue fonctionnel.

Les modifications et suppressions silencieuses sont interdites.

## 12.4. Règles de stockage

- Identifiant événement unique.
- Horodatages normalisés en UTC.
- Isolation par tenant.
- Indexation des champs de recherche.
- Partitionnement temporel.
- Persistance transactionnelle.
- Publication des événements après commit.
- Gestion de la rétention.

## 12.5. Transaction et Outbox Pattern

La persistance d'un événement et l'enregistrement de sa publication doivent être réalisés dans la même transaction PostgreSQL.

Le mécanisme Outbox publie ensuite le message vers RabbitMQ.

Le système doit pouvoir reprendre les messages Outbox non publiés après une panne.

## 12.6. API

L'écriture des événements est principalement une interface interne entre Processing et Storage.

Les lectures destinées au Dashboard passent par Query Service.

# 13. QUERY SERVICE

## 13.1. Responsabilité

Fournir un modèle de lecture optimisé pour la consultation.

Ce service ne doit pas devenir propriétaire des événements originaux.

Il construit une projection de consultation à partir des événements persistés.

## 13.2. Base de données

Nom : `alp_query_db`

Tables :

```
audit_event_projection
audit_change_projection
actor_activity_projection
resource_activity_projection
projection_offsets
```

Les projections peuvent être reconstruites à partir des événements persistés, selon les règles de rétention.

## 13.3. Fonctionnalités

- Recherche multicritère.
- Consultation par événement.
- Historique d'une ressource.
- Historique d'un acteur.
- Recherche par corrélation.
- Filtres temporels.
- Pagination.
- Tri.
- Filtres par environnement et résultat.

## 13.4. API

| Méthode | Endpoint | Description |
|---|---|---|
| GET | `/audit/events` | Recherche d'événements |
| GET | `/audit/events/{id}` | Détail d'un événement |
| GET | `/audit/resources/{type}/{id}/history` | Historique d'une ressource |
| GET | `/audit/actors/{id}/history` | Historique d'un acteur |
| GET | `/audit/correlations/{id}` | Événements corrélés |

## 13.5. Cohérence éventuelle

Query Service reçoit les événements de manière asynchrone.

Il existe donc un délai possible entre la persistance dans Storage et l'apparition dans les résultats de recherche.

L'interface doit pouvoir signaler cet état.

# 14. INTEGRITY SERVICE

## 14.1. Responsabilité

Produire et vérifier les preuves cryptographiques associées aux événements.

## 14.2. Base de données

Nom : `alp_integrity_db`

Tables :

```
integrity_batches
integrity_leaves
integrity_checkpoints
integrity_signatures
integrity_verification_jobs
integrity_verification_results
```

## 14.3. Mécanisme proposé

Pour chaque événement :

1. Construire une représentation canonique des données concernées.
2. Calculer une empreinte cryptographique.
3. Ajouter cette empreinte à un lot.
4. Construire une racine Merkle.
5. Signer le checkpoint.
6. Conserver le checkpoint et sa preuve indépendamment du stockage principal.
7. Permettre une vérification ultérieure.

Les empreintes doivent inclure les éléments essentiels à la provenance et à l'identité de l'événement.

La représentation canonique doit être définie précisément afin d'éviter des empreintes différentes pour des données sémantiquement identiques.

## 14.4. API

| Méthode | Endpoint | Description |
|---|---|---|
| POST | `/integrity/verify` | Demander une vérification |
| GET | `/integrity/checkpoints` | Lister les checkpoints |
| GET | `/integrity/checkpoints/{id}` | Consulter un checkpoint |
| GET | `/integrity/events/{id}/proof` | Obtenir une preuve |
| GET | `/integrity/jobs/{id}` | Consulter une vérification |

## 14.5. Garanties

ALP ne doit pas prétendre être inviolable.

Il doit pouvoir fournir des preuves permettant de détecter des altérations dans les limites de son modèle de confiance.

La protection doit inclure :

- Des clés de signature protégées.
- Une séparation des privilèges.
- Des checkpoints indépendants.
- Des sauvegardes.
- Un archivage immuable lorsqu'il est activé.
- Une procédure de rotation des clés.

# 15. POLICY SERVICE

## 15.1. Responsabilité

Gérer les politiques d'audit applicables aux organisations, projets et applications.

## 15.2. Base de données

Nom : `alp_policy_db`

Tables :

```
audit_policies
policy_versions
policy_assignments
retention_rules
redaction_rules
policy_audit_events
```

## 15.3. Politiques

Les catégories de politiques comprennent :

**Collection**
- Types d'événements autorisés.
- Sources autorisées.
- Environnements concernés.

**Redaction**
- Champs à masquer.
- Champs à exclure.
- Règles de minimisation.

**Retention**
- Durée de conservation.
- Archivage.
- Suppression autorisée.
- Exceptions de conservation.

## 15.4. API

| Méthode | Endpoint | Description |
|---|---|---|
| POST | `/policies` | Créer une politique |
| GET | `/policies` | Lister les politiques |
| GET | `/policies/{id}` | Consulter une politique |
| PUT | `/policies/{id}` | Modifier une politique |
| POST | `/policies/{id}/activate` | Activer |
| POST | `/policies/{id}/deactivate` | Désactiver |
| GET | `/policies/{id}/versions` | Consulter les versions |

Une modification de politique doit elle-même produire un événement de méta-audit.

# 16. REPORTING SERVICE

## 16.1. Responsabilité

Générer des rapports à partir des données d'audit.

## 16.2. Base de données

Nom : `alp_reporting_db`

Tables :

```
report_requests
report_jobs
report_artifacts
report_access_logs
```

## 16.3. Formats

- JSON.
- CSV.
- PDF.

## 16.4. API

| Méthode | Endpoint | Description |
|---|---|---|
| POST | `/reports` | Demander un rapport |
| GET | `/reports` | Lister les rapports |
| GET | `/reports/{id}` | Consulter un rapport |
| GET | `/reports/{id}/download` | Télécharger un rapport |
| DELETE | `/reports/{id}` | Supprimer un artefact autorisé |

## 16.5. Sécurité

Un rapport doit être accessible uniquement aux utilisateurs autorisés.

Chaque demande, génération, téléchargement et suppression doit être audité.

Les exports sensibles peuvent être accompagnés d'une preuve d'intégrité.

---

# PARTIE IV — BASES DE DONNÉES ET PROPRIÉTÉ DES DONNÉES

# 17. CARTOGRAPHIE DES BASES

| Microservice | Base | Données principales |
|---|---|---|
| Identity | alp_identity_db | Utilisateurs, rôles, sessions |
| Tenant | alp_tenant_db | Organisations, adhésions |
| Project | alp_project_db | Projets, applications |
| Ingestion | alp_ingestion_db | Reçus, idempotence |
| Processing | alp_processing_db | Jobs, erreurs |
| Storage | alp_audit_db | Événements et modifications |
| Query | alp_query_db | Projections de recherche |
| Integrity | alp_integrity_db | Checkpoints, signatures |
| Policy | alp_policy_db | Politiques et versions |
| Reporting | alp_reporting_db | Rapports et artefacts |

## 17.1. Règles SQL

- Utiliser des migrations versionnées.
- Ajouter des contraintes d'intégrité.
- Utiliser des identifiants stables.
- Stocker les dates en UTC.
- Indexer les champs fréquemment recherchés.
- Partitionner les grandes tables temporelles.
- Prévoir des sauvegardes et des restaurations testées.

## 17.2. Isolation des tenants

Tous les événements doivent être associés à un `tenant_id`.

Chaque requête de consultation doit appliquer les restrictions d'accès avant de retourner les résultats.

Les protections doivent être appliquées dans le code métier et renforcées par les mécanismes de sécurité PostgreSQL lorsque cela est adapté.

---

# PARTIE V — RABBITMQ ET CONTRATS DE MESSAGERIE

# 18. CONFIGURATION RABBITMQ

## 18.1. Architecture

RabbitMQ sera utilisé comme broker de messages.

Les exchanges seront de type `topic` pour permettre un routage par événement.

## 18.2. Exchanges

| Exchange | Type | Responsabilité |
|---|---|---|
| `alp.audit` | topic | Événements d'audit |
| `alp.identity` | topic | Événements d'identité |
| `alp.tenant` | topic | Événements d'organisation |
| `alp.project` | topic | Événements de projets |
| `alp.reporting` | topic | Événements de rapports |
| `alp.deadletter` | topic | Messages en échec définitif |

## 18.3. Routing keys

```
audit.event.accepted
audit.event.processed
audit.event.persisted
audit.event.rejected

audit.integrity.requested
audit.integrity.verified
audit.integrity.failed

tenant.created
tenant.updated

project.created
project.updated

application.created
application.disabled

report.requested
report.generated
report.failed
```

## 18.4. Queues

| Queue | Consommateur |
|---|---|
| `alp.audit.processing.q` | Processing Service |
| `alp.audit.query-projection.q` | Query Service |
| `alp.audit.integrity.q` | Integrity Service |
| `alp.audit.reporting.q` | Reporting Service |
| `alp.audit.policy.q` | Policy Service |
| `alp.identity.events.q` | Services abonnés |
| `alp.tenant.events.q` | Services abonnés |
| `alp.project.events.q` | Services abonnés |

Les queues doivent être durables et les messages persistants lorsque leur criticité le nécessite.

Les consommateurs doivent utiliser les acknowledgements manuels et ne confirmer un message qu'après le traitement durable requis.

# 19. CONTRAT COMMUN DES MESSAGES

Chaque message RabbitMQ doit contenir une enveloppe standard.

Exemple :

```json
{
  "messageId": "msg_0192a45b",
  "eventType": "audit.event.accepted",
  "schemaVersion": "1.0",
  "occurredAt": "2026-12-17T10:35:42Z",
  "producer": "alp-ingestion-service",
  "correlationId": "corr_001",
  "causationId": null,
  "data": {}
}
```

Champs obligatoires :

- `messageId` : identifiant unique du message.
- `eventType` : type de l'événement.
- `schemaVersion` : version du contrat.
- `occurredAt` : date de création.
- `producer` : service producteur.
- `correlationId` : identifiant de corrélation.
- `data` : contenu du message.

## 19.1. Contrat : audit.event.accepted

Producteur : Ingestion Service.

Consommateur : Processing Service.

```json
{
  "messageId": "msg_001",
  "eventType": "audit.event.accepted",
  "schemaVersion": "1.0",
  "occurredAt": "2026-12-17T10:35:42Z",
  "producer": "alp-ingestion-service",
  "correlationId": "corr_001",
  "data": {
    "eventId": "evt_001",
    "tenantId": "tenant_001",
    "applicationId": "app_001",
    "receiptId": "rcpt_001",
    "payload": {
      "type": "alp.audit.entity.updated",
      "subject": "customer/125"
    }
  }
}
```

Pour le MVP, le message peut transporter l'événement validé complet, dans les limites de taille définies. Le contenu sensible doit déjà respecter les règles de sécurité applicables.

## 19.2. Contrat : audit.event.processed

Producteur : Processing Service.

Consommateur : Storage Service.

```json
{
  "messageId": "msg_002",
  "eventType": "audit.event.processed",
  "schemaVersion": "1.0",
  "occurredAt": "2026-12-17T10:36:00Z",
  "producer": "alp-processing-service",
  "correlationId": "corr_001",
  "data": {
    "eventId": "evt_001",
    "tenantId": "tenant_001",
    "projectId": "project_001",
    "applicationId": "app_001",
    "action": "CUSTOMER_UPDATED",
    "resourceType": "Customer",
    "resourceId": "125",
    "outcome": "SUCCESS",
    "payload": {}
  }
}
```

## 19.3. Contrat : audit.event.persisted

Producteur : Storage Service.

Consommateurs : Query, Integrity et Reporting.

```json
{
  "messageId": "msg_003",
  "eventType": "audit.event.persisted",
  "schemaVersion": "1.0",
  "occurredAt": "2026-12-17T10:36:01Z",
  "producer": "alp-storage-service",
  "correlationId": "corr_001",
  "data": {
    "eventId": "evt_001",
    "tenantId": "tenant_001",
    "applicationId": "app_001",
    "persistedAt": "2026-12-17T10:36:01Z",
    "storageReference": "evt_001"
  }
}
```

Ce message est publié uniquement après la transaction de persistance.

## 19.4. Contrat : audit.integrity.verified

Producteur : Integrity Service.

Consommateur : Reporting Service et autres services autorisés.

```json
{
  "messageId": "msg_004",
  "eventType": "audit.integrity.verified",
  "schemaVersion": "1.0",
  "occurredAt": "2026-12-17T10:40:00Z",
  "producer": "alp-integrity-service",
  "correlationId": "corr_001",
  "data": {
    "checkpointId": "checkpoint_001",
    "verificationStatus": "VALID",
    "algorithm": "SHA-256",
    "verifiedAt": "2026-12-17T10:40:00Z"
  }
}
```

## 19.5. Contrat : report.requested

Producteur : Reporting Service.

Consommateur : Worker de génération du service.

```json
{
  "messageId": "msg_005",
  "eventType": "report.requested",
  "schemaVersion": "1.0",
  "occurredAt": "2026-12-17T11:00:00Z",
  "producer": "alp-reporting-service",
  "correlationId": "corr_002",
  "data": {
    "reportId": "report_001",
    "tenantId": "tenant_001",
    "format": "PDF",
    "requestedBy": "user_001"
  }
}
```

## 19.6. Gestion des erreurs RabbitMQ

Chaque service consommateur doit prévoir :

- Retry avec délai progressif.
- Nombre maximal de tentatives.
- Dead Letter Queue.
- Journalisation des échecs.
- Idempotence.
- Reprise après redémarrage.

Un message ne doit pas être supprimé silencieusement après un échec.

## 19.7. Versionnement

Les changements incompatibles doivent créer une nouvelle version de contrat.

Les consommateurs doivent accepter les versions supportées et rejeter proprement les versions inconnues.

---

# PARTIE VI — SPÉCIFICATIONS DES API REST

# 20. CONVENTIONS API

## 20.1. Préfixe

Toutes les API publiques utiliseront :

`/api/v1/`

## 20.2. Formats

- JSON pour les échanges.
- ISO 8601 pour les dates.
- UTC pour les horodatages.
- UUID ou identifiants préfixés pour les ressources.
- UTF-8 pour les données textuelles.

## 20.3. Pagination

Format recommandé :

```json
{
  "items": [],
  "page": 1,
  "pageSize": 50,
  "totalItems": 1250,
  "totalPages": 25
}
```

Pour les recherches à grand volume, une pagination par curseur sera privilégiée.

## 20.4. Erreurs standardisées

Format recommandé :

```json
{
  "type": "https://alp.example.com/problems/validation",
  "title": "Validation failed",
  "status": 400,
  "detail": "The audit event is invalid.",
  "instance": "/api/v1/audit/events",
  "code": "AUDIT_EVENT_INVALID",
  "traceId": "trace_001"
}
```

Le format s'inspire de RFC 9457 (Problem Details for HTTP APIs).

# 21. API D'INGESTION — SPÉCIFICATION DÉTAILLÉE

## 21.1. Envoyer un événement

**Endpoint :**

`POST /api/v1/audit/events`

**Authentification :**

Identifiant et secret d'application, ou mécanisme d'authentification machine équivalent.

**Headers :**

```http
Content-Type: application/json
Authorization: Bearer <application-token>
Idempotency-Key: evt_001
X-Correlation-ID: corr_001
```

**Request Body :**

```json
{
  "specversion": "1.0",
  "id": "evt_001",
  "source": "billing-service",
  "type": "alp.audit.entity.updated",
  "subject": "customer/125",
  "time": "2026-12-17T10:35:42Z",
  "datacontenttype": "application/json",
  "data": {
    "schemaVersion": "1.0",
    "actor": {
      "id": "user_45",
      "type": "human"
    },
    "action": {
      "name": "CUSTOMER_UPDATED",
      "category": "DATA_MODIFICATION"
    },
    "resource": {
      "type": "Customer",
      "id": "125"
    },
    "changes": {
      "phone": {
        "old": "90XXXXXX",
        "new": "91XXXXXX"
      }
    },
    "outcome": "SUCCESS"
  }
}
```

Les identifiants de tenant, projet et application sont établis à partir des informations authentifiées de la source. Le client ne doit pas pouvoir s'attribuer librement une autre organisation.

**Réponse :**

HTTP 202.

```json
{
  "receiptId": "rcpt_001",
  "eventId": "evt_001",
  "status": "ACCEPTED",
  "receivedAt": "2026-12-17T10:35:43Z"
}
```

## 21.2. Envoyer un lot

`POST /api/v1/audit/events/batch`

```json
{
  "events": [
    {
      "specversion": "1.0",
      "id": "evt_002",
      "source": "billing-service",
      "type": "alp.audit.entity.created",
      "subject": "invoice/900",
      "time": "2026-12-17T10:40:00Z",
      "data": {}
    },
    {
      "specversion": "1.0",
      "id": "evt_003",
      "source": "billing-service",
      "type": "alp.audit.entity.updated",
      "subject": "invoice/900",
      "time": "2026-12-17T10:41:00Z",
      "data": {}
    }
  ]
}
```

Le serveur doit retourner un résultat par événement.

## 21.3. Consulter un reçu

`GET /api/v1/audit/receipts/{receiptId}`

Réponse :

```json
{
  "receiptId": "rcpt_001",
  "eventId": "evt_001",
  "status": "PERSISTED",
  "receivedAt": "2026-12-17T10:35:43Z",
  "persistedAt": "2026-12-17T10:35:45Z"
}
```

Les états exposés doivent être cohérents avec les étapes réellement atteintes.

# 22. API DE CONSULTATION

## 22.1. Recherche d'événements

`GET /api/v1/audit/events`

Paramètres :

```
tenantId
projectId
applicationId
environment
actorId
action
resourceType
resourceId
outcome
from
to
correlationId
page
pageSize
sort
```

Exemple :

```
GET /api/v1/audit/events?applicationId=app_001&action=CUSTOMER_UPDATED&from=2026-12-01T00:00:00Z&to=2026-12-17T23:59:59Z&page=1&pageSize=50
```

Réponse :

```json
{
  "items": [
    {
      "id": "evt_001",
      "action": "CUSTOMER_UPDATED",
      "actorId": "user_45",
      "resourceType": "Customer",
      "resourceId": "125",
      "outcome": "SUCCESS",
      "occurredAt": "2026-12-17T10:35:42Z"
    }
  ],
  "page": 1,
  "pageSize": 50,
  "totalItems": 1,
  "totalPages": 1
}
```

## 22.2. Détail d'un événement

`GET /api/v1/audit/events/{eventId}`

Doit retourner :

- Métadonnées.
- Acteur.
- Action.
- Ressource.
- Modifications autorisées.
- Source.
- Dates.
- Corrélation.
- Statut de persistance.
- Référence de preuve d'intégrité, si disponible.

## 22.3. Historique d'une ressource

`GET /api/v1/audit/resources/{resourceType}/{resourceId}/history`

Exemple :

`GET /api/v1/audit/resources/Customer/125/history`

## 22.4. Historique d'un acteur

`GET /api/v1/audit/actors/{actorId}/history`

## 22.5. Recherche par corrélation

`GET /api/v1/audit/correlations/{correlationId}`

Cette API doit permettre de reconstituer les événements liés à une opération métier entre plusieurs applications.

# 23. API D'INTÉGRITÉ

## 23.1. Vérifier un événement

`POST /api/v1/integrity/verify`

```json
{
  "eventIds": [
    "evt_001",
    "evt_002"
  ]
}
```

Réponse :

```json
{
  "verificationJobId": "verify_001",
  "status": "PENDING"
}
```

## 23.2. Consulter une preuve

`GET /api/v1/integrity/events/{eventId}/proof`

La réponse doit inclure :

- L'identifiant de l'événement.
- Son empreinte.
- L'algorithme.
- La preuve Merkle, si applicable.
- Le checkpoint associé.
- La signature.
- Les informations nécessaires à une vérification indépendante.

# 24. API DES POLITIQUES

## 24.1. Créer une politique

`POST /api/v1/policies`

```json
{
  "name": "Production Audit Policy",
  "scope": {
    "type": "PROJECT",
    "id": "project_001"
  },
  "redaction": {
    "fields": [
      "password",
      "accessToken",
      "secret"
    ]
  },
  "retention": {
    "durationDays": 365
  },
  "status": "ACTIVE"
}
```

Les durées et les règles de suppression devront être configurables en fonction des exigences légales et contractuelles applicables.

# 25. API DES RAPPORTS

## 25.1. Créer un rapport

`POST /api/v1/reports`

```json
{
  "name": "Monthly Audit Report",
  "format": "PDF",
  "filters": {
    "applicationId": "app_001",
    "from": "2026-12-01T00:00:00Z",
    "to": "2026-12-31T23:59:59Z"
  },
  "includeIntegrityProof": true
}
```

Réponse :

```json
{
  "reportId": "report_001",
  "status": "PENDING"
}
```

---

# PARTIE VII — AUTHENTIFICATION ET SÉCURITÉ

# 26. MODÈLE D'AUTHENTIFICATION

Deux types d'identités sont nécessaires.

## 26.1. Identité humaine

Pour les utilisateurs du Dashboard.

Mécanisme recommandé :

- OAuth 2.0 / OpenID Connect.
- Access tokens de courte durée.
- Refresh tokens protégés.
- MFA pour les comptes privilégiés.
- Révocation des sessions.

## 26.2. Identité machine

Pour les applications intégrées.

Mécanisme recommandé :

- Credentials propres à l'application.
- Secrets hachés et protégés.
- Rotation des clés.
- Révocation.
- Limitation des permissions.
- Possibilité d'utiliser OAuth 2.0 Client Credentials ou mTLS dans les environnements qui le nécessitent.

Les secrets ne doivent pas être inclus dans les dépôts de code.

# 27. AUTORISATIONS

Les rôles proposés sont :

| Rôle | Permissions principales |
|---|---|
| Platform Super Admin | Administration globale |
| Organization Owner | Administration de son organisation |
| Organization Admin | Gestion des membres et paramètres |
| Security Auditor | Consultation et vérification |
| Project Admin | Gestion des projets |
| Developer | Configuration des intégrations |
| Viewer | Consultation limitée |

Les permissions doivent être contrôlées dans les services concernés.

## 27.1. Permissions granulaires

Exemples :

```
tenant.read
tenant.update
tenant.members.manage

project.create
project.read
project.update
project.delete

application.create
application.read
application.update
application.credentials.manage

audit.events.read
audit.events.search
audit.events.export

integrity.verify
integrity.proof.read

policy.read
policy.create
policy.update

report.create
report.read
report.download
```

# 28. MÉTA-AUDIT

ALP doit enregistrer les opérations sensibles effectuées sur sa propre infrastructure.

Exemples :

- Connexion d'un administrateur.
- Consultation d'un événement sensible.
- Exportation d'un historique.
- Modification d'une politique.
- Modification des permissions.
- Création d'une clé API.
- Révocation d'une clé.
- Vérification d'intégrité.

Les événements de méta-audit doivent être envoyés au pipeline d'audit avec une provenance interne identifiable.

Il faut éviter qu'une opération d'audit génère une boucle infinie d'événements d'audit.

---

# PARTIE VIII — SDK ET INTÉGRATION

# 29. ARCHITECTURE DES SDK

Chaque SDK doit partager un contrat fonctionnel commun.

Structure indicative du SDK .NET :

```
Alp.Sdk.DotNet/
│
├── Core/
│   ├── AlpClient.cs
│   ├── AlpOptions.cs
│   └── AuditEvent.cs
│
├── Transport/
│   ├── HttpTransport.cs
│   ├── BatchSender.cs
│   └── RetryPolicy.cs
│
├── Buffering/
│   ├── EventBuffer.cs
│   └── LocalQueue.cs
│
├── Security/
│   ├── CredentialProvider.cs
│   └── RedactionEngine.cs
│
├── Extensions/
│   ├── AspNetCore/
│   └── EntityFrameworkCore/
│
└── Tests/
```

## 29.1. Interfaces communes

Chaque SDK devra exposer des fonctionnalités équivalentes :

```csharp
public interface IAlpAuditClient
{
    Task<AuditResult> LogAsync(
        AuditEvent auditEvent,
        CancellationToken cancellationToken = default
    );

    Task<BatchAuditResult> LogBatchAsync(
        IEnumerable<AuditEvent> events,
        CancellationToken cancellationToken = default
    );

    Task FlushAsync(
        CancellationToken cancellationToken = default
    );
}
```

Les signatures définitives seront adaptées aux conventions du langage.

## 29.2. Fonctionnement attendu

Le SDK doit :

1. Recevoir un événement.
2. Valider les données.
3. Appliquer les règles locales de masquage.
4. Attribuer un identifiant unique.
5. Ajouter l'événement à une file locale.
6. Transmettre les événements selon la stratégie configurée.
7. Gérer les erreurs.
8. Réessayer les transmissions temporaires.
9. Confirmer les événements acceptés.
10. Conserver les événements non confirmés selon les limites configurées.

La file locale doit être configurable. Une file persistante sur disque peut être proposée pour les applications qui exigent une meilleure résilience.

## 29.3. Middleware ASP.NET Core

Le middleware doit pouvoir enregistrer les événements compatibles :

- Début de requête.
- Fin de requête.
- Identité authentifiée.
- Accès refusé.
- Résultat de l'opération.

Il ne doit pas enregistrer automatiquement les corps HTTP complets sans politique explicite.

## 29.4. Intercepteur EF Core

L'intercepteur doit pouvoir détecter :

- Ajout d'entités.
- Modification d'entités.
- Suppression d'entités.

Il doit identifier les propriétés modifiées et respecter les exclusions configurées.

Les modifications doivent être liées au résultat de la transaction métier. Pour les opérations exigeant une garantie forte, un mécanisme transactionnel de type Outbox dans l'application cliente peut être nécessaire.

---

# PARTIE IX — INFRASTRUCTURE ET DÉPLOIEMENT

# 30. ENVIRONNEMENT DE DÉVELOPPEMENT

Technologies :

- Docker.
- Docker Compose.
- PostgreSQL.
- RabbitMQ.
- Redis facultatif.
- Services ASP.NET Core.
- Next.js.

## 30.1. Infrastructure initiale

```
infrastructure/
│
├── docker/
│   ├── gateway/
│   ├── services/
│   └── dashboard/
│
├── postgres/
│   ├── init/
│   └── backups/
│
├── rabbitmq/
│   ├── definitions/
│   └── configuration/
│
├── secrets/
│
└── scripts/
```

## 30.2. Conteneurs

Chaque microservice doit posséder son propre Dockerfile.

Les services doivent être exécutables indépendamment.

Le fichier Docker Compose doit permettre de démarrer l'ensemble de l'environnement de développement.

## 30.3. Variables d'environnement

Exemples :

```
ASPNETCORE_ENVIRONMENT=Development

DATABASE_CONNECTION_STRING=...

RABBITMQ_HOST=rabbitmq
RABBITMQ_PORT=5672
RABBITMQ_USERNAME=...
RABBITMQ_PASSWORD=...

JWT_AUTHORITY=...
JWT_AUDIENCE=...

ALP_LOG_LEVEL=Information
```

Les valeurs secrètes ne doivent pas être versionnées dans Git.

## 30.4. Déploiement de production

Pour la production :

- TLS obligatoire.
- Secrets protégés.
- Bases de données sauvegardées.
- Broker configuré durablement.
- Contrôle des accès réseau.
- Migrations maîtrisées.
- Limites de ressources.
- Plan de restauration.
- Rotation des clés.

Kubernetes pourra être introduit lorsque le nombre d'instances, les exigences de disponibilité et les besoins d'exploitation le justifieront.

---

# PARTIE X — TESTS ET QUALITÉ

# 31. STRATÉGIE DE TEST

## 31.1. Tests unitaires

Chaque microservice doit tester :

- Entités.
- Value Objects.
- Cas d'utilisation.
- Règles métier.
- Validations.
- Permissions.

## 31.2. Tests d'intégration

Tester :

- PostgreSQL.
- RabbitMQ.
- API internes.
- Persistance.
- Idempotence.
- Outbox.
- Reprise après incident.

## 31.3. Tests de contrats

Les producteurs et consommateurs doivent être testés contre les mêmes schémas de messages.

Les SDK doivent également être testés contre les contrats d'ingestion.

## 31.4. Tests de sécurité

Scénarios minimums :

- Tentative d'accès à un autre tenant.
- Réutilisation d'une clé révoquée.
- Injection de données malveillantes.
- Envoi d'événements invalides.
- Manipulation des paramètres d'export.
- Tentative de modification des événements.
- Vérification d'une preuve falsifiée.
- Accès non autorisé aux rapports.

## 31.5. Tests de charge

Les tests doivent mesurer :

- Événements acceptés par seconde.
- Latence d'ingestion.
- Latence de persistance.
- Délai de disponibilité dans Query.
- Débit de traitement RabbitMQ.
- Temps de recherche.
- Temps de vérification.
- Comportement sous charge.
- Reprise après interruption.

Aucun chiffre de capacité ne doit être annoncé avant les mesures sur l'infrastructure cible.

---

# PARTIE XI — OBSERVABILITÉ TECHNIQUE INTERNE

# 32. SUIVI DE L'INFRASTRUCTURE ALP

ALP n'est pas une plateforme générale d'observabilité, mais ses propres services doivent être exploitables.

Les équipes techniques doivent pouvoir diagnostiquer :

- Une indisponibilité de service.
- Une erreur de communication.
- Une file RabbitMQ bloquée.
- Un traitement en échec.
- Une connexion base de données interrompue.

Les métriques techniques internes et les traces distribuées peuvent être collectées par des outils externes.

Elles ne doivent pas être confondues avec les événements d'audit des applications clientes.

Les journaux techniques internes d'ALP doivent rester séparés des données d'audit conservées pour les clients.

---

# PARTIE XII — ORGANISATION DU CODE

# 33. STRUCTURE GLOBALE DU MONOREPO

```
ALP/
│
├── docs/
│   ├── architecture/
│   │   ├── ADD.md
│   │   ├── diagrams/
│   │   └── ADR/
│   │
│   ├── api/
│   ├── security/
│   ├── contracts/
│   └── deployment/
│
├── contracts/
│   ├── events/
│   │   ├── audit/
│   │   ├── identity/
│   │   ├── tenant/
│   │   └── project/
│   │
│   ├── json-schema/
│   └── openapi/
│
├── services/
│   ├── api-gateway/
│   ├── identity-service/
│   ├── tenant-service/
│   ├── project-service/
│   ├── ingestion-service/
│   ├── processing-service/
│   ├── storage-service/
│   ├── query-service/
│   ├── integrity-service/
│   ├── policy-service/
│   └── reporting-service/
│
├── sdks/
│   ├── dotnet/
│   ├── javascript/
│   ├── python/
│   ├── php/
│   ├── java/
│   ├── go/
│   ├── rust/
│   └── flutter/
│
├── dashboard/
│   └── web/
│
├── infrastructure/
│   ├── docker/
│   ├── postgres/
│   ├── rabbitmq/
│   └── kubernetes/
│
├── tests/
│   ├── integration/
│   ├── contract/
│   ├── security/
│   ├── performance/
│   └── e2e/
│
├── examples/
│
├── scripts/
│
├── .github/
│   └── workflows/
│
├── docker-compose.yml
└── README.md
```

---

# PARTIE XIII — SCÉNARIOS DE SÉQUENCE

# 34. SCÉNARIO 1 : ENVOI D'UN ÉVÉNEMENT

Flux : Application cliente → SDK → API Gateway → Ingestion → RabbitMQ → Processing → Storage → PostgreSQL.

Résultat attendu : l'événement est reçu, accepté, traité puis persisté.

# 35. SCÉNARIO 2 : CONSULTATION D'UN HISTORIQUE

Flux : Utilisateur → Dashboard → API Gateway → Identity → Query Service → Query DB.

Le contrôle d'accès doit également être effectué dans Query Service. La vérification par le Gateway ne suffit pas.

# 36. SCÉNARIO 3 : VÉRIFICATION D'INTÉGRITÉ

Flux : Auditeur → Dashboard → API Gateway → Integrity Service → Storage → Audit DB → Key Management.

La clé privée de signature doit rester protégée. La vérification doit utiliser les clés publiques ou le mécanisme cryptographique approprié.

# 37. SCÉNARIO 4 : INDISPONIBILITÉ DE RABBITMQ

Le service ne doit pas accepter définitivement un événement si sa publication durable a échoué.

---

# PARTIE XIV — DÉCISIONS ARCHITECTURALES (ADR)

# 38. ADR-001 : ARCHITECTURE MICROSERVICES

**Décision :** adopter une architecture microservices.

**Motivation :**
- Séparation des responsabilités.
- Déploiement indépendant.
- Évolution indépendante.
- Possibilité de mise à l'échelle ciblée.

**Conséquence :**
- Complexité opérationnelle plus élevée.
- Besoin de contrats stables.
- Gestion des communications distribuées.
- Gestion de la cohérence éventuelle.

# 39. ADR-002 : BACKEND C# / ASP.NET CORE

**Décision :** utiliser C# et ASP.NET Core pour les services backend initiaux.

**Motivation :**
- Architecture adaptée aux API et aux services.
- Typage fort.
- Écosystème mature.
- Possibilité de développer les SDK .NET.

Les SDK des autres langages resteront indépendants du backend.

# 40. ADR-003 : POSTGRESQL

**Décision :** PostgreSQL comme système relationnel initial.

**Motivation :**
- Transactions.
- Contraintes.
- Indexation.
- Partitionnement.
- Support JSONB.

L'ajout de systèmes de stockage spécialisés dépendra des résultats des tests de charge et des besoins réels.

# 41. ADR-004 : RABBITMQ

**Décision :** RabbitMQ pour la communication asynchrone.

**Motivation :**
- Files durables.
- Routage.
- Accusés de réception.
- Retry et Dead Letter Queues.
- Découplage des services.

# 42. ADR-005 : MODÈLE D'ÉVÉNEMENT

**Décision :** CloudEvents comme enveloppe et schéma ALP versionné pour le contenu métier.

**Motivation :**
- Interopérabilité.
- Versionnement.
- Indépendance du langage.
- Normalisation des événements.

# 43. ADR-006 : MODÈLE DE LECTURE

**Décision :** Query Service possède sa propre base de projections.

**Motivation :**
- Recherches optimisées.
- Isolation des lectures.
- Évolution indépendante.
- Absence de lecture directe dans la base de Storage.

# 44. ADR-007 : OUTBOX PATTERN

**Décision :** utiliser Outbox pour publier les événements après persistance.

**Motivation :**
- Éviter les incohérences entre transaction PostgreSQL et publication RabbitMQ.
- Assurer la reprise après panne.
- Garantir une publication contrôlée des événements persistés.

# 45. ADR-008 : INTÉGRITÉ CRYPTOGRAPHIQUE

**Décision :** combiner empreintes cryptographiques, Merkle trees, signatures et checkpoints indépendants.

**Motivation :**
- Détection des altérations.
- Vérification indépendante.
- Protection des preuves.

Un hash isolé n'est pas considéré comme une garantie suffisante.

---

# PARTIE XV — PLAN D'IMPLÉMENTATION TECHNIQUE

# 46. ORDRE DE CONSTRUCTION

Les services seront développés dans l'ordre suivant.

| Ordre | Composant | Résultat attendu |
|---|---|---|
| 1 | Infrastructure initiale | Docker, PostgreSQL, RabbitMQ |
| 2 | API Gateway | Point d'entrée |
| 3 | Identity Service | Authentification |
| 4 | Tenant Service | Organisations |
| 5 | Project Service | Projets et applications |
| 6 | Ingestion Service | Réception |
| 7 | Processing Service | Traitement |
| 8 | Storage Service | Persistance |
| 9 | Query Service | Consultation |
| 10 | Integrity Service | Vérification |
| 11 | Policy Service | Politiques |
| 12 | Reporting Service | Rapports |
| 13 | SDK .NET | Première intégration |
| 14 | Dashboard | Interface de gestion |

Le SDK .NET et le Dashboard peuvent être développés en parallèle de certains services backend lorsque leurs contrats sont stabilisés.

# 47. JALONS DE VALIDATION

## Jalon 1 — Infrastructure opérationnelle

- Les conteneurs démarrent.
- PostgreSQL est accessible.
- RabbitMQ est accessible.
- Les services possèdent leur configuration.

## Jalon 2 — Gestion des organisations

- Authentification opérationnelle.
- Création d'organisation.
- Création de projet.
- Enregistrement d'application.
- Création de clé d'intégration.

## Jalon 3 — Pipeline d'audit opérationnel

- Événement envoyé par SDK.
- Validation.
- Publication RabbitMQ.
- Traitement.
- Persistance.

## Jalon 4 — Consultation opérationnelle

- Recherche.
- Détail d'événement.
- Historique de ressource.
- Historique d'acteur.

## Jalon 5 — Intégrité opérationnelle

- Calcul d'empreintes.
- Checkpoints.
- Signature.
- Vérification.

## Jalon 6 — Produit exploitable

- Dashboard.
- Gestion des politiques.
- Rapports.
- Documentation.
- Déploiement self-hosted.

---

# PARTIE XVI — EXIGENCES TECHNIQUES DE VALIDATION

# 48. CONDITIONS DE VALIDATION ARCHITECTURALE

L'architecture sera considérée comme correctement implémentée lorsque :

1. Les microservices sont indépendants.
2. Chaque service possède ses propres migrations.
3. Aucun service ne consulte directement la base d'un autre.
4. Les communications REST sont documentées.
5. Les messages RabbitMQ sont versionnés.
6. Les messages sont traités de manière idempotente.
7. Les événements acceptés sont conservés durablement dans le pipeline.
8. Les erreurs de traitement sont récupérables.
9. Les données des organisations sont isolées.
10. Les permissions sont contrôlées côté serveur.
11. Les événements persistés sont consultables.
12. Les projections de Query peuvent être reconstruites.
13. Les preuves cryptographiques peuvent être vérifiées.
14. Les accès sensibles à ALP sont audités.
15. Les services sont testés indépendamment.
16. Le déploiement local est reproductible.
17. Les procédures de sauvegarde et restauration sont documentées.

# 49. POINTS TECHNIQUES À FINALISER AVANT LA PRODUCTION

Les points suivants nécessitent une spécification complémentaire avant de déclarer ALP prêt pour une exploitation réelle :

- Définition complète du JSON Schema ALP.
- Choix définitif des algorithmes et de la représentation canonique cryptographique.
- Stratégie de stockage des checkpoints indépendants.
- Gestion des clés et intégration KMS.
- Contrat précis de rétention et de suppression.
- Limites de taille des événements et des lots.
- Quotas par organisation.
- Sémantique de l'idempotence.
- Politique de reprise des SDK.
- Objectifs mesurables de performance et de disponibilité.
- Procédures de migration des versions de contrats.
- Politique de restauration après sinistre.

# 50. CONCLUSION

L'architecture ALP repose sur une séparation claire entre les fonctions de gestion, de collecte, de traitement, de stockage, de consultation et de vérification des journaux d'audit.

Le système utilise :

- ASP.NET Core pour les microservices backend.
- PostgreSQL pour les bases de données indépendantes.
- RabbitMQ pour les communications asynchrones.
- REST pour les interfaces.
- CloudEvents et les schémas ALP versionnés pour les contrats.
- Next.js pour le Dashboard.
- Des SDK multi-langages pour les intégrations.

La priorité d'implémentation est le pipeline d'audit complet :

**Application cliente → SDK → Ingestion → RabbitMQ → Processing → Storage → Query → Integrity.**

Ce pipeline doit être fonctionnel, fiable, sécurisé et testable avant d'étendre l'écosystème aux autres SDK et fonctionnalités.

**ALP — Audit Logs Platform**  
*Architecture Design Document — Version 1.0*  
**Fin du document.**

---

# ANNEXE A — SPÉCIFICATIONS COMPLÉMENTAIRES DES COMPOSANTS CRITIQUES

## A.1 Ingestion Service — composants

- `AuditEventsController` : exposer les endpoints de collecte.
- `SourceAuthentication` : vérifier la source émettrice.
- `EventValidator` : valider le schéma et les champs.
- `QuotaChecker` : vérifier les limites du projet.
- `IdempotencyManager` : identifier les requêtes répétées.
- `IngestionRepository` : persister les états de réception.
- `OutboxRepository` : enregistrer les messages à publier.
- `OutboxPublisher` : publier les messages dans RabbitMQ.

## A.2 Processing Service — composants

- `RabbitMQ Consumer` : lire les messages.
- `Event Deserializer` : désérialiser.
- `Schema Validation` : valider.
- `Data Redaction` : masquer les données sensibles.
- `Event Enrichment` : enrichir.
- `Event Normalizer` : normaliser.
- `Deduplication` : dédupliquer.
- `Processed Event Publisher` : publier l'événement traité.

L'ordre exact des opérations doit garantir que les données sensibles ne sont jamais persistées dans leur forme non autorisée. Les opérations de masquage doivent intervenir avant la publication de l'événement destiné au stockage.

## A.3 Audit Storage Service — composants

- `Processed Event Consumer` : recevoir l'événement traité.
- `Persistence Validator` : valider la persistance.
- `Audit Event Mapper` : mapper.
- `Audit Repository` : persister.
- `PostgreSQL` : stockage.
- `Persistence Event Publisher` : publier `AuditEventPersisted` uniquement après validation de la transaction d'écriture.

## A.4 Integrity Service — composants

- `Persisted Event Consumer` : recevoir l'événement persisté.
- `Canonical Event Loader` : charger la représentation canonique.
- `SHA-256 Hash Engine` : calculer l'empreinte.
- `Batch Builder` : construire le lot.
- `Merkle Root Generator` : générer la racine Merkle.
- `Checkpoint Signer` : signer le checkpoint.
- `Key Management` : gérer les clés.
- `Protected Archive` : archiver les preuves.
- `Verification Engine` : vérifier l'intégrité.

L'empreinte doit être calculée sur une représentation canonique et stable de l'événement, après les transformations et masquages autorisés. La procédure de canonicalisation doit être spécifiée et versionnée pour permettre de recalculer les mêmes empreintes.

## A.5 Query & Export Service — composants

- `RabbitMQ Audit Projection Consumer` : recevoir les événements persistés.
- `Projection Builder` : construire les projections.
- `Query Database` : stocker les projections.
- `Search API` : exposer la recherche.
- `Export Worker` : générer les exports.
- `Audit Storage API` : lire l'événement faisant autorité.
- `Integrity API` : obtenir une preuve de vérification.
- `Object Storage` : stocker les exports.

Les projections de recherche peuvent être temporairement en retard sur la base centrale. L'interface doit donc afficher un éventuel décalage de synchronisation et ne pas présenter une projection comme une preuve définitive.

---

# ANNEXE B — MODÈLE DE DONNÉES ET RELATIONS MÉTIER

Relations logiques principales (chaque service possède ses propres tables, liées par identifiants et non par clés étrangères interbases) :

- Un utilisateur possède un identifiant global.
- Une organisation possède plusieurs projets.
- Un projet peut avoir plusieurs environnements.
- Une source d'événements appartient à un projet.
- Un événement appartient à un projet et à une organisation.
- Un événement conserve l'identité de sa source d'origine.
- Un événement peut être associé à une ou plusieurs preuves techniques de vérification selon la stratégie retenue.

Règles d'identification :

Les relations entre bases de services sont représentées par des identifiants, et non par des clés étrangères interbases.

---

# ANNEXE C — MATRICE DES RESPONSABILITÉS ET DES COMMUNICATIONS

| Service émetteur | Service destinataire | Moyen | Objet |
|---|---|---|---|
| Gateway | Identity | REST | Vérifier les accès |
| Gateway | Tenant | REST | Vérifier le périmètre projet |
| Ingestion | Policy | REST ou cache versionné | Obtenir la politique applicable |
| Ingestion | RabbitMQ | Événement | Publier la réception |
| Processing | Policy | REST ou cache versionné | Appliquer la politique |
| Processing | RabbitMQ | Événement | Publier l'événement traité |
| Storage | RabbitMQ | Événement | Signaler la persistance |
| Integrity | Storage | API interne | Lire les données faisant autorité |
| Integrity | RabbitMQ | Événement | Publier le résultat de vérification |
| Query | Storage | API interne | Lire un événement faisant autorité |
| Query | Integrity | API interne | Obtenir une preuve de vérification |
| Query | Object Storage | API | Produire et stocker les exports |

Les communications REST doivent être protégées par une identité de service. Les événements RabbitMQ doivent être validés selon leur contrat et leur origine.

---

# ANNEXE D — GESTION DES ÉTATS ET DES ERREURS

## D.1 Cycle de vie de l'événement

```
RECEIVED
    |
    v
ACCEPTED
    |
    v
PROCESSING
    |
    v
PROCESSED
    |
    v
PERSISTED
    |
    v
INTEGRITY_PENDING
    |
    +----> INTEGRITY_VERIFIED
    |
    +----> INTEGRITY_FAILED
```

États alternatifs :

```
REJECTED
PROCESSING_FAILED
PERSISTENCE_FAILED
INTEGRITY_UNAVAILABLE
```

Une erreur temporaire ne doit pas automatiquement faire passer l'événement à un état d'échec définitif. Le système doit distinguer les erreurs récupérables des erreurs permanentes.

## D.2 Suivi des traitements

Chaque événement doit conserver ou permettre de retrouver :

- Son identifiant initial.
- Son identifiant d'ingestion.
- Son identifiant de corrélation.
- Son application source.
- Son état courant.
- Ses dates de traitement.
- Ses éventuels motifs de rejet.
- Son état de persistance.
- Son état de vérification.

Cette traçabilité est essentielle pour diagnostiquer les pertes, retards et incohérences.

---

# ANNEXE E — CONFIGURATION TECHNIQUE DE RÉFÉRENCE

Exemple de configuration d'environnement pour le développement :

```
ALP_ENVIRONMENT=Development

ALP_GATEWAY_URL=http://localhost:5000

IDENTITY_DB=Host=postgres;Database=alp_identity
TENANT_DB=Host=postgres;Database=alp_tenant
INGESTION_DB=Host=postgres;Database=alp_ingestion
POLICY_DB=Host=postgres;Database=alp_policy
AUDIT_DB=Host=postgres;Database=alp_audit
INTEGRITY_DB=Host=postgres;Database=alp_integrity
QUERY_DB=Host=postgres;Database=alp_query

RABBITMQ_HOST=rabbitmq
RABBITMQ_PORT=5672
RABBITMQ_VHOST=/alp

OBJECT_STORAGE_ENDPOINT=http://object-storage:9000

ALP_LOG_LEVEL=Information
```

Cet exemple est un modèle de configuration, pas un fichier de secrets prêt pour la production. Les mots de passe, clés et certificats doivent être fournis séparément par un gestionnaire de secrets.

## E.1 Ports de développement proposés

| Composant | Port |
|---|---|
| API Gateway | 5000 |
| Identity Service | 5101 |
| Tenant Service | 5102 |
| Ingestion Service | 5103 |
| Policy Service | 5104 |
| Processing Service | 5105 |
| Audit Storage Service | 5106 |
| Integrity Service | 5107 |
| Query & Export Service | 5108 |
| Dashboard Web | 3000 |
| RabbitMQ AMQP | 5672 |
| RabbitMQ Management | 15672 |
| PostgreSQL | 5432 |
| Object Storage API | 9000 |

Ces ports sont des conventions locales de développement. Ils ne doivent pas nécessairement être exposés publiquement.

---

# ANNEXE F — CONDITIONS DE PASSAGE EN PRODUCTION

Avant de considérer ALP comme une plateforme exploitable en production, les points suivants doivent être validés :

- Tous les microservices possèdent leur propre base et leurs migrations.
- Les accès interservices sont authentifiés.
- Les contrats REST sont documentés dans OpenAPI.
- Les contrats RabbitMQ sont versionnés.
- Le traitement des doublons est testé.
- Les transactions Outbox sont opérationnelles.
- Les files RabbitMQ sont durables et les reprises testées.
- Les événements sensibles sont masqués avant persistance.
- L'isolation des organisations et projets est testée.
- Les clés d'intégration peuvent être révoquées.
- Les événements conservés sont protégés contre les modifications non autorisées.
- Les checkpoints d'intégrité sont protégés indépendamment.
- Les exports sont contrôlés et audités.
- Les sauvegardes et restaurations ont été testées.
- Les performances sont mesurées sur des volumes réalistes.
- Les SDK disposent d'exemples et de tests d'intégration.
- Les procédures de reprise après incident sont documentées.

---

# ANNEXE G — RÉFÉRENCES TECHNIQUES

- CloudEvents — format d'enveloppe standard des événements.
- RabbitMQ Documentation — exchanges, queues, confirmations, routage et fiabilité.
- PostgreSQL Documentation — transactions, index, JSONB et partitionnement.
- .NET Application Architecture — architecture des applications .NET.
- OpenTelemetry Documentation — instrumentation technique interne, sans confondre télémétrie et audit.
- OWASP Cheat Sheet Series — bonnes pratiques de sécurité et de journalisation.
- OpenAPI Specification — contrats REST.
- AsyncAPI Documentation — documentation des échanges asynchrones.

---

# ANNEXE H — RISQUES TECHNIQUES ET MESURES DE MAÎTRISE

| Risque | Conséquence | Mesure |
|---|---|---|
| Trop de microservices trop tôt | Complexité opérationnelle | Limiter les responsabilités et automatiser le déploiement |
| Perte d'événements | Historique incomplet | Outbox, files durables et reprise |
| Doublons | Historique incohérent | Idempotence et contraintes uniques |
| Mauvais cloisonnement | Fuite entre clients | Isolation tenant/projet |
| Capture excessive | Coûts et données inutiles | Politiques et minimisation |
| Mauvais horodatage | Chronologie trompeuse | Conserver heure d'action et heure de réception |
| Falsification | Perte de confiance | Signatures et checkpoints externes |
| Accumulation des archives | Coût de stockage | Rétention et archivage |
| Contrats incompatibles | Rupture des SDK | Versionnement et tests de contrats |
| Clés compromises | Usurpation de source | Rotation et révocation |

---

# ANNEXE I — LIVRABLES TECHNIQUES À PRODUIRE

| Livrable | Contenu |
|---|---|
| Architecture Design Document | Présent document, actualisé |
| C4 System Context | Relations entre ALP, utilisateurs et applications |
| C4 Container Diagram | Microservices et infrastructures |
| C4 Component Diagrams | Composants internes des services critiques |
| Sequence Diagrams | Flux de collecte, traitement, recherche et intégrité |
| ERD | Modèles de données de chaque service |
| OpenAPI Specifications | Contrats REST |
| AsyncAPI / Event Catalog | Contrats RabbitMQ |
| JSON Schemas | Schémas d'événements |
| Security Design | Menaces, accès, secrets et cryptographie |
| Deployment Design | Environnements et infrastructures |
| ADRs | Décisions techniques |
| Test Strategy | Tests unitaires, intégration, contrats, sécurité et charge |
| SDK Specifications | Interfaces et comportements des SDK |

---

# ANNEXE J — MVP RECOMMANDÉ

La première version exploitable ne doit pas chercher à tout couvrir.

Elle doit comporter :

1. Identity & Access Service.
2. Tenant & Project Service.
3. API Gateway.
4. Ingestion Service.
5. Processing Service.
6. Audit Storage Service.
7. Query & Export Service.
8. RabbitMQ.
9. SDK .NET.
10. Console Web simple.

Integrity Service et Policy Service peuvent être développés progressivement, mais le modèle d'événement et la conception du stockage doivent prévoir dès le départ leur intégration. Les exigences d'intégrité minimales et le masquage des données sensibles ne doivent pas être reportés.

## Critères de validation du MVP

Le MVP sera considéré comme fonctionnel lorsque :

- Une application externe peut s'enregistrer.
- Une clé d'intégration peut être créée et révoquée.
- Un projet peut être créé.
- Le SDK peut transmettre un événement.
- L'API peut valider et accepter l'événement.
- RabbitMQ peut transporter l'événement.
- Le Processing Service peut le normaliser.
- Audit Storage peut le conserver.
- Un utilisateur autorisé peut le rechercher.
- Un événement peut être consulté avec son origine et ses métadonnées.
- Les doublons sont correctement gérés.
- Les événements sensibles sont filtrés ou masqués.
- Les pannes de traitement peuvent être reprises sans duplication logique.

---

*Fin de l'Architecture Design Document — ALP v1.0*

