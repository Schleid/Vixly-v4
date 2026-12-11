---
slug: data-requests
title: Traiter les demandes sur les données
summary: Enregistrez une demande sur des données personnelles, transmettez-la à l’entreprise concernée et gardez un dossier daté jusqu’à sa clôture.
section: legal
order: 50
permissions: [platform.compliance.view]
conditions: []
routes: [/legal/requests, /legal/requests/{RequestId:guid}, /legal/settings]
related: [service-providers, incidents]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Compliance/DataRequestsView.razor
  - src/Platform/Vixly.Platform.Web/Features/Compliance/DataRequestView.razor
  - src/Platform/Vixly.Platform.Web/Features/Compliance/ComplianceSettingsView.razor
updated: 2026-12-03
review: needs-review
---

Des personnes écrivent parfois à TechCrafters au sujet de leurs données personnelles : pour les voir, les corriger, les supprimer ou s’opposer à un usage. Ouvrez **Juridique et conformité**, puis **Demandes sur les données**, pour enregistrer chacune et la suivre jusqu’au bout. Le menu affiche le nombre de demandes en retard.

Deux cas existent. Une demande sur les données d’une entreprise appartient à cette entreprise, qui décide en tant que responsable ; TechCrafters la lui transmet selon l’accord de traitement des données. Une demande sur les données de TechCrafters, comme un contact du personnel ou un prospect, reçoit la réponse de TechCrafters selon sa politique de confidentialité.

## Étapes
1. Dans **Enregistrer une demande**, indiquez la date **Reçue**, le **Demandeur**, comment le joindre, comment la demande est arrivée et ce qui est demandé.
2. Pour les données d’une entreprise, saisissez son code ; laissez vide pour les données de TechCrafters. Décrivez la demande, puis sélectionnez **Enregistrer une demande**. Le délai suit la durée réglée dans **Délais légaux**.
3. Sur la page de la demande, utilisez **Ajouter au dossier**. Choisissez **Transmise à l’entreprise** pour envoyer la demande par courriel au propriétaire, **Répondue** quand la personne a sa réponse, ou **Close** quand il ne reste rien. Une demande close peut être rouverte.
4. Joignez un fichier si utile, comme la lettre reçue ou la réponse envoyée.

## Bon à savoir
Les lignes s’ajoutent et ne se modifient jamais : le dossier montre qui a fait quoi et quand. Une demande est **En retard** quand son délai est passé sans réponse ni clôture. Les délais sont des propositions jusqu’à leur confirmation par l’avocat de TechCrafters dans **Délais légaux**.
