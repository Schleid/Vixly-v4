// Annotates actual sandbox-browser control crops. Does not redraw application controls.
const fs = require('node:fs/promises');
const path = require('node:path');
const crypto = require('node:crypto');
const sharp = require('sharp');
(async () => {
  const input = path.resolve(process.argv[2]);
  const output = path.resolve(__dirname, '../../src/Operations/Vixly.Operations.Web/wwwroot/help/media/operations-v2');
  await fs.mkdir(output, {recursive:true});
  const captures = JSON.parse(await fs.readFile(path.join(input, 'captures.json'), 'utf8'));
  const topics = JSON.parse(await fs.readFile(path.join(__dirname,'topics.json'),'utf8'));
  const manifest = {version:2, captured:'2026-11-11', capture:'sandbox browser fictional component pages only', images:[]};
  for (const capture of captures) {
   for (const topic of topics.filter(item=>item.scene===capture.scene)) {
    const raw = path.join(input, `${capture.language}-${capture.scene}.jpg`);
    const crop = {left:capture.crop.x,top:capture.crop.y,width:capture.crop.width,height:capture.crop.height};
    const cropped = await sharp(raw).extract(crop).toBuffer();
    const {width, height} = await sharp(cropped).metadata();
    const targets = topic.selectors?.length ? topic.selectors.map(selector=>{
      const target=capture.targets.find(t=>t.selector===selector);
      if(!target) throw Error(`Missing marked control ${capture.scene}: ${selector}`);
      return target;
    }) : topic.marks.map(index=>capture.targets[index]);
    const top = 0;
    let svg = `<svg xmlns="http://www.w3.org/2000/svg" width="${width}" height="${height+top}"><defs><marker id="arrow" markerWidth="7" markerHeight="7" refX="6" refY="3" orient="auto"><path d="M0,0 L6,3 L0,6" fill="#be123c"/></marker></defs>`;
    targets.forEach((box, i) => {
      const left = box.x < 100;
      const x = left ? Math.max(13,box.x-22) : Math.min(width-14,box.x+box.width/2);
      const y = left ? box.y+box.height/2 : Math.max(13,box.y-22);
      const tx = left ? box.x-4 : x;
      const ty = left ? y : box.y-4;
      svg += `<rect x="${Math.max(1,box.x-2)}" y="${box.y-2}" width="${Math.min(box.width+4,width-box.x-1)}" height="${box.height+4}" rx="5" fill="none" stroke="#be123c" stroke-width="2"/><path d="M${x},${y} L${tx},${ty}" fill="none" stroke="#be123c" stroke-width="2" marker-end="url(#arrow)"/><circle cx="${x}" cy="${y}" r="11" fill="#be123c" stroke="white" stroke-width="2"/><text x="${x}" y="${y+4}" fill="white" text-anchor="middle" font-size="12" font-weight="700" font-family="Arial,sans-serif">${i+1}</text>`;
    });
    const bytes = await sharp(cropped).extend({top,bottom:0,left:0,right:0,background:'#ffffff'}).composite([{input:Buffer.from(svg+'</svg>')}]).png().toBuffer();
    const file = `${capture.language}-${topic.slug}.png`;
    await fs.writeFile(path.join(output,file),bytes);
    manifest.images.push({file,language:capture.language,slug:topic.slug,scene:capture.scene,page:new URL(capture.page).pathname,crop:capture.crop,
      fixture:'build/OperationsHelpCapture',shell:'capture-only; original task controls unchanged',
      marked:targets.map(t=>t.selector),sha256:crypto.createHash('sha256').update(bytes).digest('hex')});
   }
  }
  await fs.writeFile(path.join(output,'manifest.json'),JSON.stringify(manifest,null,2)+'\n');
  console.log(`${manifest.images.length} localized control illustrations written`);
})().catch(error=>{console.error(error);process.exitCode=1;});
