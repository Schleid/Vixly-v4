---
slug: company-profile
title: Consulter les coordonnées de votre entreprise
summary: La page entreprise contient profil et contacts de votre entreprise.
section: team-and-company
order: 60
permissions: [ops.company.view]
conditions: []
routes: [/staff/company, /staff/company/export]
related: [workspace-at-a-glance]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/CompanyPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsCompanyEndpoints.cs
  - src/Operations/Vixly.Operations.Web/Components/Settings/DataExportPage.razor
  - src/Operations/Vixly.Operations.Web/Endpoints/OperationsDataExportEndpoints.cs
updated: 2026-11-26
review: needs-review
---

La page entreprise contient profil et contacts de {brandName}. Le nom légal suit un parcours distinct des coordonnées ordinaires.

## Étapes
1. Ouvrez **Entreprise** et vérifiez noms légal et commercial.
2. Examinez adresse, contacts, courriel, téléphone, langue et fuseau horaire.
3. Si la modification est proposée, corrigez le profil puis **Enregistrer**. Vérifiez l’enregistrement.
4. Pour le nom légal, utilisez le formulaire proposé avec nouveau nom, motif et preuve puis **Envoyer la demande**.
5. Vérifiez ensuite l’état de la demande. L’envoi ne signifie pas approbation.
6. Utilisez **Retirer la demande** seulement pour une demande en attente proposée qui doit être retirée.

## Ce qui se passe ensuite
Le profil ordinaire peut être enregistré directement ; le nom légal attend examen. Ces coordonnées sont distinctes du nom affiché et de l’identité visuelle publiés sur le site.

## Exemple concret
Pour adresse ou nom commercial, utilisez les champs proposés et vérifiez l’enregistrement. Pour nom légal, indiquez nouveau nom, motif et justificatif dans la demande distincte. Suivez son état au lieu de supposer le changement immédiat après envoi.

## Si l’action suivante est indisponible
Langue et fuseau affectent présentation et dates : vérifiez-les volontairement. Identité légale et nom public du site sont différents. Une demande en attente peut exiger examen ou retrait ; renvoyer la même preuve ne constitue pas une approbation.

## Exporter les données de l’entreprise
Le propriétaire peut télécharger toutes les données de l’entreprise. Ouvrez **Exporter vos données** sur la page de l’entreprise et utilisez **Préparer l’export**. Le fichier est préparé en arrière-plan et un courriel indique quand il est prêt ; utilisez alors **Télécharger l’export**. Le code de l’authentificateur est redemandé pour lancer et pour télécharger. Le ZIP contient un fichier CSV par table et un README qui les explique ; mots de passe, clés et fichiers envoyés ne sont pas inclus. Le fichier est supprimé après 7 jours. Les autres membres du personnel ne voient pas cet onglet.

## Sur cet écran
1. Nom commercial; 2. E-mail; 3. Téléphone (format international, +…).

[![Consulter les coordonnées de votre entreprise](/help/media/operations-v2/fr-company-profile.png)](/help/media/operations-v2/fr-company-profile.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
