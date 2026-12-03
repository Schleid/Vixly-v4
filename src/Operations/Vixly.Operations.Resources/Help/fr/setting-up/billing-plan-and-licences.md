---
slug: billing-plan-and-licences
title: Votre forfait et vos licences
summary: Voyez votre forfait et les appareils qui détiennent une licence, achetez des licences, changez de forfait, libérez ou bloquez un appareil.
section: setting-up
order: 104
permissions: []
conditions: [owner_or_admin]
routes: [/staff/billing]
related: [licences-and-devices, plan-shipments, plan-modules]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Settings/PlanPanel.razor
  - src/Operations/Vixly.Operations.Web/Components/Settings/PlanChangeForms.razor
  - src/Operations/Vixly.Operations.Web/Components/Editor/DeviceDetailPage.razor
updated: 2026-11-19
review: ok
---

Ouvrez **Entreprise**, puis **Facturation, forfait et licences**. Seuls le Propriétaire et les Administrateurs voient cet onglet. Chaque modification demande votre code d’authentification (ou votre mot de passe, si {brandName} n’en exige pas).

## Votre forfait
Le haut de l’onglet montre votre forfait, sa durée, sa date de renouvellement, son prix par licence, les licences utilisées et le nombre que votre forfait permet.

## Acheter des licences
1. Sous **Acheter des licences**, saisissez le nombre total de licences voulu. Vous ne pouvez pas dépasser ce que votre forfait permet ; pour davantage, passez à un forfait supérieur.
2. Sélectionnez **Voir le prix**. Vous voyez ce qui est facturé maintenant pour le reste de la période.
3. Saisissez votre code et sélectionnez **Confirmer la modification**.
4. Payez la facture avec **Payer maintenant**. Les nouvelles licences sont utilisables dès que la facture est payée. Impayée à l’échéance, la modification est annulée.

## Changer de forfait
1. Sous **Changer de forfait**, chaque forfait a sa carte. Le vôtre est marqué **Forfait actuel** ; les forfaits moins chers avant lui sont marqués **Inférieur** et les plus chers après lui **Supérieur**. Sur la carte voulue, choisissez la durée et le nombre de licences, puis sélectionnez le bouton de la carte pour voir le prix.
2. Vérifiez ce qui s’affiche avant de confirmer :
   - *Un forfait supérieur ou plus de licences* est facturé maintenant et s’applique une fois sa facture payée, comme ci-dessus.
   - *Un forfait inférieur, moins de licences ou une autre durée* s’applique à votre renouvellement. Rien n’est facturé maintenant.
3. Saisissez votre code et sélectionnez **Confirmer la modification**.

Une modification prévue pour votre renouvellement s’affiche en haut avec sa date. Pour garder votre forfait tel quel, sélectionnez **Annuler la modification prévue**.

## Moins de licences
Si plus d’appareils détiennent une licence que le nombre visé, demandez la libération des appareils en trop avant votre renouvellement. S’ils détiennent encore une licence au renouvellement, la modification est annulée, vous gardez votre forfait et le Propriétaire reçoit un email.

## Libérer une licence ou bloquer un appareil
Une licence n’est libérée qu’après examen : vous demandez, et la réponse arrive par email.
1. Dans **Licences**, ouvrez l’appareil.
2. Pour libérer sa licence, choisissez le motif et sélectionnez **Demander la libération**. L’appareil continue de fonctionner et garde sa licence jusqu’à l’approbation. En attendant, **Retirer la demande** l’annule.
3. Si l’appareil est perdu ou volé, sélectionnez **Bloquer**. Plus personne ne peut s’y connecter dès ce moment. Sa licence reste prise jusqu’à l’approbation de la libération.

## Bon à savoir
- Si plus d’appareils détiennent une licence que votre forfait ne le permet, l’onglet l’indique. Tant que vous n’êtes pas revenu dans la limite, aucune licence ne peut être achetée et aucun nouvel appareil ne peut être ajouté. À votre renouvellement, les licences encore utilisées au-delà de la limite sont facturées avec lui.
- Les factures et les documents de facturation se trouvent plus bas dans le même onglet.

## Exemple
Vous avez cinq licences et en voulez deux de plus. Saisissez sept comme total, pas deux. Vérifiez la prévisualisation et payez la facture : prévisualiser ou confirmer ne rend pas les licences supplémentaires payantes utilisables.
