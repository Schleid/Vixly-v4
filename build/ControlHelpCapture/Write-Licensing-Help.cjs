// Source-based localized licensing guide revision. UI tokens resolve against each plane's resources.
const fs=require('node:fs'),path=require('node:path');
const root=path.resolve(__dirname,'../..');
const decode=s=>s.replaceAll('&lt;','<').replaceAll('&gt;','>').replaceAll('&quot;','"').replaceAll('&apos;',"'").replaceAll('&amp;','&');
function labels(plane,lang){const suffix=lang==='en'?'':'.'+lang;const xml=fs.readFileSync(path.join(root,`src/${plane}/Vixly.${plane}.Resources/${plane==='Platform'?'Platform':'Operations'}Text${suffix}.resx`),'utf8');return new Map([...xml.matchAll(/<data name="([^"]+)"[^>]*>\s*<value>([\s\S]*?)<\/value>/g)].map(m=>[m[1],decode(m[2])]));}
function write(plane,section,slug,meta,bodies){for(const lang of ['en','fr','es']){const l=labels(plane,lang);let body=bodies[lang].replace(/\[\[([^\]]+)\]\]/g,(_,key)=>{if(!l.has(key))throw Error(lang+': '+key);return '**'+l.get(key)+'**';});const file=path.join(root,`src/${plane}/Vixly.${plane}.Resources/Help/${lang}/${section}/${slug}.md`);fs.mkdirSync(path.dirname(file),{recursive:true});const text=`---\nslug: ${slug}\ntitle: ${meta.title[lang]}\nsummary: ${meta.summary[lang]}\nsection: ${section}\norder: ${meta.order}\npermissions: [${meta.permissions.join(', ')}]\nconditions: [${(meta.conditions||[]).join(', ')}]\nroutes: [${(meta.routes||[]).join(', ')}]\nrelated: [${meta.related.join(', ')}]\nsources:\n${meta.sources.map(s=>'  - '+s).join('\n')}\nupdated: 2026-11-19\nreview: ${lang==='en'?'ok':'needs-review'}\n---\n\n${body.trim()}\n`;fs.writeFileSync(file+'.help-tmp',text);fs.renameSync(file+'.help-tmp',file);}}
write('Operations','team-and-company','licences-and-devices',{
 title:{en:'Approve devices and request a licence release',fr:'Approuver les appareils et demander une libération de licence',es:'Aprobar dispositivos y solicitar liberar una licencia'},
 summary:{en:'Identify a device, approve a new request, or request release and block a lost device without confusing access with licence use.',fr:'Identifier un appareil, approuver une demande ou demander la libération de sa licence et bloquer un appareil perdu.',es:'Identifique un dispositivo, apruebe una solicitud o solicite liberar su licencia y bloquee un equipo perdido.'},
 order:50,permissions:['ops.devices.view'],routes:['/staff/devices','/staff/devices/{deviceId:guid}'],related:['billing-plan-and-licences','this-device'],sources:['src/Operations/Vixly.Operations.Web/Components/Editor/DevicesPage.razor','src/Operations/Vixly.Operations.Web/Components/Editor/LicenceTable.razor','src/Operations/Vixly.Operations.Web/Components/Editor/DeviceDetailPage.razor','src/Operations/Vixly.Operations.Web/Endpoints/OperationsDeviceEndpoints.cs']},
{en:`A licence covers a device used for work at {brandName}, rather than one staff member. Identify the physical computer or phone before changing its access. A shared warehouse computer may serve several people.

## Find the device
Owners and Administrators open the company's [[ui.billing.title]] tab and its [[ui.licences.title]] list. Other staff with device access use their available device list. Open the device's name and check its number, kind, browser, requester and last use. The list includes occupied and free licences, new requests and devices that have ended.

## Approve a new request
For a pending device, verify the requester and intended use. If offered, choose [[ui.devices.approve]] or [[ui.devices.deny]] and complete the identity confirmation. Approval needs a free licence and eligible company access; creating a request does not reserve a licence.

## Retire a device
1. Open the active device you no longer need.
2. Choose [[ui.devices.reason]], then [[ui.licences.request_release]] and complete the identity confirmation.
3. Wait for the review decision by email. The device keeps working and its licence stays occupied while review is pending.
4. To take back a normal pending request, choose [[ui.licences.withdraw_release]] and confirm your identity.

There is no automatic-release allowance. Requesting release does not immediately make room for a replacement computer.

## Lost or stolen
Choose [[ui.licences.block]] for a lost or stolen active device. Access stops immediately, but its licence remains occupied until release is approved. Blocking is not a shortcut to a free licence. Review any separate country-related access warning before using an offered unblock action.

## Example
You plan to reduce five licences to three at renewal, but four devices still hold licences. Request release of the retired device early and check that approval has actually freed its licence. An unanswered request or a lost device awaiting review still counts. If too many devices remain at renewal, the scheduled reduction is cancelled and the Owner is emailed.`,
fr:`Une licence couvre un appareil utilisé chez {brandName}, et non une personne. Identifiez l’ordinateur ou le téléphone avant de modifier son accès : plusieurs personnes peuvent utiliser le même poste d’entrepôt.

## Trouver l’appareil
Le Propriétaire et les Administrateurs ouvrent [[ui.billing.title]], puis la liste [[ui.licences.title]]. Les autres personnes ayant accès aux appareils utilisent leur liste disponible. Ouvrez le nom de l’appareil et vérifiez son numéro, son type, son navigateur, le demandeur et sa dernière utilisation. La liste distingue les licences occupées ou libres, les demandes et les appareils dont l’accès est terminé.

## Approuver une demande
Vérifiez le demandeur et l’usage prévu de l’appareil en attente. Si ces actions sont proposées, choisissez [[ui.devices.approve]] ou [[ui.devices.deny]], puis confirmez votre identité. L’approbation exige une licence libre et un accès admissible pour l’entreprise. Une demande ne réserve pas une licence.

## Retirer un appareil
1. Ouvrez l’appareil actif devenu inutile.
2. Choisissez le [[ui.devices.reason]], puis [[ui.licences.request_release]] et confirmez votre identité.
3. Attendez la décision par e-mail. Pendant l’examen, l’appareil fonctionne et occupe toujours sa licence.
4. Pour reprendre une demande normale en attente, choisissez [[ui.licences.withdraw_release]] et confirmez votre identité.

Aucun quota ne permet une libération automatique. Demander la libération ne crée pas immédiatement une place pour un nouvel ordinateur.

## Perte ou vol
Choisissez [[ui.licences.block]] pour un appareil actif perdu ou volé. Son accès cesse immédiatement, mais sa licence reste occupée jusqu’à l’approbation de la libération. Bloquer ne libère donc pas une licence. Examinez séparément un éventuel avertissement lié au pays avant de débloquer un appareil.

## Exemple
Vous passez de cinq à trois licences au renouvellement, mais quatre appareils en occupent encore. Demandez tôt la libération du poste retiré et vérifiez son approbation. Une demande sans réponse ou un appareil perdu en attente d’examen compte encore. Si trop d’appareils occupent une licence au renouvellement, la réduction prévue est annulée et le Propriétaire reçoit un e-mail.`,
es:`Una licencia cubre un dispositivo usado en {brandName}, no una persona. Identifique el ordenador o teléfono antes de cambiar su acceso: varias personas pueden compartir el equipo del almacén.

## Encontrar el dispositivo
El Propietario y los Administradores abren [[ui.billing.title]] y su lista de [[ui.licences.title]]. Las demás personas con acceso a dispositivos usan su lista disponible. Abra el nombre del dispositivo y compruebe su número, tipo, navegador, solicitante y último uso. La lista distingue licencias ocupadas y libres, nuevas solicitudes y dispositivos cuyo acceso terminó.

## Aprobar una solicitud
Compruebe quién solicitó el dispositivo pendiente y para qué lo usará. Si se ofrecen las acciones, seleccione [[ui.devices.approve]] o [[ui.devices.deny]] y confirme su identidad. La aprobación requiere una licencia libre y acceso admisible para la empresa. Solicitar un dispositivo no reserva una licencia.

## Retirar un dispositivo
1. Abra el dispositivo activo que ya no necesita.
2. Elija el [[ui.devices.reason]], seleccione [[ui.licences.request_release]] y confirme su identidad.
3. Espere la decisión por correo. Mientras se revisa, el dispositivo sigue funcionando y ocupa su licencia.
4. Para retirar una solicitud normal pendiente, seleccione [[ui.licences.withdraw_release]] y confirme su identidad.

No existe un cupo de liberaciones automáticas. Solicitar la liberación no deja inmediatamente una licencia para otro ordenador.

## Pérdida o robo
Seleccione [[ui.licences.block]] para un dispositivo activo perdido o robado. El acceso termina inmediatamente, pero su licencia sigue ocupada hasta aprobarse la liberación. Bloquear no libera una licencia. Revise por separado cualquier advertencia sobre el país antes de desbloquear un dispositivo.

## Ejemplo
Quiere pasar de cinco a tres licencias al renovar, pero cuatro dispositivos siguen ocupándolas. Solicite pronto la liberación del equipo retirado y compruebe que fue aprobada. Una solicitud sin respuesta o un equipo perdido pendiente de revisión sigue contando. Si quedan demasiados al renovar, se cancela la reducción programada y el Propietario recibe un correo.`});
write('Platform','licences-and-devices','licences-and-devices',{
 title:{en:'Review a company’s licences and devices',fr:'Examiner les licences et appareils d’une entreprise',es:'Revisar las licencias y dispositivos de una empresa'},summary:{en:'Read licence use, pending devices and release requests before advising a company.',fr:'Lire l’utilisation des licences, les appareils en attente et les demandes de libération.',es:'Revise el uso de licencias, los dispositivos pendientes y las solicitudes de liberación.'},order:10,permissions:['platform.licensing.view'],routes:['/devices/{DeviceId:guid}'],related:['company-page','releases-and-revoking','subscriptions'],sources:['src/Platform/Vixly.Platform.Web/Features/Licensing/TenantLicensing.razor','src/Platform/Vixly.Platform.Web/Features/Licensing/TenantLicenceList.razor','src/Platform/Vixly.Platform.Web/Features/Licensing/DeviceView.razor']},
{en:`Use a company's [[ui.licensing.title]] section in Control to understand which devices occupy its Vixly licences. Start from the correct company page and compare its identity with the support request.

## Read the list
1. Check [[ui.licensing.seats]]: licences occupied and licences bought are different counts.
2. Review new device requests and [[ui.licensing.awaiting_review]]. A pending new device does not occupy a licence.
3. In [[ui.licences.title]], review occupied licences first, free licences next, and then requested or ended devices.
4. Open the device name to inspect its number, kind, status and last use. An old last-use date is a reason to investigate, not proof that the device can be removed.

## Understand occupied licences
An active device occupies a licence. A normal release request also occupies one while the device continues to work. A lost or stolen device can already be blocked while its licence remains occupied pending review. Do not promise a free licence from the request count or the blocked status alone.

## Example
A company bought five licences. Four devices are active and one device is awaiting release. All five licences remain occupied. Approving another device requires a licence to become genuinely free or the company to purchase usable capacity. Company owners and administrators approve their new devices in Operations; Control reviews release requests.

If a reduction is scheduled for renewal, compare its target with devices still occupying licences. Asking for release is not completed release. Consult the subscription and release guides before telling the company its reduction will apply.`,
fr:`La section [[ui.licensing.title]] de l’entreprise dans Control montre les appareils qui occupent ses licences Vixly. Ouvrez la bonne entreprise et comparez son identité à la demande d’assistance.

## Lire la liste
1. Vérifiez [[ui.licensing.seats]] : les licences occupées et achetées sont deux nombres distincts.
2. Examinez les demandes de nouveaux appareils et [[ui.licensing.awaiting_review]]. Un nouvel appareil en attente n’occupe pas de licence.
3. Dans [[ui.licences.title]], consultez d’abord les licences occupées, puis les libres, les demandes et les appareils dont l’accès est terminé.
4. Ouvrez le nom d’un appareil pour vérifier son numéro, son type, son état et sa dernière utilisation. Une ancienne utilisation invite à enquêter; elle ne prouve pas que l’appareil peut être retiré.

## Comprendre les licences occupées
Un appareil actif occupe une licence. Une demande normale de libération l’occupe aussi pendant que l’appareil continue de fonctionner. Un appareil perdu ou volé peut être bloqué tout en occupant sa licence jusqu’à la décision. Ne promettez pas une licence libre d’après le nombre de demandes ou l’état bloqué.

## Exemple
L’entreprise a acheté cinq licences : quatre appareils sont actifs et un attend sa libération. Les cinq licences restent occupées. Un nouvel appareil exige une licence réellement libre ou une capacité achetée et utilisable. Le propriétaire et les administrateurs approuvent leurs nouveaux appareils dans Operations; Control examine les demandes de libération.

Si une réduction est prévue au renouvellement, comparez la cible aux appareils occupant encore une licence. Une demande n’est pas une libération achevée. Consultez les guides d’abonnement et de libération avant de garantir son application.`,
es:`La sección [[ui.licensing.title]] de una empresa en Control muestra qué dispositivos ocupan sus licencias Vixly. Abra la empresa correcta y compruebe su identidad frente a la solicitud de soporte.

## Leer la lista
1. Compruebe [[ui.licensing.seats]]: las licencias ocupadas y compradas son cantidades distintas.
2. Revise las solicitudes de nuevos dispositivos y [[ui.licensing.awaiting_review]]. Un dispositivo nuevo pendiente no ocupa una licencia.
3. En [[ui.licences.title]], revise primero las licencias ocupadas, luego las libres, los dispositivos solicitados y los que terminaron.
4. Abra el nombre del dispositivo para ver su número, tipo, estado y último uso. Una fecha antigua exige investigar; no demuestra que deba retirarlo.

## Entender las licencias ocupadas
Un dispositivo activo ocupa una licencia. Una solicitud normal de liberación también la ocupa mientras el dispositivo sigue funcionando. Un dispositivo perdido o robado puede estar bloqueado y conservar su licencia hasta la decisión. No prometa una licencia libre basándose solo en solicitudes o en el estado bloqueado.

## Ejemplo
Una empresa compró cinco licencias. Tiene cuatro dispositivos activos y uno pendiente de liberación: las cinco siguen ocupadas. Aprobar otro exige una licencia realmente libre o capacidad comprada y utilizable. El propietario y los administradores aprueban sus nuevos dispositivos en Operations; Control revisa las solicitudes de liberación.

Si hay una reducción programada al renovar, compare su objetivo con los dispositivos que aún ocupan licencias. Solicitar liberar no significa haber liberado. Consulte las guías de suscripción y liberación antes de garantizar que se aplicará.`});
write('Platform','licences-and-devices','releases-and-revoking',{
 title:{en:'Decide a device release or revoke access',fr:'Décider une libération ou révoquer un appareil',es:'Decidir una liberación o revocar un dispositivo'},summary:{en:'Review every release request, record a reason and distinguish freeing a licence from stopping access.',fr:'Examiner chaque demande, noter le motif et distinguer libération de licence et arrêt de l’accès.',es:'Revise cada solicitud, registre el motivo y distinga liberar una licencia de detener el acceso.'},order:20,permissions:['platform.licensing.approve_release','platform.licensing.manage'],related:['licences-and-devices','subscriptions'],sources:['src/Platform/Vixly.Platform.Web/Features/Licensing/DeviceView.razor','src/Platform/Vixly.Platform.Web/Features/Licensing/DevicePresenter.cs','src/Platform/Vixly.Platform.Application/UseCases/Licensing/ReleasePlatformDevice/ReleasePlatformDeviceUseCase.cs','src/Platform/Vixly.Platform.Application/UseCases/Licensing/DecidePlatformDeviceRelease/DecidePlatformDeviceReleaseUseCase.cs','src/Platform/Vixly.Platform.Application/UseCases/Licensing/RevokePlatformDevice/RevokePlatformDeviceUseCase.cs']},
{en:`Control reviews every company request to release a device's Vixly licence. There is no longer an allowance for automatic release. Check both the device's access and whether it still occupies a licence.

## Decide a release
1. Open the company’s licensing section and the device under review.
2. Verify the company, device number, reason, last use and history. Confirm that the request concerns the intended physical device.
3. Enter a meaningful [[ui.device.note]] recording why you accept or refuse.
4. Choose [[ui.device.approve_release]] or [[ui.device.refuse_release]], then complete the requested identity confirmation.
5. Read the result and recheck the device and occupied licence count. The company receives the decision by email.

An ordinary pending release leaves the device working and its licence occupied. Approval frees that licence; refusal does not. A company can withdraw an ordinary pending request in Operations, so check its current state before deciding.

## Lost or stolen devices
When the company blocks a lost or stolen device, access stops at once but its licence remains occupied for review. Approval frees the held licence. Refusing that release keeps the licence occupied; it does not make the blocked device safe to use again.

## Revoke access
Where offered, [[ui.device.revoke]] stops the selected device through the staff action. Record a note and confirm your identity. Identify a shared workstation carefully: revoking it can interrupt several people. Do not describe a company block or a pending release as a completed staff revocation.

## Example
An owner has scheduled a reduction from five licences to three. Four devices still occupy licences and one retirement request is pending. Review it before renewal; the request alone does not meet the target. If too many remain at renewal, the reduction is cancelled and the Owner is notified.`,
fr:`Control examine chaque demande de libération d’une licence Vixly. Il n’existe plus de quota de libérations automatiques. Vérifiez séparément l’accès de l’appareil et l’occupation de sa licence.

## Décider une libération
1. Ouvrez la section des licences de l’entreprise, puis l’appareil à examiner.
2. Vérifiez l’entreprise, le numéro d’appareil, le motif, la dernière utilisation et l’historique. Identifiez le bon appareil physique.
3. Renseignez une [[ui.device.note]] expliquant votre décision.
4. Choisissez [[ui.device.approve_release]] ou [[ui.device.refuse_release]], puis confirmez votre identité.
5. Lisez le résultat et vérifiez à nouveau l’appareil et les licences occupées. L’entreprise reçoit la décision par e-mail.

Pendant une demande normale, l’appareil fonctionne et sa licence reste occupée. L’approbation la libère; le refus ne la libère pas. L’entreprise peut retirer une demande normale en attente dans Operations : vérifiez son état actuel avant de décider.

## Perte ou vol
Quand l’entreprise bloque un appareil perdu ou volé, l’accès cesse immédiatement mais la licence reste occupée pour examen. L’approbation libère cette licence. Refuser sa libération la laisse occupée; cela ne rend pas l’appareil bloqué sûr à réutiliser.

## Révoquer l’accès
Lorsque proposée, l’action [[ui.device.revoke]] arrête l’appareil choisi. Notez votre motif et confirmez votre identité. Identifiez soigneusement un poste partagé : plusieurs personnes peuvent être interrompues. Un blocage par l’entreprise ou une demande en attente n’est pas une révocation achevée par le personnel de Control.

## Exemple
Le propriétaire prévoit de passer de cinq à trois licences. Quatre appareils les occupent encore et une demande de retrait attend une décision. Examinez-la avant le renouvellement : la demande seule ne suffit pas. Si trop d’appareils restent, la réduction est annulée et le Propriétaire est averti.`,
es:`Control revisa todas las solicitudes de liberar una licencia Vixly. Ya no existe un cupo de liberaciones automáticas. Compruebe por separado el acceso del dispositivo y si sigue ocupando una licencia.

## Decidir una liberación
1. Abra la sección de licencias de la empresa y el dispositivo pendiente de revisión.
2. Compruebe la empresa, número, motivo, último uso e historial. Identifique el dispositivo físico correcto.
3. Escriba una [[ui.device.note]] que explique su decisión.
4. Seleccione [[ui.device.approve_release]] o [[ui.device.refuse_release]] y confirme su identidad.
5. Lea el resultado y vuelva a comprobar el dispositivo y las licencias ocupadas. La empresa recibe la decisión por correo.

Una solicitud normal pendiente permite que el dispositivo siga funcionando y ocupando su licencia. Aprobar libera la licencia; rechazar no. La empresa puede retirar una solicitud normal pendiente en Operations: compruebe el estado actual antes de decidir.

## Pérdida o robo
Cuando la empresa bloquea un dispositivo perdido o robado, el acceso termina inmediatamente pero la licencia sigue ocupada para revisión. Aprobar libera esa licencia. Rechazar su liberación la mantiene ocupada; no vuelve seguro reutilizar el dispositivo bloqueado.

## Revocar el acceso
Cuando se ofrece, [[ui.device.revoke]] detiene el dispositivo seleccionado mediante la acción del personal. Registre el motivo y confirme su identidad. Identifique bien un equipo compartido: puede interrumpir a varias personas. No describa un bloqueo de la empresa o una solicitud pendiente como una revocación ya realizada por Control.

## Ejemplo
El propietario programó pasar de cinco a tres licencias. Cuatro dispositivos aún las ocupan y hay una solicitud de retiro pendiente. Revísela antes de renovar: solicitar no basta para cumplir el objetivo. Si quedan demasiados dispositivos, la reducción se cancela y se avisa al Propietario.`});
write('Platform','commercial','subscriptions',{
 title:{en:'Change a company’s plan and licence quantity',fr:'Modifier le forfait et les licences d’une entreprise',es:'Cambiar el plan y las licencias de una empresa'},summary:{en:'Preview subscription changes, check when they apply and explain company payment and renewal rules.',fr:'Prévisualiser un changement et expliquer son application, le paiement et le renouvellement.',es:'Previsualice cambios y explique su aplicación, pago y renovación.'},order:20,permissions:['platform.subscriptions.view','platform.subscriptions.manage'],routes:['/subscriptions'],related:['company-page','licences-and-devices'],sources:['src/Platform/Vixly.Platform.Web/Features/Subscriptions/TenantSubscription.razor','src/Platform/Vixly.Platform.Web/Features/Subscriptions/TenantSubscriptionForm.razor','src/Platform/Vixly.Platform.Web/Features/Subscriptions/TenantLimits.razor','src/Platform/Vixly.Platform.Domain/Subscriptions/PlatformSubscription.cs']},
{en:`Use [[ui.subscriptions.section]] on the company's page to review or change its Vixly plan. Verify the company, current term, renewal date, licences bought and devices occupying licences before making a change.

## Preview a staff change
1. Choose [[ui.subscriptions.change]] where offered.
2. Select [[ui.subscriptions.plan]], [[ui.subscriptions.term]] and the total [[ui.subscriptions.licences]] required, rather than the number to add.
3. Choose [[ui.subscriptions.preview]]. Check the charge now, next-period amount and effective date. A quote is not a completed change.
4. Choose [[ui.subscriptions.confirm]] only after reviewing the result and complete any identity confirmation. Recheck the saved subscription.

An eligible upgrade or licence increase performed by Control applies through the staff workflow immediately. A decrease or term change is scheduled for renewal. Read the actual preview rather than promising a date from the plan name. Use [[ui.subscriptions.cancel_scheduled]] if the company should keep its existing arrangement instead.

## Changes requested in Operations
Company owners and administrators preview their own changes under Billing, plan and licences. An increase charged now waits for its invoice to be paid before the new capacity becomes usable. If unpaid by its due date, that change is cancelled. Another change cannot be requested while it awaits payment. Do not confuse this company flow with the staff change above.

## Reductions and limits
A scheduled reduction can be requested even while too many devices occupy licences. Those devices must actually be released before renewal; pending requests still count. If the target is not met, the reduction is cancelled, the current plan remains and the Owner is emailed.

If usage exceeds the licence limit in force, new licences and devices are restricted. At renewal, unused licences above the limit are dropped, while occupied licences remain billable. For example, with eight bought, six occupied and a limit of five, the renewed quantity is six. Check authorized company-specific limits before advising a customer; Operations displays the effective limit without its internal origin.`,
fr:`La section [[ui.subscriptions.section]] de l’entreprise permet d’examiner ou modifier son forfait Vixly. Vérifiez l’entreprise, la durée, le renouvellement, les licences achetées et les appareils qui les occupent.

## Prévisualiser une modification du personnel
1. Choisissez [[ui.subscriptions.change]] lorsque proposée.
2. Sélectionnez [[ui.subscriptions.plan]], [[ui.subscriptions.term]] et le total de [[ui.subscriptions.licences]] souhaité, pas le nombre à ajouter.
3. Choisissez [[ui.subscriptions.preview]]. Vérifiez le montant immédiat, celui de la prochaine période et la date d’effet. Une prévisualisation n’applique rien.
4. Après vérification, choisissez [[ui.subscriptions.confirm]] et confirmez votre identité si demandé. Vérifiez l’abonnement enregistré.

Une augmentation admissible effectuée par Control s’applique immédiatement par le processus du personnel. Une réduction ou un changement de durée attend le renouvellement. Fiez-vous à la prévisualisation, pas au nom du forfait. Utilisez [[ui.subscriptions.cancel_scheduled]] pour conserver l’arrangement actuel.

## Demandes dans Operations
Le propriétaire et les administrateurs prévisualisent leurs changements dans Facturation, forfait et licences. Une augmentation facturée immédiatement attend le paiement de sa facture avant de devenir utilisable. Sans paiement à l’échéance, le changement est annulé. Aucun autre changement ne peut être demandé pendant cette attente. Distinguez ce parcours de celui du personnel décrit ci-dessus.

## Réductions et limites
Une réduction peut être programmée même si trop d’appareils occupent encore des licences. Il faut réellement les libérer avant le renouvellement; les demandes en attente comptent toujours. Si la cible n’est pas atteinte, la réduction est annulée, le forfait actuel reste et le Propriétaire reçoit un e-mail.

Au-delà de la limite en vigueur, l’ajout de licences et d’appareils est restreint. Au renouvellement, les licences inutilisées dépassant la limite sont retirées, mais celles occupées restent facturables. Par exemple, huit achetées, six occupées et une limite de cinq donnent six licences renouvelées. Vérifiez les limites particulières autorisées avant de conseiller l’entreprise; Operations affiche la limite effective sans son origine interne.`,
es:`La sección [[ui.subscriptions.section]] de la empresa permite revisar o cambiar su plan Vixly. Compruebe la empresa, el plazo, la renovación, las licencias compradas y los dispositivos que las ocupan.

## Previsualizar un cambio del personal
1. Seleccione [[ui.subscriptions.change]] cuando se ofrezca.
2. Elija [[ui.subscriptions.plan]], [[ui.subscriptions.term]] y el total de [[ui.subscriptions.licences]] deseado, no la cantidad que quiere añadir.
3. Seleccione [[ui.subscriptions.preview]]. Revise el cargo inmediato, el importe del siguiente período y la fecha efectiva. La vista previa no aplica el cambio.
4. Tras revisarlo, seleccione [[ui.subscriptions.confirm]] y confirme su identidad si se solicita. Compruebe la suscripción guardada.

Un aumento admisible realizado por Control se aplica inmediatamente por el flujo del personal. Una reducción o cambio de plazo espera a la renovación. Consulte la vista previa; no prometa una fecha por el nombre del plan. Use [[ui.subscriptions.cancel_scheduled]] para mantener las condiciones actuales.

## Solicitudes desde Operations
El propietario y los administradores previsualizan sus cambios en Facturación, plan y licencias. Un aumento facturado ahora espera al pago de la factura antes de quedar utilizable. Si no se paga al vencer, el cambio se cancela. No pueden solicitar otro cambio mientras espera el pago. Distinga ese recorrido del cambio del personal descrito arriba.

## Reducciones y límites
Puede programarse una reducción aunque demasiados dispositivos sigan ocupando licencias. Deben liberarse realmente antes de renovar; las solicitudes pendientes siguen contando. Si no se cumple el objetivo, la reducción se cancela, continúa el plan actual y se avisa al Propietario.

Si se supera el límite vigente, se restringen nuevas licencias y dispositivos. Al renovar se eliminan las licencias sin uso que excedan el límite, pero las ocupadas siguen siendo facturables. Por ejemplo, ocho compradas, seis ocupadas y un límite de cinco dan seis licencias renovadas. Compruebe los límites particulares autorizados antes de aconsejar a la empresa; Operations muestra el límite efectivo sin su origen interno.`});
console.log('Updated Operations device guidance and added three localized Control licensing guides');
