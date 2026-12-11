// Applies reviewed task-specific details; preserves metadata and existing instructions.
const fs=require('node:fs'),path=require('node:path');
const root=path.resolve(__dirname,'../..');
const walk=p=>fs.readdirSync(p,{withFileTypes:true}).flatMap(e=>e.isDirectory()?walk(path.join(p,e.name)):[path.join(p,e.name)]);
const headings={en:['Worked example','If the next action is unavailable'],fr:['Exemple concret','Si l’action suivante est indisponible'],es:['Ejemplo práctico','Si la siguiente acción no está disponible']};
const oldEnd={en:'Read the result after submitting. If the page reports a problem, correct the indicated information and check the current record before trying again. Keep the record number when handing the work to a colleague so they can review the same case.',fr:'Lisez le résultat après l’envoi. Si la page signale un problème, corrigez les informations indiquées et vérifiez le dossier actuel avant de réessayer. Conservez son numéro lors de la transmission du travail à un collègue afin qu’il puisse examiner le même cas.',es:'Lea el resultado después de enviar. Si la página indica un problema, corrija la información señalada y compruebe el registro actual antes de volver a intentarlo. Conserve su número cuando entregue el trabajo a un compañero para que pueda revisar el mismo caso.'};
const rows=process.argv.slice(2).flatMap(f=>JSON.parse(fs.readFileSync(path.join(__dirname,f),'utf8')));
for(const lang of ['en','fr','es']){
 const files=walk(path.join(root,'src/Operations/Vixly.Operations.Resources/Help',lang));
 for(const row of rows){const file=files.find(f=>path.basename(f)===row.slug+'.md');if(!file)throw Error(row.slug);
 let s=fs.readFileSync(file,'utf8').replaceAll(oldEnd[lang],'');
 const before={en:'Before you start',fr:'Avant de commencer',es:'Antes de comenzar'}[lang];
 const step={en:'Steps',fr:'Étapes',es:'Pasos'}[lang];
 const generic={en:'Check the record number, warehouse and current state before acting.',fr:'Vérifiez le numéro du dossier, l’entrepôt et son état actuel avant toute action.',es:'Compruebe el número del registro, el almacén y su estado actual antes de actuar.'}[lang];
 const start=s.indexOf('## '+before+'\n'+generic);if(start>=0){const end=s.indexOf('## '+step,start);s=s.slice(0,start)+s.slice(end);}
 const image=s.search(/\n## (On this screen|Sur cet écran|En esta pantalla)/);let illustration='';if(image>=0){illustration=s.slice(image);s=s.slice(0,image);}
 const section='## '+headings[lang][0];
 if(s.includes(section))s=s.slice(0,s.indexOf(section));
 const copy=row[lang];
 if(copy.replace)s=s.slice(0,s.indexOf('\n---\n',4)+5)+'\n'+copy.replace+'\n';
 s=s.trimEnd()+`\n\n## ${headings[lang][0]}\n${copy.example}\n\n## ${headings[lang][1]}\n${copy.problem}\n`+illustration;
 if(lang!=='en')s=s.replace(/^review: .+$/m,'review: needs-review');
 fs.writeFileSync(file,s.replace(/\r\n/g,'\n'));
 }
}
console.log(rows.length+' task-specific revisions applied in all languages');
