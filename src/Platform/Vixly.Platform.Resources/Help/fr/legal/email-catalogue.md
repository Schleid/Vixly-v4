---
slug: email-catalogue
title: Relire les courriels envoyés par Vixly
summary: Lisez le texte de chaque courriel et texto en trois langues et enregistrez votre relecture.
section: legal
order: 30
permissions: [platform.compliance.view]
conditions: []
routes: [/legal/emails]
related: [acceptances]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Legal/EmailCatalogueView.razor
  - src/Platform/Vixly.Platform.Infrastructure/Legal/PlatformEmailCatalogue.cs
updated: 2026-12-03
review: needs-review
---

Ouvrez **Juridique et conformité**, puis **Catalogue des courriels**. Il liste chaque courriel et chaque texto envoyés par Vixly, de Control aux entreprises et au personnel de TechCrafters, et d’Operations aux clients et au personnel de chaque entreprise. Chaque entrée indique qui le reçoit et quel serveur l’envoie : le serveur de courriel de Vixly, ou celui de l’entreprise quand elle en a configuré un.

Ouvrez une entrée pour lire son texte en anglais, en français et en espagnol, exactement tel que publié. Les mots entre accolades désignent des détails remplis à l’envoi, comme le nom de l’entreprise. Les lignes communes, comme le pied de chaque courriel d’entreprise, forment une entrée à part.

Le texte ne se modifie pas ici. Il fait partie de l’application et ne change qu’avec une nouvelle version : demandez toute modification à l’équipe de développement et relisez le courriel une fois la version publiée.

## Étapes
1. Affinez la liste avec **Rechercher**, l’application et **Relecture**, puis sélectionnez **Appliquer**. Choisissez **Non relu** pour voir ce qui reste, ou **Modifié depuis la relecture** pour voir les courriels dont le texte a changé depuis votre dernière relecture.
2. Ouvrez une entrée et lisez chaque partie dans chaque langue.
3. Écrivez une **Note de relecture** si vous voulez garder une remarque, puis sélectionnez **Marquer comme relu**. Vous confirmez avec votre second facteur.

## Et ensuite
La relecture enregistre la date, votre nom, votre note et une empreinte de tout le texte. Quand une version change une partie dans une langue, l’empreinte ne correspond plus et l’entrée affiche **Modifié depuis la relecture** jusqu’à une nouvelle relecture.

## Qui voit cette page
Le rôle **Juridique** voit le catalogue et peut enregistrer des relectures. Relire demande le droit d’enregistrer le travail de conformité ; le bouton est caché sans ce droit.
