const fs=require('node:fs'),path=require('node:path');
const root=path.resolve(__dirname,'../..');
const walk=p=>fs.readdirSync(p,{withFileTypes:true}).flatMap(e=>e.isDirectory()?walk(path.join(p,e.name)):[path.join(p,e.name)]);
const topics=JSON.parse(fs.readFileSync(path.join(__dirname,'topics.json'),'utf8'));
for(const lang of ['en','fr','es']){
 const files=walk(path.join(root,'src/Operations/Vixly.Operations.Resources/Help',lang));
 for(const topic of topics){const file=files.find(f=>path.basename(f)===topic.slug+'.md');const text=fs.readFileSync(file,'utf8');const heading={en:'On this screen',fr:'Sur cet écran',es:'En esta pantalla'}[lang];const next=text.replace(new RegExp('(## '+heading+'\\n)[\\s\\S]*?(?=\\n\\n\\[!\\[)'),(_,h)=>h+topic[lang]);if(next!==text)fs.writeFileSync(file,next);}
}
