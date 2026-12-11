---
slug: event-settings
title: Causes d’événements et notifications
summary: Les paramètres fournissent à votre entreprise des causes cohérentes pour les retards et incidents ainsi que des choix de notification.
section: setting-up
order: 180
permissions: [ops.settings.view]
conditions: []
routes: [/staff/settings/events]
related: [company-settings, pickup-settings]
sources:
  - src/Operations/Vixly.Operations.Web/Components/Events/EventSettingsPage.razor
updated: 2026-12-02
review: needs-review
---

Les paramètres fournissent à {brandName} des causes cohérentes pour les retards et incidents ainsi que des choix de notification. Vérifiez les textes destinés aux clients avant modification. Configurer une cause la rend disponible pour le travail futur ; cela n’enregistre aucun événement sur une expédition.

## Étapes
1. Ouvrez **Paramètres des événements** et consultez les notifications actuelles.
2. Vérifiez **Prévenir les clients par e-mail des retards et incidents (un e-mail par envoi)** et **Envoyer un e-mail aux clients quand un envoi est prêt à être retiré** si la modification est disponible. Si votre forfait comprend le ramassage à domicile, le groupe **Courriels du ramassage à domicile** a un interrupteur par courriel : en route, ramassé, manqué et reçu.
3. Examinez les causes standards de chaque type. Conservez celles que le personnel doit utiliser.
4. Dans **Causes propres à l’entreprise**, vérifiez les causes personnalisées et leur activation.
5. Si **Ajouter une cause** est disponible, choisissez le type d’événement, complétez les textes localisés puis ajoutez la cause. Utilisez **Enregistrer** pour un formulaire existant.

## Et ensuite
Rouvrez la page et confirmez causes et notifications. Vérifiez tous les champs de langue afin que les clients reçoivent un texte compréhensible. Désactiver une cause n’enregistre aucun événement opérationnel. Le personnel doit encore choisir le motif approprié lorsqu’il enregistre un retard ou incident réel concernant une expédition.

## Exemple concret
Configurez des motifs d’exceptions réelles avec mots adaptés au public. Vérifiez séparément les courriels, dont disponibilité au retrait si proposée. Enregistrez et examinez choix du motif et événement client.

## Si l’action suivante est indisponible
Un réglage d’avis n’enregistre pas l’événement. L’avis de retrait n’est pas reçu de remise. Gardez les détails internes dans leurs champs et n’annoncez pas une livraison fictive.

## Sur cet écran
1. Prévenir les clients par e-mail des retards et incidents (un e-mail par envoi); 2. Envoyer un e-mail aux clients quand un envoi est prêt à être retiré; 3. Mauvais temps.

[![Causes d’événements et notifications](/help/media/operations-v2/fr-event-settings.png)](/help/media/operations-v2/fr-event-settings.png)

Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.
