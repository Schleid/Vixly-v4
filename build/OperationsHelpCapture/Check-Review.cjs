const fs=require('node:fs'),path=require('node:path');
const root=path.resolve(__dirname,'../..');
const problems=[];let pages=0,links=0,images=0;
for(const language of ['en','fr','es']){
 const folder=path.join(root,'docs/help/operations-preview',language);
 const files=fs.readdirSync(folder).filter(f=>f.endsWith('.html'));
 const countArticles=p=>fs.readdirSync(p,{withFileTypes:true}).reduce((n,e)=>n+(e.isDirectory()?countArticles(path.join(p,e.name)):e.name.endsWith('.md')?1:0),0);
 const expected=countArticles(path.join(root,'src/Operations/Vixly.Operations.Resources/Help',language));
 if(files.length!==expected+1)problems.push(language+': expected index plus '+expected+' articles');
 for(const name of files){pages++;const file=path.join(folder,name),html=fs.readFileSync(file,'utf8');
  if(html.includes('{brandName}')||html.includes('{portalAddress}'))problems.push(file+': unresolved company token');
  for(const m of html.matchAll(/\b(href|src)="([^"]+)"/g)){const url=m[2].replaceAll('&amp;','&');if(url.startsWith('/')||url.startsWith('#')||/^[a-z]+:/i.test(url))continue;
   links++;const target=path.resolve(folder,decodeURIComponent(url.split('#')[0]));if(!target.startsWith(root+path.sep)||!fs.existsSync(target))problems.push(name+': missing local target '+url);if(m[1]==='src')images++;
  }
 }
}
const result={pages,links,images,problems};fs.writeFileSync(path.join(__dirname,'review-verification.json'),JSON.stringify(result,null,2)+'\n');console.log(JSON.stringify(result));if(problems.length)process.exitCode=1;
