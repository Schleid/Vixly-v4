// Publishes measured browser-document crops with numbered control annotations.
const fs=require('node:fs/promises'),path=require('node:path'),crypto=require('node:crypto'),sharp=require('sharp');
const root=path.resolve(__dirname,'../..'),input=path.join(root,'artifacts/operations-help-v2/workflow-captures');
const output=path.join(root,'src/Operations/Vixly.Operations.Web/wwwroot/help/media/operations-v2');
const walk=async p=>(await Promise.all((await fs.readdir(p,{withFileTypes:true})).map(e=>e.isDirectory()?walk(path.join(p,e.name)):path.join(p,e.name)))).flat();
const xml=s=>s.replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('"','&quot;');
(async()=>{
 const manifest={version:2,captured:'2026-11-11',capture:'sandbox browser document; fictional populated real components',images:[]};
 for(const language of ['en','fr','es']){
  const captures=JSON.parse(await fs.readFile(path.join(input,'captures-'+language+'.json'),'utf8')).filter(c=>c.slug!=='credit-notes-decision');
  const articles=await walk(path.join(root,'src/Operations/Vixly.Operations.Resources/Help',language));
  for(const c of captures){
   const {x,y,width,height}=c.crop;
   const crop={left:x,top:y,width,height};
   const raw=await sharp(path.join(input,language+'-'+c.slug+'.png')).extract(crop).toBuffer();
   let svg=`<svg xmlns="http://www.w3.org/2000/svg" width="${width}" height="${height}"><defs><marker id="a" markerWidth="7" markerHeight="7" refX="6" refY="3" orient="auto"><path d="M0,0 L6,3 L0,6" fill="#be123c"/></marker></defs>`;
   c.targets.forEach((t,i)=>{let bx=t.x-x,by=t.y-y,cx=Math.max(15,bx-28),cy=by+t.height/2;
    svg+=`<rect x="${bx-2}" y="${by-2}" width="${t.width+4}" height="${t.height+4}" rx="4" fill="none" stroke="#be123c" stroke-width="2"/><path d="M${cx+11},${cy} L${bx-3},${cy}" stroke="#be123c" stroke-width="2" marker-end="url(#a)"/><circle cx="${cx}" cy="${cy}" r="11" fill="#be123c" stroke="white" stroke-width="2"/><text x="${cx}" y="${cy+4}" text-anchor="middle" fill="white" font-size="12" font-weight="700" font-family="Arial">${i+1}</text>`;});
   const bytes=await sharp(raw).composite([{input:Buffer.from(svg+'</svg>')}]).png().toBuffer();
   const file=language+'-'+c.slug+'.png';await fs.writeFile(path.join(output,file),bytes);
   manifest.images.push({file,language,slug:c.slug,scene:c.scene,page:new URL(c.page).pathname,crop:c.crop,fixture:'build/OperationsHelpCapture',shell:'capture-only; original task controls unchanged',marked:c.targets.map(t=>t.selector),labels:c.targets.map(t=>t.label),sha256:crypto.createHash('sha256').update(bytes).digest('hex')});
  }
  for(const article of articles.filter(f=>f.endsWith('.md'))){
   const slug=path.basename(article,'.md'),c=captures.find(c=>c.slug===slug);if(!c)throw Error('No illustration: '+slug);
   let text=(await fs.readFile(article,'utf8')).replace(/\r\n/g,'\n').replace(/\n## (On this screen|Sur cet écran|En esta pantalla)[\s\S]*$/,'').trimEnd();
   const heading={en:'On this screen',fr:'Sur cet écran',es:'En esta pantalla'}[language];
   const note={en:'Fictional example on the actual application controls. Options depend on the record and your access. Select the image to enlarge.',fr:'Exemple fictif dans les commandes réelles de l’application. Les options dépendent du dossier et de vos accès. Sélectionnez l’image pour l’agrandir.',es:'Ejemplo ficticio en los controles reales de la aplicación. Las opciones dependen del registro y de su acceso. Seleccione la imagen para ampliarla.'}[language];
   const images=[c];if(slug==='counter-drop-off')images.push(captures.find(c=>c.slug==='counter-drop-off-parcels'));
   if(slug==='receive-packages-at-the-dock')images.push(captures.find(c=>c.slug==='receive-packages-at-the-dock-scan'));
   for(let i=0;i<images.length;i++){const item=images[i],image='/help/media/operations-v2/'+language+'-'+item.slug+'.png';
    const title=text.match(/^title: (.+)$/m)[1];
    text+=`\n\n## ${heading}${i?' — 2':''}\n${item.targets.map((t,j)=>`${j+1}. ${t.label.replaceAll('*','').replaceAll('[','').replaceAll(']','')}`).join('; ')}.\n\n[![${xml(title)}](${image})](${image})\n\n${note}`;
   }
   if(language!=='en')text=text.replace(/^review: .+$/m,'review: needs-review');
   await fs.writeFile(article+'.help-tmp',text+'\n');
   await fs.rename(article+'.help-tmp',article);
  }
 }
 await fs.writeFile(path.join(output,'manifest.json'),JSON.stringify(manifest,null,2)+'\n');
 console.log(manifest.images.length+' measured localized illustrations published');
})().catch(e=>{console.error(e);process.exitCode=1;});
