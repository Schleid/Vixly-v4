---
slug: data-requests
title: Répondre à une demande sur les données
summary: Enregistrez la demande d’un client sur ses données personnelles, exportez-les, anonymisez-les et gardez un dossier daté.
section: team-and-company
order: 300
permissions: [ops.legal.view, ops.data_requests.handle]
conditions: []
routes: [/staff/legal/requests, /staff/legal/requests/{requestId:guid}]
related: [legal-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Legal/DataRequestsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Legal/DataRequestPage.razor
  - src/Operations/Vixly.Operations.Infrastructure/Legal/OperationsPersonData.cs
updated: 2026-12-03
review: needs-review
---

Les clients peuvent demander à {brandName} de voir, corriger ou supprimer les données personnelles qu’elle détient sur eux, ou de s’opposer à un usage. {brandName} répond en tant qu’entreprise responsable de ces données. Ouvrez **Demandes sur les données** dans le chapitre Juridique pour enregistrer chaque demande, agir et garder la preuve de ce qui a été fait et quand.

## Étapes
1. Dans **Enregistrer une demande**, saisissez le code, le courriel ou le téléphone du client dans **Code, courriel ou téléphone du client**, choisissez **Ce qui est demandé**, la date **Reçue** et décrivez la demande, puis sélectionnez **Enregistrer la demande**. Le délai suit la durée fixée dans **Réglages juridiques**.
2. Pour envoyer au client ses données, ouvrez la demande et sélectionnez **Exporter les données de cette personne**. Vous confirmez avec votre code et un ZIP de fichiers CSV se télécharge : son compte, ses envois, factures, paiements, tickets, réclamations, acceptations de conditions et plus. Les photos et signatures ne sont pas incluses.
3. Pour supprimer ses données, cochez **Je comprends que c’est irréversible.** et sélectionnez **Anonymiser cette personne**. Les noms, le courriel, le téléphone et l’adresse sont remplacés, les connexions et l’historique de textos sont supprimés et le compte est fermé. Les numéros d’envoi et de facture, les montants, les dates, les taxes, les paiements et les acceptations restent, car la loi les exige.
4. L’anonymisation est refusée tant que le client a un envoi en cours, de l’argent dû ou une réclamation ouverte ; la page indique lequel. Réglez-les d’abord.
5. Utilisez **Ajouter au dossier** pour les notes, et marquez la demande **Répondue** ou **Close** une fois terminée.

## Bon à savoir
Les lignes s’ajoutent et ne se modifient jamais. Une demande est **En retard** quand son délai est passé et qu’elle est encore ouverte. Exporter et anonymiser demandent le droit de répondre aux demandes sur les données ; le rôle Juridique et conformité l’a.
