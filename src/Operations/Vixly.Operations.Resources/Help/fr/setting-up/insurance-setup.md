---
slug: insurance-setup
title: Produits et documents d’assurance
summary: La page d’assurance rassemble les polices, rattachements et textes de responsabilité utilisés par votre entreprise.
section: setting-up
order: 120
permissions: [ops.insurance.view]
conditions: []
routes: [/staff/insurance/]
related: [price-lists, invoice-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Insurance/InsurancePage.razor
  - src/Operations/Vixly.Operations.Web/Components/Insurance/PolicyPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Insurance/PolicyDeclarationsPanel.razor
  - src/Operations/Vixly.Operations.Web/Components/Charges/InsuranceProductsPanel.razor
updated: 2026-11-08
review: needs-review
---

La page d’assurance rassemble les polices, rattachements et textes de responsabilité utilisés par {brandName}. Les produits proposés aux clients et leurs primes se configurent dans les prix. Vérifiez les deux espaces avant de présenter une offre : une police enregistrée n’est pas un produit tarifé.

## Étapes
1. Ouvrez **Assurance** et consultez **Les polices de l’entreprise**. Ouvrez une police pour lire ses détails et documents.
2. Si les commandes existent, utilisez **Ajouter une police** pour enregistrer une police et ses informations.
3. Consultez **Couverture vendue aux clients** et la police choisie dans **S’appuie sur**. Enregistrez uniquement lorsque la page le permet.
4. Vérifiez **Le personnel peut changer l’assurance d’un envoi ouvert, quand le client accepte les conditions** et les textes de responsabilité par mode.
5. Utilisez **Ouvrir les prix** pour consulter les produits et primes dans les prix si cette tâche est disponible.

## Et ensuite
Vérifiez ensemble les dates des polices, rattachements et textes clients. Enregistrer des documents ne vend pas d’assurance et n’ajoute pas une prime à une expédition. Maintenez des informations exactes et consultez le produit réellement sélectionné pour vérifier le résultat d’assurance de l’expédition du client.

## Déclarations à l’assureur
Une police pour les envois des clients qui demande des déclarations mensuelles ou trimestrielles affiche **Déclarations à l’assureur** sur sa page. Une fois la période terminée, préparez sa déclaration : elle liste chaque envoi assuré enregistré sous la police et pas encore déclaré, avec son certificat, son trajet, sa valeur déclarée et sa prime, jamais le client. Téléchargez-la en PDF ou en CSV, envoyez-la à l’assureur, puis choisissez **Marquer comme envoyée**. Un envoi déclaré en retard va sur la déclaration suivante.

## Exemple concret
Lisez police et déclarations avant d’affecter un produit client. Faites correspondre conditions, prime, admissibilité et document à la police réelle. Vérifiez service, date et présentation client avant vente.

## Si l’action suivante est indisponible
Le nom ne prouve pas la couverture. Documents, police, affectation et choix client sont distincts. Un sinistre se juge sur couverture enregistrée et preuves ; activer une option ne garantit pas tout remboursement.

## Sur cet écran
1. Les polices de l’entreprise; 2. Couverture vendue aux clients; 3. Quand le client n’assure pas.

[![Produits et documents d’assurance](/help/media/operations-v2/fr-insurance-setup.png)](/help/media/operations-v2/fr-insurance-setup.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
