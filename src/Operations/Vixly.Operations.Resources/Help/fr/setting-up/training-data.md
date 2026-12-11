---
slug: training-data
title: Données de formation
summary: Chargez quatre semaines de travail d’entraînement dans une entreprise de formation, et réinitialisez-la après chaque formation.
section: setting-up
order: 230
permissions: [ops.settings.edit]
conditions: [training_data]
routes: [/staff/settings/training-data]
related: [company-settings, setup-checklist]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/TrainingDataPage.razor
  - src/Operations/Vixly.Operations.Web/Hosting/Training/OperationsTrainingStory.cs
updated: 2026-12-10
review: needs-review
---

Les données de formation remplissent une entreprise de formation de {brandName} avec quatre semaines de travail d’entraînement, pour que chaque stagiaire ait de quoi s’exercer à son poste. Elles ne sont proposées que sur le site de test, pour une entreprise prévue pour la formation, à ses administrateurs.

## Étapes
1. Invitez chaque stagiaire comme d’habitude et donnez-lui le rôle du poste qu’il occupera.
2. Ouvrez **Données de formation** et choisissez **Charger les données de formation**. Cela prend quelques minutes ; une barre montre l’avancement et le temps restant environ. Gardez la page ouverte jusqu’à la fin : vous restez connecté pendant ce temps.
3. Notez les **Connexions au portail client** : trois clients fictifs avec lesquels les stagiaires se connectent au portail client. Elles ne s’affichent qu’une seule fois.
4. À la fin de la formation, tapez l’adresse de l’entreprise sous **Adresse de l’entreprise** et choisissez **Réinitialiser les données de formation**. Le travail des stagiaires est retiré et les quatre semaines sont rechargées, avec de nouveaux mots de passe pour le portail.

## Et ensuite
Chaque domaine a des données : des clients au comptoir, des factures à payer et des paiements à vérifier, des colis attendus au quai et un retenu à l’inspection, des groupages, un vol en route et un autre qui vient d’arriver au hub, des colis à acheminer, des retraits, une tournée de livraison, des avoirs et un envoi de l’entreprise en attente d’approbation, des tickets, des factures fournisseurs et des rapports. Il y a aussi des tournées de ramassage à domicile, des tournées de livraison avec le trajet du chauffeur, des événements sur les envois, les conditions et avis publiés par l’entreprise, et des demandes sur les données. Chaque stagiaire doit lire une fois l’avis au personnel, à sa première page. Les personnes et les entreprises sont fictives et leurs courriels se terminent par .invalid, donc rien n’est jamais envoyé. La fiche du formateur liste le téléphone de chaque client fictif et ce qu’on peut pratiquer avec lui. Une réinitialisation garde les comptes du personnel, les rôles, la marque, le site, les succursales et les entrepôts.

## Exemple concret
Utilisez seulement l’entreprise de formation prévue. Charger et réinitialiser sont différents. Avant réinitialisation, lisez confirmation et identifiant ; cela remplace le travail de formation, pas adapté aux opérations réelles. Utilisez les connexions pour leurs rôles d’exercice.

## Si l’action suivante est indisponible
Si la page liste des modules absents du forfait de l’entreprise, ajoutez-les d’abord au forfait : la formation utilise tous les domaines et ne démarre pas sans eux. Ne réinitialisez jamais une entreprise réelle pour une capture. En cas d’arrêt partiel, lisez étape et résultat avant reprise. Charger n’apprend pas les tâches : réception, inspection, caisse et destination restent à pratiquer.

## Sur cet écran
1. Charger les données de formation.

[![Données de formation](/help/media/operations-v2/fr-training-data.png)](/help/media/operations-v2/fr-training-data.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
