---
slug: company-shipments
title: Envois de l’entreprise
summary: Un envoi que l’entreprise fait pour elle-même est tarifé, puis soldé en usage interne par quelqu’un d’autre.
section: at-the-counter
order: 40
permissions: [ops.company_shipments.send, ops.company_shipments.approve]
conditions: []
routes: []
related: []
sources:
  - src/Operations/Vixly.Operations.Web/Components/Counter/CounterPage.razor
  - src/Operations/Vixly.Operations.Application/UseCases/Counter/FindOperationsCounterCustomers/FindOperationsCounterCustomersUseCase.cs
  - src/Operations/Vixly.Operations.Web/Components/Counter/CounterShipmentPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Invoices/CreditRequestsPage.razor
updated: 2026-11-08
review: needs-review
---

Un envoi de l’entreprise est un envoi que {brandName} fait pour elle-même, par exemple du matériel pour un hub. Il part du compte de l’entreprise, jamais de celui d’une personne, et personne n’est facturé. Il est tarifé comme tout envoi, car la douane et la facture commerciale demandent des valeurs réelles, puis soldé en totalité en usage interne. Quelqu’un d’autre, qui approuve l’usage interne pour toute l’entreprise, décide.

## Étapes
1. Dans **Dépôt client**, tapez le numéro de téléphone de l’entreprise, celui de **Entreprise** → **Profil**, et choisissez **Chercher**. Le compte de l’entreprise s’ouvre, marqué **Envoi de l’entreprise**. Seules les personnes qui peuvent faire des envois de l’entreprise le trouvent ainsi ; pour les autres, le numéro trouve les clients comme d’habitude.
2. Créez l’envoi comme d’habitude : destination, destinataire (la personne qui le reçoit), service, puis pesez et mesurez chaque colis.
3. Quand l’envoi est finalisé, écrivez le motif sous **Usage interne** et choisissez **Demander l’usage interne**.
4. L’approbateur ouvre **Avoirs à approuver** et l’approuve ou le refuse. Personne n’approuve un envoi de l’entreprise qu’il a créé ou demandé.

## Et ensuite
Si le téléphone de l’entreprise change, le nouveau numéro fonctionne dès que quelqu’un ouvre **Entreprise** → **Profil**.

Tant qu’il n’est pas approuvé, l’envoi attend comme un envoi impayé et ne peut pas être groupé. Une fois approuvé, rien n’est dû : il reçoit son numéro de suivi et circule comme un envoi payé. Les envois de l’entreprise sont exclus des ventes et listés dans le rapport **Envois de l’entreprise**, avec leur coût transporteur, et ils comptent dans les envois du forfait chaque mois.

## Exemple concret
Utilisez le compte client propre à l’entreprise pour ses biens. Saisissez et chiffrez les cartons puis soumettez l’usage entreprise à l’autre décideur. Vérifiez son approbation avant de considérer l’envoi autorisé à ce titre.

## Si l’action suivante est indisponible
L’usage entreprise n’est pas un envoi client à zéro ni un contournement d’inspection. Envoi et approbation sont distincts. Une attente n’est pas autorisation de départ ; le compte personnel d’un employé ne crée pas ce type d’envoi.

## Sur cet écran
1. Poids (lb); 2. Contenu; 3. Valeur (USD).

[![Envois de l’entreprise](/help/media/operations-v2/fr-company-shipments.png)](/help/media/operations-v2/fr-company-shipments.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
