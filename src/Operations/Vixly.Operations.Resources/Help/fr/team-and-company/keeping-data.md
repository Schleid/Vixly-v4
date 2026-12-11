---
slug: keeping-data
title: Conservation des données : durée pour chaque type
summary: Fixez la durée de conservation des comptes fermés, photos et signatures, conversations et textos, et suivez le nettoyage de chaque nuit.
section: team-and-company
order: 302
permissions: [ops.legal.view]
conditions: []
routes: [/staff/legal/retention]
related: [data-requests, legal-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Legal/RetentionPage.razor
  - src/Operations/Vixly.Operations.Application/Legal/OperationsRetentionCleanup.cs
updated: 2026-12-03
review: ok
---

Sous **Conservation des données** dans le chapitre juridique, vous choisissez combien de temps {brandName} conserve quatre types de données personnelles. Un type laissé vide est conservé jusqu’à votre décision. Votre juriste confirme les durées pour les pays de vos clients et pour les registres fiscaux et de transport à garder.

## Ce que chaque durée supprime
- **Comptes clients fermés** : le compte est anonymisé comme pour une demande sur les données, à compter du jour de sa fermeture. Les noms, le courriel, le téléphone et l’adresse sont remplacés ; les envois, factures, paiements et acceptations de conditions restent. Un compte avec un envoi en route, un montant dû ou une réclamation ouverte attend que cela se termine ; le nettoyage le compte **En attente**.
- **Photos de colis et de livraison, signatures** : les photos des colis, ainsi que la photo et la signature prises à la porte ou au comptoir, sont supprimées. Le colis et le registre de livraison restent.
- **Conversations des tickets et réclamations** : les messages des tickets résolus et des réclamations fermées sont effacés, à compter de leur fin. Le ticket ou la réclamation, ses étapes et ses montants restent.
- **Historique des textos** : l’historique des textos et messages WhatsApp envoyés aux clients est supprimé.

Les positions des chauffeurs sont toujours conservées sept jours, puis supprimées ; cette durée est fixe.

Un nouvel avis de confidentialité commencé à partir du texte de départ dans **Conditions et confidentialité** reprend ces durées, ainsi que le délai de réponse des réglages juridiques. Un type laissé vide reste un point à compléter avant publication.

## Étapes
1. Ouvrez **Conservation des données** et saisissez un nombre de mois pour chaque type à nettoyer, de 1 à 120. Laissez un type vide pour le conserver.
2. Sélectionnez **Enregistrer** et confirmez avec votre code.
3. Quand une durée est nouvelle ou plus courte, la page montre d’abord combien d’enregistrements elle supprimerait aujourd’hui. Rien n’est encore supprimé. Sélectionnez **Enregistrer et supprimer la nuit** pour confirmer.
4. Chaque nuit, le nettoyage applique les durées, par lots. **Derniers nettoyages** liste chaque passage avec ce qu’il a supprimé.

Seul le personnel ayant le droit de gestion juridique peut changer les durées ; le droit de consultation juridique montre la page en lecture seule. Chaque changement et chaque passage sont enregistrés dans l’audit.
