---
slug: customer-accounts
title: Suspendre, réactiver, fermer ou bannir un client
summary: Quand un client ne respecte pas vos conditions ou veut partir : ce que fait chaque action, qui peut la faire, et ce que le client apprend.
section: setting-up
order: 109
permissions: [ops.customers.manage, ops.customer_terms.manage]
conditions: []
routes: [/staff/settings/terms, /staff/settings/terms/acceptances]
related: [plan-modules]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Customers/CustomerStatusPanel.razor
  - src/Operations/Vixly.Operations.Domain/Customers/OperationsCustomer.cs
  - src/Operations/Vixly.Operations.Web/Components/Settings/CustomerTermsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Settings/CustomerTermsAcceptancesPage.razor
  - src/Operations/Vixly.Operations.Domain/CustomerTerms/OperationsCustomerTermsDocument.cs
updated: 2026-11-25
review: needs-review
---

Ouvrez le client depuis **Clients**. En bas de la page, choisissez le changement et donnez une raison. La raison reste dans l'historique du client ; le client reçoit un e-mail de {brandName} sans elle.

## Les actions
- **Suspendre** : le client ne peut ni se connecter ni envoyer de nouveaux colis. Vous pouvez choisir **Réactiver automatiquement le (facultatif)** : le compte redevient actif tout seul ce jour-là. Suspendez de nouveau pour changer le jour.
- **Réactiver** : met fin à une suspension, ou rouvre un compte fermé.
- **Fermer le compte** : pour un client qui part ou demande la fermeture. Il peut être rouvert plus tard.
- **Bannir (non-respect des conditions, définitif)** : le compte ne peut jamais être rouvert, et l'e-mail et le téléphone du client ne peuvent pas ouvrir un nouveau compte chez vous.

Seuls le propriétaire et les administrateurs peuvent bannir un client ou rouvrir un compte fermé. Ceux qui gèrent les clients peuvent suspendre, réactiver et fermer.

## Vos conditions et votre avis de confidentialité
Rédigez-les sous **Conditions et confidentialité**. Choisissez **Nouvelle version**, un nom de version et **Partir de** : **Le texte de départ** est un modèle simple rempli avec les informations de votre entreprise. C’est un point de départ, pas un conseil juridique : faites-le relire par votre avocat. Remplacez chaque point marqué [[ … ]], rédigez au moins l’anglais, puis choisissez **Publier**. Décochez **Les clients doivent accepter cette version** pour un petit changement. Les clients acceptent à l’inscription, et les nouvelles conditions passent en premier à leur prochaine connexion ; **Prévenir mes clients actifs par e-mail à sa prise d’effet** les prévient aussi par e-mail. L’onglet **Acceptations** liste chaque client qui a accepté : quand, comment, l’adresse IP et le navigateur. Filtrez par **Version** (ou **Toutes les versions**), cherchez un client, et choisissez **Exporter en CSV** pour télécharger ce qui est affiché ; chaque export est noté dans l’historique d’activité. Cliquez sur une version dans la liste pour lire le texte exact que le client a accepté. Les clients acceptent sur le portail uniquement ; leur profil montre la version acceptée, avec un lien pour la lire. Une fois publiée, une version ne change plus, et votre site l’affiche avec un lien en bas de page. Seul le personnel autorisé à rédiger les conditions voit cette page : par défaut, le propriétaire et les administrateurs. Elle va avec le portail client : un forfait sans portail n’a pas **Conditions et confidentialité**.

## Ce qui arrive au travail en cours
Les colis déjà reçus et les envois déjà payés continuent et peuvent toujours être retirés. Un client qui n'est pas actif ne peut pas être facturé sur compte : il paie avant que ses marchandises soient remises.

## Bon à savoir
- La page du client liste aussi ses derniers envois, avec l'état de chacun.
- Les comptes de crédit s'ouvrent et se modifient depuis **Crédit**, pas depuis la page du client.

## Exemple concret
Pour interrompre temporairement un client, ouvrez son état, choisissez l’action adaptée et un motif factuel. Vérifiez le message avant confirmation. Pour restaurer, utilisez la réactivation et vérifiez l’état, sans réinscrire la personne.

## Si l’action suivante est indisponible
Suspension, fermeture et bannissement diffèrent. Ne choisissez pas le plus fort par défaut. Envois et obligations restent ; changer d’état ne rembourse, ne règle ni n’élimine les biens. N’utilisez pas un autre compte.

## Sur cet écran
1. Nouveau statut Fermer le compte Bannir (non-respect des conditions, définitif); 2. Motif; 3. Changer le statut.

[![Suspendre, réactiver, fermer ou bannir un client](/help/media/operations-v2/fr-customer-accounts.png)](/help/media/operations-v2/fr-customer-accounts.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
