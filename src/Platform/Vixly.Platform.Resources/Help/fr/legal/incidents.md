---
slug: incidents
title: Enregistrer un incident de sécurité
summary: Ouvrez un incident, suivez ses délais, prévenez les entreprises concernées et gardez les preuves.
section: legal
order: 60
permissions: [platform.compliance.view]
conditions: []
routes: [/legal/incidents, /legal/incidents/{IncidentId:guid}]
related: [service-providers, data-requests]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Compliance/IncidentsView.razor
  - src/Platform/Vixly.Platform.Web/Features/Compliance/IncidentView.razor
updated: 2026-12-03
review: needs-review
---

Quand un événement a pu exposer des données personnelles, ouvrez **Juridique et conformité**, puis **Incidents**, et enregistrez-le aussitôt. Le dossier montre deux délais calculés depuis la découverte de l’incident : quand prévenir les entreprises (l’accord de traitement des données dit sans retard injustifié, dans les 72 heures si possible) et quand les autorités peuvent devoir l’être. Les deux durées viennent de **Délais légaux** et restent fixes pour l’incident une fois ouvert.

## Étapes
1. Dans **Ouvrir un incident**, saisissez **Découvert (UTC)**, un titre court, ce qui s’est passé et les données touchées, puis sélectionnez **Ouvrir un incident** et confirmez avec votre second facteur.
2. Sur la page de l’incident, vérifiez **Prévenir les entreprises avant le** et **Prévenir les autorités avant le**.
3. Pour chaque entreprise concernée, saisissez son **Code de l’entreprise** et sélectionnez **Ajouter l’entreprise**.
4. Rédigez le **Texte de l’avis**, puis sélectionnez **Prévenir les entreprises**. Chaque entreprise pas encore prévenue reçoit un courriel à son propriétaire avec votre texte, et le dossier garde le texte exact et l’heure pour chacune. Une entreprise n’est jamais prévenue deux fois.
5. Utilisez **Ajouter au dossier** pour des notes, une **Décision** ou une **Preuve** avec un fichier. Choisissez **Clos** quand l’incident est terminé ; rouvrez-le si du travail reste à faire.

## Bon à savoir
Ouvrir, modifier et clore un incident demande le droit d’enregistrer le travail de conformité. Les lignes s’ajoutent et ne se modifient jamais. Prévenir les autorités se fait hors de Vixly ; notez quand et comment dans une note.
