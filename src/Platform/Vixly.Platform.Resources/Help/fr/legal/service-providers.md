---
slug: service-providers
title: Tenir le registre des prestataires
summary: Enregistrez les services extérieurs utilisés par Vixly et prévenez les entreprises avant qu’un nouveau ne traite leurs données.
section: legal
order: 40
permissions: [platform.compliance.view]
conditions: []
routes: [/legal/providers]
related: [data-requests, incidents]
sources:
  - src/Platform/Vixly.Platform.Web/Features/Compliance/ServiceProvidersView.razor
  - src/Platform/Vixly.Platform.Domain/Compliance/PlatformServiceProvider.cs
updated: 2026-12-03
review: needs-review
---

Ouvrez **Juridique et conformité**, puis **Prestataires**. Le registre liste chaque service extérieur utilisé par Vixly : ce qu’il fait, les données qu’il reçoit, le pays où il travaille, le compte utilisé, un lien vers son contrat et ses dates. Un prestataire n’est jamais supprimé. Quand vous cessez de l’utiliser, donnez-lui une date de fin et il reste dans le registre comme historique.

L’accord de traitement des données promet aux entreprises un préavis avant qu’un nouveau prestataire ne traite leurs données. Vixly applique cette promesse : un prestataire marqué **Traite des données des entreprises** ne peut pas commencer avant la fin du préavis réglé dans **Délais légaux**, et chaque propriétaire d’entreprise active reçoit un courriel dans sa langue dès l’ajout. La page juridique publique liste les prestataires qui traitent aujourd’hui les données des entreprises.

## Étapes
1. Dans **Ajouter un prestataire**, indiquez le nom, ce qu’il fait, les données reçues, le pays en deux lettres et le compte utilisé. Ajoutez le lien du contrat si vous l’avez.
2. Choisissez **Début le**. Cochez **Traite des données des entreprises** quand le prestataire reçoit les données des entreprises.
3. Pour un prestataire déjà utilisé avant ce registre, cochez **Déjà utilisé avant ce registre (aucun avis envoyé)**. Aucun courriel ne part et toute date de début est acceptée.
4. Sélectionnez **Ajouter un prestataire** et confirmez avec votre second facteur.
5. Quand une entreprise s’y oppose, saisissez son **Code de l’entreprise** et une note sur la ligne du prestataire, puis sélectionnez **Enregistrer une opposition**.
6. Pour cesser d’utiliser un prestataire, choisissez la date sous **Fin le** et sélectionnez **Terminer**.

## Bon à savoir
La première fois, saisissez les prestataires relevés par l’audit de conformité : l’hébergeur, le service de réseau et de protection, le processeur de paiement par carte, le service de cartes, les services de courriel et d’assistance et la surveillance de disponibilité. Vérifiez le contrat et le pays de chacun avant d’enregistrer.
