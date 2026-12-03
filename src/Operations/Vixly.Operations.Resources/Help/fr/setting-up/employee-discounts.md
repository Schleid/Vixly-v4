---
slug: employee-discounts
title: Remises employés
summary: Les employés ont une remise sur leurs propres envois, dans un plafond mensuel, donnée par un administrateur.
section: setting-up
order: 165
permissions: [ops.employee_discounts.manage]
conditions: []
routes: [/staff/settings/employee-discounts]
related: [credit-settings, invoice-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/EmployeeDiscountsPage.razor
  - src/Operations/Vixly.Operations.Application/EmployeeDiscounts/OperationsEmployeeDiscounting.cs
updated: 2026-11-05
review: needs-review
---

Les remises employés permettent à {brandName} d’accorder à ses employés une remise sur les envois qu’ils font pour eux-mêmes. La remise porte sur le fret et les frais de l’entreprise, jamais sur les taxes, l’assurance, les frais à destination ou les fournitures, et elle s’arrête à un plafond mensuel. Seul le propre compte client de l’employé, comme expéditeur, en bénéficie.

## Étapes
1. Ouvrez **Remises employés**, cochez **Remises employés activées**, puis choisissez **Enregistrer**.
2. Sous **Niveaux**, ajoutez un niveau : un **Nom**, un **Pourcentage** et un plafond mensuel, puis choisissez **Ajouter un niveau**. Créez autant de niveaux que nécessaire, par exemple un pour le personnel et un pour les responsables.
3. Demandez à l’employé le code de son propre compte client. Sous **Employés**, choisissez l’employé, saisissez **Son code client**, choisissez le **Niveau** puis **Donner le niveau**.
4. Pour arrêter une remise, choisissez **Retirer** à côté de l’employé. Pour mettre fin à un niveau pour tous, choisissez **Retirer** à côté du niveau.

## Et ensuite
Dès la prochaine facture, les envois de l’employé affichent la remise sur la facture et son PDF. Une fois le plafond du mois atteint, le reste est au prix normal jusqu’au mois suivant. Un collègue sert l’employé au comptoir et encaisse son paiement : personne ne sert son propre compte, et personne ne se donne ni ne modifie son propre niveau. Un employé suspendu ou retiré n’a plus de remise. Une carte client ou un prix spécial du compte s’applique à la place de la remise. Le rapport **Remises employés** liste, par employé et par mois, les factures avec remise, la remise donnée et le plafond.

## Exemple concret
Créez le niveau avec pourcentage et plafond mensuel puis affectez employé et son propre compte. Vérifiez le plafond restant sur son envoi. L’avantage concerne son travail personnel admissible, pas une liste générale pour proches ou autres comptes.

## Si l’action suivante est indisponible
Personne ne s’attribue son niveau. Le plafond peut limiter un pourcentage. La remise ne paie pas et n’efface pas les redevances publiques. Corrigez un mauvais compte au lieu d’utiliser un autre client.

## Sur cet écran
1. Remises employés activées; 2. Enregistrer; 3. Nom.

[![Remises employés](/help/media/operations-v2/fr-employee-discounts.png)](/help/media/operations-v2/fr-employee-discounts.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
