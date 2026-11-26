// Authoring utility. Published Markdown is the source of truth after generation.
const fs = require('node:fs');
const path = require('node:path');
const root = path.resolve(__dirname,'../..');
const headings = {
 en:['Before you start','Steps','What happens next'],
 fr:['Avant de commencer','Étapes','Ce qui se passe ensuite'],
 es:['Antes de comenzar','Pasos','Qué sucede después']
};
const checks = {
 en:'Check the record number, warehouse and current state before acting. Use the values shown for this record; amounts, units and available choices depend on the company settings. If the record does not match the work in front of you, stop and find the correct one.',
 fr:'Vérifiez le numéro du dossier, l’entrepôt et son état actuel avant toute action. Utilisez les valeurs affichées pour ce dossier ; montants, unités et choix disponibles dépendent des réglages de l’entreprise. Si le dossier ne correspond pas au travail devant vous, arrêtez-vous et recherchez le bon dossier.',
 es:'Compruebe el número del registro, el almacén y su estado actual antes de actuar. Utilice los valores mostrados para ese registro; los importes, las unidades y las opciones disponibles dependen de la configuración de la empresa. Si el registro no corresponde al trabajo que tiene delante, deténgase y busque el correcto.'
};
const endings = {
 en:'Read the result after submitting. If the page reports a problem, correct the indicated information and check the current record before trying again. Keep the record number when handing the work to a colleague so they can review the same case.',
 fr:'Lisez le résultat après l’envoi. Si la page signale un problème, corrigez les informations indiquées et vérifiez le dossier actuel avant de réessayer. Conservez son numéro lors de la transmission du travail à un collègue afin qu’il puisse examiner le même cas.',
 es:'Lea el resultado después de enviar. Si la página indica un problema, corrija la información señalada y compruebe el registro actual antes de volver a intentarlo. Conserve su número cuando entregue el trabajo a un compañero para que pueda revisar el mismo caso.'
};
for (const group of process.argv.slice(2)) {
 const articles=JSON.parse(fs.readFileSync(path.resolve(__dirname,group),'utf8'));
 for(const lang of ['en','fr','es']) {
  const xml=fs.readFileSync(path.join(root,`src/Operations/Vixly.Operations.Resources/OperationsText${lang==='en'?'':'.'+lang}.resx`),'utf8');
  const decode=s=>s.replace(/&lt;/g,'<').replace(/&gt;/g,'>').replace(/&quot;/g,'"').replace(/&apos;/g,"'").replace(/&amp;/g,'&');
  const labels=Object.fromEntries([...xml.matchAll(/<data name="([^"]+)"[^>]*>\s*<value>([\s\S]*?)<\/value>/g)].map(m=>[m[1],decode(m[2])]));
  for(const a of articles){
   const c=a[lang], h=headings[lang];
   const resolve=s=>s.replace(/\[\[([^\]]+)\]\]/g,(_,key)=>{if(!labels[key])throw Error('Unknown label '+key);return '**'+labels[key]+'**';});
   const body=resolve(`${c[1]}\n\n## ${h[0]}\n${checks[lang]}\n\n## ${h[1]}\n${c[2].split('|').map((s,i)=>`${i+1}. ${s}`).join('\n')}\n\n## ${h[2]}\n${c[3]} ${endings[lang]}\n`);
   const file=path.join(root,`src/Operations/Vixly.Operations.Resources/Help/${lang}/${a.section}/${a.slug}.md`);
   if(fs.existsSync(file))throw Error('Refusing overwrite '+file);
   fs.mkdirSync(path.dirname(file),{recursive:true});
   const summary=c[1].split('. ')[0].replaceAll('{brandName}',{en:'your company',fr:'votre entreprise',es:'su empresa'}[lang]);
   fs.writeFileSync(file,`---\nslug: ${a.slug}\ntitle: ${c[0]}\nsummary: ${summary}.\nsection: ${a.section}\norder: ${a.order}\npermissions: [${a.permissions.join(', ')}]\nconditions: [${(a.conditions||[]).join(', ')}]\nroutes: [${a.routes.join(', ')}]\nrelated: [${(a.related||['workspace-at-a-glance']).join(', ')}]\nsources:\n${a.sources.map(s=>'  - src/Operations/'+s).join('\n')}\nupdated: 2026-11-11\nreview: ${lang==='en'?'ok':'needs-review'}\n---\n\n${body}`);
  }
 }
 console.log(`${articles.length} guides written in en/fr/es from ${group}`);
}
