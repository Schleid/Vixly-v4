const fs=require('node:fs'),path=require('node:path');
const root=path.resolve(__dirname,'../..');
const walk=p=>fs.readdirSync(p,{withFileTypes:true}).flatMap(e=>e.isDirectory()?walk(path.join(p,e.name)):[path.join(p,e.name)]);
const files=walk(path.join(root,'src/Operations/Vixly.Operations.Resources/Help/en')).filter(f=>f.endsWith('.md'));
const labels=Object.fromEntries([...fs.readFileSync(path.join(root,'src/Operations/Vixly.Operations.Resources/OperationsText.resx'),'utf8').matchAll(/<data name="([^"]+)"[^>]*>\s*<value>([\s\S]*?)<\/value>/g)].map(m=>[m[1],m[2]]));
const result=files.map(file=>{const text=fs.readFileSync(file,'utf8'),slug=text.match(/^slug: (.+)$/m)[1],sources=[...text.matchAll(/^  - (.+)$/gm)].map(m=>m[1]);return {slug,words:text.split('---')[2].split(/\s+/).length,article:file.replace(root+path.sep,''),body:text.split('---')[2],sources:sources.map(source=>{const s=fs.readFileSync(path.join(root,source),'utf8');return {path:source,forms:[...s.matchAll(/<form[\s\S]*?<\/form>/g)].map(m=>m[0]),parameters:[...s.matchAll(/\[Parameter[^\]]*\][\s\S]*?(?:\n|\r\n)/g)].map(m=>m[0]),labels:[...new Set([...s.matchAll(/"(ui\.[^"]+)"/g)].map(m=>m[1]))].map(k=>({key:k,value:labels[k]}))};})};});
fs.writeFileSync(path.join(root,'artifacts/operations-help-v2/workflow-source-audit.json'),JSON.stringify(result,null,2));
for(const a of result)console.log(a.slug+' | '+a.words+' | '+a.sources.filter(s=>s.path.endsWith('.razor')).map(s=>path.basename(s.path)).join(', '));
