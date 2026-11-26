---
slug: text-messages
title: Vérifier les notifications SMS et WhatsApp
summary: Les notifications utilisent le compte connecté pour votre entreprise.
section: website-and-integrations
order: 30
permissions: [ops.settings.view]
conditions: [text_messages]
routes: [/staff/settings/messages/]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Texts/TextSettingsPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsTextEndpoints.cs
updated: 2026-11-11
review: needs-review
---

Les notifications utilisent le compte connecté pour {brandName}. Les clients choisissent un canal disponible et consentent dans leur portail.

## Étapes
1. Ouvrez les messages dans la partie Paramètres du menu.
2. Vérifiez la connexion du fournisseur et les expéditeurs SMS et WhatsApp configurés.
3. Examinez la liste des événements sélectionnés pour envoi par texte.
4. Pour WhatsApp, comparez le modèle approuvé de chaque avis. Un événement sélectionné sans configuration requise ne prouve pas l’envoi.
5. Examinez messages récents, canal et résultat fournisseur. Utilisez la destination masquée pour retrouver le bon cas.
6. Si la modification est proposée, gardez les identifiants privés et vérifiez expéditeurs et modèles avant enregistrement. Ne copiez pas de secrets dans tickets ou captures.

## Ce qui se passe ensuite
Une tentative enregistrée ne signifie pas livraison. Consentement, canal choisi, réglages et résultat fournisseur déterminent l’issue réelle.

## Exemple concret
Vérifiez fournisseur connecté et expéditeurs SMS/WhatsApp. Comparez chaque avis activé à son événement et son modèle WhatsApp approuvé. Pour un avis manquant, examinez résultat récent, canal choisi et consentement client, sans supposer tous les canaux pour chacun.

## Si l’action suivante est indisponible
Une tentative peut échouer chez le fournisseur. Absence de consentement ou canal diffère d’un échec de livraison. Connexion, activation d’événement et modèle sont trois étapes. Gardez les identifiants hors réponses, captures et dossiers clients.

## Sur cet écran
1. SMS depuis (numéro ou MG…); 2. WhatsApp depuis (numéro); 3. Enregistrer le compte.

[![Vérifier les notifications SMS et WhatsApp](/help/media/operations-v2/fr-text-messages.png)](/help/media/operations-v2/fr-text-messages.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
