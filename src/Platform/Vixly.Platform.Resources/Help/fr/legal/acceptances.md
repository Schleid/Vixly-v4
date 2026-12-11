---
slug: acceptances
title: Vérifier qui a accepté les conditions
summary: Consultez chaque acceptation des conditions d’utilisation, repérez celles qui manquent et exportez la liste.
section: legal
order: 20
permissions: [platform.legal.view]
conditions: []
routes: [/legal/acceptances]
related: [email-catalogue]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Legal/LegalAcceptancesView.razor
  - src/Platform/Vixly.Platform.Web/Endpoints/PlatformLegalEndpoints.cs
updated: 2026-12-03
review: needs-review
---

Ouvrez **Juridique et conformité**, puis **Acceptations**. La liste montre chaque acceptation des conditions d’utilisation de Vixly par une entreprise, la plus récente d’abord : l’entreprise, la version et la langue du fichier, la façon dont elle a été donnée, la date, la personne qui l’a donnée et la preuve conservée.

La preuve est ce qu’il vous faut en cas de litige. L’empreinte (SHA-256) identifie le fichier exact accepté ; ouvrez la version pour télécharger ce fichier. L’adresse IP et le navigateur sont ceux de la personne qui a cliqué. Un document signé apparaît quand le personnel a enregistré une acceptation sur papier.

## Entreprises sans acceptation
Un avertissement en haut liste les entreprises inscrites et actives sans aucune acceptation enregistrée. Cela arrive quand la version indiquée à l’inscription, ou son fichier dans la langue du propriétaire, est introuvable. Le menu affiche leur nombre à côté de **Acceptations**. Demandez au propriétaire d’accepter les conditions en vigueur dans Operations, ou enregistrez un document signé sur la page de l’entreprise.

## Étapes
1. Affinez la liste avec **Rechercher**, la version et **Comment**, puis sélectionnez **Appliquer**.
2. Ouvrez une version pour lire le fichier exact accepté.
3. Sélectionnez **Exporter en CSV** pour télécharger les mêmes lignes pour vos dossiers. Le fichier contient des noms et des adresses IP : conservez-le en lieu sûr ; chaque export est inscrit au journal d’audit.
4. Utilisez **Registre des acceptations** pour voir quelles entreprises doivent encore accepter la version en vigueur et envoyer des rappels.

## Qui voit cette page
Les titulaires du droit de voir les documents juridiques, dont le rôle **Juridique**. La page est cachée à tous les autres.
