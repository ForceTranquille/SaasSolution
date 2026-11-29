<div align="center">

# ☁️ SaasSolution

**Socle d'API SaaS multi-locataire en ASP.NET Core (.NET 10)**: isolation des données par locataire, abonnements Stripe pilotés par webhooks, JWT avec jetons de rafraîchissement et rôles, en **Clean Architecture**.

[![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com)
[![C#](https://img.shields.io/badge/C%23-14-239120?logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![EF Core](https://img.shields.io/badge/EF_Core-10-512BD4)](https://learn.microsoft.com/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![Stripe](https://img.shields.io/badge/Stripe-Billing-635BFF?logo=stripe&logoColor=white)](https://stripe.com/docs/billing)
[![JWT](https://img.shields.io/badge/Auth-JWT-000000?logo=jsonwebtokens)](https://jwt.io)
[![Statut](https://img.shields.io/badge/statut-en_d%C3%A9veloppement-f2b45a)](#feuille-de-route)

</div>

---

## Sommaire

- [Le problème](#le-problème)
- [Fonctionnalités](#fonctionnalités)
- [Architecture](#architecture)
- [Multi-location : comment les données restent isolées](#multi-location--comment-les-données-restent-isolées)
- [Facturation Stripe pilotée par webhooks](#facturation-stripe-pilotée-par-webhooks)
- [Authentification et rôles](#authentification-et-rôles)
- [Démarrage](#démarrage)
- [Points d'entrée](#points-dentrée)
- [Feuille de route](#feuille-de-route)

## Le problème

Une application SaaS sert plusieurs entreprises clientes (les **locataires**, ou *tenants*) avec une seule base de code et une seule base de données. Trois exigences en découlent :

1. un locataire ne doit **jamais** voir les données d'un autre ;
2. l'accès aux fonctionnalités dépend d'un **abonnement payé**, dont l'état réel vit chez le fournisseur de paiement ;
3. les utilisateurs ont des **rôles** différents : administrateur de la plateforme, administrateur d'un locataire, utilisateur.

SaasSolution est le socle backend qui répond à ces trois exigences.

## Fonctionnalités

| Domaine | Ce que fait l'API |
|---|---|
| **Multi-location** | Identification du locataire à chaque requête, filtres EF Core globaux, `TenantId` posé automatiquement à l'enregistrement |
| **Abonnements** | Session Stripe Checkout en mode abonnement ; statut synchronisé par webhooks (actif, en retard de paiement, annulé, changement de forfait) |
| **Webhooks fiables** | Vérification de la signature Stripe et **idempotence** : chaque événement n'est traité qu'une fois |
| **Authentification** | Jeton d'accès JWT de 15 minutes, jeton de rafraîchissement de 30 jours avec **rotation** et révocation (déconnexion) |
| **Autorisation** | Politiques `SuperAdminOnly` et `TenantAdminOrSuperAdmin` |
| **Administration** | Liste des locataires et attribution manuelle d'un forfait (super-administrateur) |
| **Clients et factures** | Gestion des clients et consultation des factures, toujours limitées au locataire courant |

## Architecture

Quatre projets, avec des dépendances qui vont **vers l'intérieur** : le domaine ne dépend de rien.

```mermaid
flowchart TB
    subgraph API["Saas.Api : présentation"]
        C[Contrôleurs REST] --> MW[Middlewares<br/>Exception · Tenant]
        WH[StripeWebhookController]
    end
    subgraph APP["Saas.Application : cas d'usage"]
        S[AuthService · SubscriptionService<br/>StripeService · CustomerService · InvoiceService]
        I[Interfaces des dépôts]
    end
    subgraph INF["Saas.Infrastructure : données"]
        DB[AppDbContext<br/>filtres par locataire] --> SQL[(SQL Server)]
        R[Dépôts EF Core]
        TP[TenantProvider]
    end
    subgraph DOM["Saas.Domain : cœur"]
        E[Tenant · User · Customer · Invoice<br/>Subscription · RefreshToken]
    end
    STRIPE([Stripe]) -- webhooks signés --> WH
    S -- Checkout --> STRIPE
    C --> S
    WH --> S
    S --> I
    R -. implémente .-> I
    R --> DB
    S --> E
```

```text
Saas.Domain          Entités (BaseEntity : Id Guid + CreatedAt), aucune dépendance externe
Saas.Application     Services métier, DTOs, interfaces des dépôts, génération des JWT
Saas.Infrastructure  AppDbContext, filtres multi-locataires, dépôts, migrations, données de départ
Saas.Api             Contrôleurs, middlewares, JWT, politiques d'autorisation, Swagger
```

## Multi-location : comment les données restent isolées

Le modèle retenu est **une base partagée avec une colonne `TenantId`** : c'est le plus simple à exploiter et le moins coûteux, à condition que le filtrage ne dépende jamais de la discipline du développeur. Il est donc centralisé dans `AppDbContext` :

```csharp
// Lecture : chaque requête sur ces entités est filtrée automatiquement
modelBuilder.Entity<Customer>()
    .HasQueryFilter(c => c.TenantId == _tenantProvider.GetTenantId());

// Écriture : le TenantId est posé sur toute nouvelle entité avant l'enregistrement
public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
{
    ApplyTenant();
    return await base.SaveChangesAsync(ct);
}
```

Un service ou un contrôleur ne peut donc ni oublier le filtre, ni créer une donnée rattachée au mauvais locataire. Le `TenantProvider` est *scoped* : il vit le temps d'une requête HTTP, et le `TenantMiddleware` y dépose le locataire courant, après avoir vérifié qu'il existe.

## Facturation Stripe pilotée par webhooks

L'état d'un abonnement ne se décide pas dans le navigateur : la redirection « succès » peut être fermée, rejouée ou falsifiée. La source de vérité est **l'événement signé envoyé par Stripe**.

```mermaid
sequenceDiagram
    participant U as Admin du locataire
    participant A as SaasSolution API
    participant S as Stripe
    U->>A: POST /api/stripe/checkout (priceId)
    A->>S: Création d'une session Checkout (mode abonnement, TenantId en métadonnée)
    S-->>U: Page de paiement Stripe
    U->>S: Paiement
    S->>A: Webhook checkout.session.completed (signé)
    A->>A: Vérifie la signature, ignore un événement déjà traité
    A->>A: Crée ou active l'abonnement
    S->>A: invoice.paid / invoice.payment_failed / customer.subscription.updated / deleted
    A->>A: Met à jour le statut : actif, en retard, changement de forfait, annulé
```

| Événement Stripe | Effet |
|---|---|
| `checkout.session.completed` | Abonnement créé ou réactivé |
| `invoice.paid` | Statut `active` |
| `invoice.payment_failed` | Statut `past_due`, accès suspendu |
| `customer.subscription.updated` | Forfait mis à jour à partir du prix Stripe |
| `customer.subscription.deleted` | Statut `canceled` |

**Idempotence :** Stripe peut livrer le même événement plusieurs fois. Chaque identifiant d'événement traité est enregistré dans la table `ProcessedEvents` ; un doublon reçoit une réponse `200` sans être retraité.

## Authentification et rôles

- **Jeton d'accès** JWT signé en HMAC-SHA256, valable **15 minutes**, qui porte l'identifiant de l'utilisateur, son `TenantId` et son rôle.
- **Jeton de rafraîchissement** valable **30 jours**, avec **rotation** : à chaque utilisation, l'ancien est révoqué et relié au nouveau (`ReplacedByToken`), ce qui permet de retracer une chaîne de jetons.
- **Déconnexion** par révocation du jeton de rafraîchissement.
- **Politiques d'autorisation** déclarées une fois dans `Program.cs` et appliquées par attribut :

| Rôle | Accès |
|---|---|
| `SuperAdmin` | Administration de la plateforme : tous les locataires, attribution des forfaits |
| `TenantAdmin` | Clients et abonnement de son propre locataire |
| `User` | Accès de base à son locataire |

## Démarrage

**Prérequis :** .NET 10 SDK, SQL Server LocalDB (installé avec Visual Studio), l'outil `dotnet-ef`, un compte Stripe en **mode test** et la [Stripe CLI](https://stripe.com/docs/stripe-cli).

```bash
git clone https://github.com/ForceTranquille/SaasSolution.git
cd SaasSolution

# 1. Secrets hors du code (user-secrets en développement)
dotnet user-secrets init --project Saas.Api
dotnet user-secrets set "Jwt:Key" "une-cle-longue-et-aleatoire-de-32-caracteres-minimum" --project Saas.Api
dotnet user-secrets set "Stripe:SecretKey" "sk_test_..." --project Saas.Api

# 2. Base de données
dotnet ef database update --project Saas.Infrastructure --startup-project Saas.Api

# 3. Relayer les webhooks Stripe vers l'API locale (affiche le secret whsec_...)
stripe listen --forward-to http://localhost:5092/api/stripe/webhook
dotnet user-secrets set "Stripe:WebhookSecret" "whsec_..." --project Saas.Api

# 4. Lancer l'API
dotnet run --project Saas.Api
```

Swagger est disponible sur **http://localhost:5092/swagger**. Deux locataires de démonstration sont créés au premier démarrage (`11111111-…` et `22222222-…`).

> Aucun secret n'est versionné : `appsettings.json` ne contient que des valeurs vides. En production, les secrets passent par des variables d'environnement (`Jwt__Key`, `Stripe__SecretKey`, `Stripe__WebhookSecret`).

## Points d'entrée

| Méthode | Route | Accès |
|---|---|---|
| `POST` | `/api/User/login` (ou `/api/Auth/login`) | Public, renvoie le jeton d'accès et le jeton de rafraîchissement |
| `POST` | `/api/User/refresh` | Public, rotation du jeton de rafraîchissement |
| `POST` | `/api/User/logout` | Révocation du jeton de rafraîchissement |
| `GET` | `/api/User/me` | Locataire et rôle de la requête courante |
| `GET` `POST` | `/api/Customer` | `TenantAdmin` ou `SuperAdmin` |
| `GET` | `/api/Invoice` | Locataire courant |
| `POST` | `/api/stripe/checkout` | `TenantAdmin` ou `SuperAdmin`, renvoie l'URL de paiement |
| `POST` | `/api/stripe/webhook` | Stripe uniquement (signature vérifiée) |
| `GET` | `/api/admin/tenants` | `SuperAdmin` |
| `POST` | `/api/admin/tenants/{id}/subscription` | `SuperAdmin` |

## Feuille de route

Le socle est en place ; voici les prochaines étapes, par ordre de priorité.

**Sécurité**
- [ ] Hachage des mots de passe avec `PasswordHasher` d'ASP.NET Core Identity
- [ ] Locataire déduit **uniquement** de la revendication `TenantId` du JWT pour un utilisateur connecté, l'en-tête `X-Tenant-Id` étant réservé au super-administrateur
- [ ] `[Authorize]` sur les factures et sur `/api/User/me`, et refus de démarrer si `Jwt:Key` est absente
- [ ] CORS limité aux origines du frontend
- [ ] Réponses d'erreur au format `ProblemDetails`, sans détail interne

**Fonctionnel**
- [ ] Table et migration `RefreshTokens`, inscription d'un locataire et de son administrateur
- [ ] Rattacher l'abonnement au locataire à partir de la métadonnée `TenantId` de la session Checkout
- [ ] Bloquer les fonctionnalités payantes quand l'abonnement est `past_due` ou `canceled`

**Qualité**
- [ ] Tests unitaires de l'isolation par locataire et du traitement des webhooks
- [ ] Tests d'intégration avec `WebApplicationFactory`
- [ ] Pipeline CI GitHub Actions et Dockerfile
- [ ] Frontend Angular d'administration

## Auteur

**Rabi Marhoum**, développeur Full Stack .NET / Angular, Lanaudière (Québec)
[Portfolio](https://forcetranquille.github.io) · [LinkedIn](https://www.linkedin.com/in/rabimarhoum/) · [rabi.marhoum@outlook.com](mailto:rabi.marhoum@outlook.com) · [GitHub](https://github.com/ForceTranquille)
