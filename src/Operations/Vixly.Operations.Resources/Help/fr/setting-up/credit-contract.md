---
slug: credit-contract
title: Le contrat de crédit et les signatures
summary: Téléversez votre contrat de crédit en PDF ; chaque client le signe sur le portail avant tout débit.
section: setting-up
order: 161
permissions: [ops.customers.credit]
conditions: []
routes: []
related: [credit-settings, account-payments]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Credit/CreditContractPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Credit/CreditSignaturePanel.razor
  - src/Operations/Vixly.Operations.Domain/Billing/OperationsCreditContract.cs
updated: 2026-11-11
review: needs-review
---

{brandName} n'ouvre un compte crédit qu'avec un contrat signé par le client. Vous téléversez votre propre contrat ; le client le signe sur le portail, souvent sur son téléphone, avec une page des conditions de son compte (limite de crédit, conditions de paiement, et plus tard le taux d'intérêt).

## Téléverser votre contrat
1. Ouvrez **Crédit**, puis **Contrat de crédit**.
2. Téléchargez un exemple Word si vous avez besoin d'un point de départ. Adaptez-le avec votre avocat : ce n'est qu'un exemple. Enregistrez-le en PDF.
3. Choisissez un PDF par langue utilisée (anglais, français, espagnol), au moins un. Chaque fichier fait 10 Mo au plus et doit s'ouvrir sans mot de passe.
4. Pour votre premier contrat, cochez la case si les clients actuels doivent aussi le signer ; leurs comptes continuent de fonctionner entre-temps. Pour une version suivante, cochez la case seulement pour redemander la signature à tous ; sinon la nouvelle version s'applique aux nouveaux comptes.
5. Choisissez **Téléverser**. Chaque envoi est une nouvelle version ; les versions précédentes et les copies signées ne changent jamais.

## Quand un client signe
- Un nouveau compte affiche **En attente de la signature du client**. Rien ne peut y être porté avant la signature. Le client reçoit un courriel avec un lien, puis des rappels après 3 et 7 jours.
- Au comptoir, la page du compte affiche un code QR : le client le scanne avec son téléphone, se connecte au portail et signe.
- Augmenter la limite ou changer les conditions attend la signature du client ; le compte garde ses conditions signées entre-temps. Baisser la limite s'applique tout de suite et est quand même envoyé à la signature.
- Une fois signé, la page du compte indique qui a signé et quand, avec la **Copie signée (PDF)** : votre contrat, les conditions du compte et une page de signature avec la date, l'heure, l'adresse de l'appareil et le navigateur. Le client reçoit la même copie par courriel.
- Sur **Crédit**, le lien **Non signés** liste les comptes encore en attente.

## Bon à savoir
Une signature électronique est généralement valable lorsque la personne accepte de signer électroniquement, a clairement l'intention de signer et en reçoit une copie ; ces étapes le couvrent. Ce n'est pas un avis juridique : faites vérifier votre contrat par un avocat, surtout tout taux d'intérêt.

## Exemple concret
Pour une version, envoyez les PDF et décidez si les clients existants doivent signer de nouveau. Vérifiez état et copie signée sur le compte. Pour augmenter limite ou changer délai, distinguez proposition en attente et conditions actuellement signées.

## Si l’action suivante est indisponible
Envoyer ne signe pas pour le client. Le personnel n’imite pas sa signature. QR ou lien ouvre son parcours personnel ; ce n’est pas preuve d’acceptation.

## Sur cet écran
1. Anglais (PDF) EN; 2. Français (PDF) FR; 3. Espagnol (PDF) ES.

[![Le contrat de crédit et les signatures](/help/media/operations-v2/fr-credit-contract.png)](/help/media/operations-v2/fr-credit-contract.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
