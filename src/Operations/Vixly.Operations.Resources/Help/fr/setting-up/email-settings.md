---
slug: email-settings
title: Paramètres du courriel
summary: Envoyez les courriels à vos clients depuis votre propre adresse, par votre propre serveur de courriel.
section: setting-up
order: 192
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/email]
related: [pickup-settings, delivery-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Mail/EmailSettingsPage.razor
updated: 2026-12-03
review: needs-review
---

Les paramètres du courriel permettent à {brandName} d’envoyer ses courriels aux clients depuis sa propre adresse, par exemple avis@votreentreprise.com, par son propre serveur de courriel. Sans eux, les courriels partent de l’adresse d’envoi par défaut. Les courriels de connexion du personnel utilisent toujours l’adresse par défaut, pour que votre équipe puisse se connecter si votre serveur tombe en panne.

## Étapes
1. Ouvrez **Courriel**. Dans **Expéditeur**, indiquez dans **Envoyer depuis** une adresse de votre propre domaine et, si vous le souhaitez, **Nom de l’expéditeur** et **Les réponses vont à**.
2. Dans **Serveur de courriel**, indiquez **Serveur**, **Port**, **Nom d’utilisateur** et **Mot de passe** fournis par votre hébergeur, et cochez **Utiliser une connexion sécurisée (TLS)**. Le port 587 est le plus courant ; le port 465 n’est pas pris en charge.
3. Choisissez **Enregistrer**. Vous confirmez avec un code récent. Vos courriels partent encore de l’adresse par défaut.
4. Choisissez **Envoyer un courriel de test**. Le test arrive dans votre propre courriel. S’il réussit, vos courriels aux clients partent de votre adresse.

## Et ensuite
La page montre les enregistrements d’envoi de votre domaine (SPF et DMARC). S’ils manquent, demandez à l’hébergeur de votre domaine de les ajouter, sinon vos courriels risquent d’arriver dans les indésirables. Microsoft 365 et Gmail demandent un mot de passe d’application au lieu de votre mot de passe habituel.

## Si votre serveur tombe en panne
Vos courriels attendent ; rien ne part d’une autre adresse. Les administrateurs reçoivent un courriel et voient un avis sur chaque page. Les courriels en attente sont réessayés toutes les 15 minutes et partent dans l’ordre dès que le serveur fonctionne. Les courriels dont le lien ou le code a expiré, et tout courriel de plus de 7 jours, ne partent pas et sont listés dans **Courriels non envoyés**. Pendant ce temps, les clients ne reçoivent ni les courriels d’inscription ni ceux de mot de passe : réparez vite le serveur, puis choisissez **Envoyer un courriel de test**.

## Ne plus utiliser votre serveur
Choisissez **Ne plus utiliser mon serveur** : les courriels repartent de l’adresse par défaut, y compris ceux en attente. Vos paramètres sont gardés pour plus tard.
