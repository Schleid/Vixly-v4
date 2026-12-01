---
slug: close-a-company
title: Désactiver une entreprise
summary: Désactiver une entreprise après examen de son compte et de son état actuel.
section: companies
order: 43
permissions: [platform.tenants.deactivate]
conditions: []
routes: [/company-data/settings]
related: [company-page]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Tenants/TenantLifecycle.razor
  - src/Platform/Vixly.Platform.Web/Features/Tenants/TenantMoves.cs
  - src/Platform/Vixly.Platform.Web/Features/Tenants/TenantLifecyclePresenter.cs
  - src/Platform/Vixly.Platform.Web/Features/Tenants/TenantDataExport.razor
  - src/Platform/Vixly.Platform.Web/Features/CompanyData/CompanyDataSettingsForm.razor
  - src/Platform/Vixly.Platform.Web/Features/Tenants/TenantDataDeletion.razor
  - src/Platform/Vixly.Platform.Web/Features/Tenants/TenantSummary.razor
updated: 2026-11-27
review: needs-review
---

Désactivez une entreprise lorsque son compte Vixly ne doit plus rester actif. Cette action concerne les entreprises en brouillon, en attente, actives ou suspendues. Elle se distingue d’un bannissement définitif.

## Étapes
1. Ouvrez la bonne entreprise et consultez **Vue d'ensemble**. Comparez son identité et son état actuel avec la demande traitée.
2. Repérez **Accès et statut** et choisissez **Désactiver**. Le panneau propose uniquement les changements disponibles depuis l’état actuel.
3. Renseignez **Motif**. Rédigez une explication factuelle adaptée à l’historique interne du compte.
4. Choisissez **Désactiver** dans le formulaire de confirmation. Confirmez votre identité si cela est demandé, puis attendez le résultat avant de quitter la page.

## Et ensuite
L’entreprise devient désactivée et le changement reste dans son historique. Ne présentez pas cette action comme une suppression des données. Une réactivation ultérieure constitue une décision distincte avec sa propre confirmation.

Si l’action est indisponible, rechargez la fiche et vérifiez son état actuel. Utilisez **Annuler** pour quitter une confirmation inachevée sans appliquer le changement.

## Les données de l’entreprise après sa fermeture
Dans les 30 jours suivant la fin du compte, l’entreprise peut demander toutes ses données. Sur la page de l’entreprise, **Export des données** montre les demandes ; choisissez **Préparer un export des données**. Operations prépare le fichier et envoie un lien de téléchargement au propriétaire enregistré ; le lien fonctionne 7 jours. La section indique ensuite à qui le lien a été envoyé et jusqu’à quand, ou pourquoi l’export a échoué. Vous ne voyez jamais les données ni le lien. Un seul export à la fois.

Les jours pour demander et la règle de paiement se trouvent sous **Données des entreprises** (personnel autorisé à gérer les données des entreprises uniquement). Avec **Appliquer la règle de paiement aux exports et à la suppression**, une entreprise qui doit de l’argent n’obtient pas d’export : **Préparer un export des données** indique le montant dû, et les jours pour demander comptent alors à partir du jour où le compte est réglé. N’activez la règle qu’une fois que les conditions avec les entreprises la prévoient.

## Supprimer les données
Avec **Fermer et supprimer les entreprises automatiquement** activé dans **Données des entreprises**, Control ferme une entreprise ouverte dont l’abonnement a pris fin sans être renouvelé, après le nombre de jours choisi. Quand une entreprise est fermée, la suppression de ses données est planifiée et son propriétaire reçoit un e-mail, puis un rappel avant la suppression. Avec la règle de paiement, une entreprise qui doit encore de l’argent attend le paiement, mais pas au-delà du nombre de jours choisi ; ses données sont ensuite supprimées dans tous les cas. Sur la page de l’entreprise, **Suppression des données** montre les dates et l’état de la suppression. Pour l’arrêter, en cas de litige par exemple, écrivez une **Raison de la suspension** et choisissez **Suspendre** ; **Lever la suspension** la laisse continuer. Rouvrir l’entreprise annule la suppression, tant qu’elle n’a pas commencé. Le jour venu, Operations supprime les enregistrements et les fichiers de l’entreprise en arrière-plan, puis **Suppression des données** montre **Supprimées le**, **Enregistrements supprimés** et **Fichiers supprimés**. Dans l’heure, Control efface ses propres fiches (**Fiches de Control effacées**) et ne garde que ce dont les factures, les paiements et les impôts ont besoin. L’entreprise affiche alors **Données supprimées** et ne peut plus être rouverte. Seul le personnel autorisé à gérer les données des entreprises voit cette section.
