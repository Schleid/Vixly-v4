---
slug: staff-and-partners
title: Note au personnel et accord des partenaires
summary: Publiez ce que {brandName} enregistre sur son personnel, faites accepter un accord aux agents partenaires et d’assistance, et voyez qui l’a fait.
section: team-and-company
order: 303
permissions: [ops.legal.view]
conditions: []
routes: [/staff/legal/staff-documents]
related: [legal-settings, keeping-data]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Legal/StaffDocumentsPage.razor
  - src/Operations/Vixly.Operations.Web/Components/Legal/StaffNoticePage.razor
  - src/Operations/Vixly.Operations.Application/CustomerTerms/OperationsStaffDocuments.cs
updated: 2026-12-03
review: ok
---

Deux documents protègent les personnes qui travaillent dans l’espace de {brandName} et les clients dont elles voient les données. Les deux s’écrivent et se publient dans **Conditions et confidentialité**, comme les conditions des clients.

## Note au personnel
La **Note au personnel** indique ce que l’entreprise enregistre sur son personnel : connexions, appareils et pays, modifications faites par chacun, positions des chauffeurs pendant les tournées. Une fois une version publiée, chaque membre du personnel, sauf le propriétaire, la voit à sa page suivante et sélectionne **Je l’ai lu** avant d’aller plus loin. Chacun lit chaque nouvelle version une fois.

## Accord des agents partenaires et d’assistance
L’**Accord des agents partenaires et d’assistance** couvre la confidentialité et l’usage des données des clients. Les agents partenaires et le personnel ayant le droit de recherche d’assistance (qui ne sont ni propriétaire ni administrateur) doivent l’accepter avant l’ouverture de leur accès : ils cochent la case et sélectionnent **J’accepte**. Chaque nouvelle version est acceptée à nouveau.

## Étapes
1. Ouvrez **Conditions et confidentialité**, choisissez le type et commencez une nouvelle version à partir du texte de départ.
2. Complétez chaque point écrit entre doubles crochets, au moins en anglais, puis en français et en espagnol si votre personnel les lit.
3. Publiez. Rien n’est envoyé par courriel ; les personnes le voient à leur page suivante.
4. Ouvrez **Personnel et partenaires** dans le chapitre juridique pour suivre. **Lu par** ou **Accepté par** liste chaque personne avec l’heure, la langue et l’adresse IP ; **Pas encore** liste qui est encore attendu.

## Bon à savoir
- Chaque enregistrement garde la version et une empreinte du texte exact affiché ; il prouve ce que la personne a lu.
- Une personne qui préfère ne pas accepter peut se déconnecter ; son accès reste fermé jusqu’à ce qu’elle accepte.
- Les textes de départ sont un point de départ, pas un avis juridique : faites-les vérifier par votre juriste.
