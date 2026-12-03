const fs=require('node:fs'),path=require('node:path');
const root=path.resolve(__dirname,'../..');
const walk=p=>fs.readdirSync(p,{withFileTypes:true}).flatMap(e=>e.isDirectory()?walk(path.join(p,e.name)):[path.join(p,e.name)]);
const changes=[
 ['routes: [/staff/settings/api]','routes: [/staff/settings/api/]'],
 ['routes: [/staff/settings/messages]','routes: [/staff/settings/messages/]'],
 ['Select only packages physically being handed over. Check each parcel ID against its label.','The release covers the ready parcels shown at this warehouse. Check every parcel ID against its physical label before handing them over.'],
 ['Sélectionnez seulement les colis physiquement remis. Comparez chaque identifiant à l’étiquette.','La remise couvre les colis prêts affichés dans cet entrepôt. Comparez chaque identifiant à son étiquette physique avant remise.'],
 ['Seleccione solo paquetes físicamente entregados. Compare cada identificador con su etiqueta.','La entrega comprende los paquetes listos mostrados en ese almacén. Compare cada identificador con su etiqueta física antes de entregarlos.']
];
for(const file of walk(path.join(root,'src/Operations/Vixly.Operations.Resources/Help')).filter(f=>/\/(api-and-webhooks|text-messages|pickup-counter)\.md$/.test(f.replaceAll('\\','/')))){
 let s=fs.readFileSync(file,'utf8');for(const [a,b]of changes)s=s.replaceAll(a,b);fs.writeFileSync(file,s);
}
for(const lang of ['en','fr','es'])for(const file of walk(path.join(root,'src/Operations/Vixly.Operations.Resources/Help',lang)).filter(f=>f.endsWith('.md'))){
 const text=fs.readFileSync(file,'utf8');
 const next=text.replace(/^summary: (.+)$/m,(_,s)=>'summary: '+s.replaceAll('{brandName}',{en:'your company',fr:'votre entreprise',es:'su empresa'}[lang]));
 if(text!==next)fs.writeFileSync(file,next);
}
for(const name of ['CaptureProgram','CaptureCompletionScenes','CapturePaymentData','CaptureReviewExport']){
 const file=path.join(__dirname,name+'.cs');fs.writeFileSync(file,'\uFEFF'+fs.readFileSync(file,'utf8').replace(/^\uFEFF/,'').replace(/\r?\n/g,'\r\n'));
}
for(const relative of ['tests/Operations/Vixly.Operations.Web.Tests/OperationsHelpCompletionTests.cs','tests/Operations/Vixly.Operations.Web.Tests/OperationsHelpTestCatalogue.cs','src/Operations/Vixly.Operations.Web/Features/Help/OperationsSetupHelpTopics.cs']){
 const file=path.join(root,relative);let s=fs.readFileSync(file,'utf8').replace(/^\uFEFF/,'').replaceAll('"/staff/settings/api"','"/staff/settings/api/"').replaceAll('"/staff/settings/messages"','"/staff/settings/messages/"');fs.writeFileSync(file,'\uFEFF'+s.replace(/\r?\n/g,'\r\n'));
}
