// Adds numbered SVG marks to page-only screenshots exported by the sandbox browser.
// Input geometry is read from the rendered controls; no application UI is redrawn.
const fs = require('node:fs/promises');
const path = require('node:path');
const crypto = require('node:crypto');
const sharp = require('sharp');

(async () => {
  const input = path.resolve(process.argv[2]);
  const output = path.resolve(__dirname, '../../src/Customer/Vixly.Customer.Web/wwwroot/help/media/v2');
  const captures = JSON.parse(await fs.readFile(path.join(input, 'announcement-geometry.json'), 'utf8'));
  const manifestPath = path.join(output, 'manifest.json');
  const manifest = JSON.parse(await fs.readFile(manifestPath, 'utf8'));
  for (const capture of captures) {
    const file = `${capture.language}-announce.png`;
    const image = sharp(path.join(input, `${capture.language}-announce.jpg`));
    const { width, height } = await image.metadata();
    let svg = `<svg xmlns="http://www.w3.org/2000/svg" width="${width}" height="${height}"><defs><marker id="arrow" markerWidth="8" markerHeight="8" refX="6" refY="3" orient="auto"><path d="M0,0 L6,3 L0,6" fill="#be123c"/></marker></defs>`;
    capture.targets.forEach((box, index) => {
      const fromLeft = box.x >= 64;
      const cx = fromLeft ? box.x - 34 : box.x + 24;
      const cy = fromLeft ? box.y + Math.min(box.height / 2, 40) : Math.max(22, box.y - 27);
      const tx = fromLeft ? box.x - 6 : cx;
      const ty = fromLeft ? cy : box.y - 6;
      svg += `<rect x="${box.x-5}" y="${box.y-5}" width="${box.width+10}" height="${box.height+10}" rx="7" fill="none" stroke="#be123c" stroke-width="3"/><path d="M${cx},${cy} L${tx},${ty}" stroke="#be123c" stroke-width="3" fill="none" marker-end="url(#arrow)"/><circle cx="${cx}" cy="${cy}" r="16" fill="#be123c" stroke="white" stroke-width="2"/><text x="${cx}" y="${cy+5}" fill="white" text-anchor="middle" font-size="15" font-weight="700" font-family="Arial,sans-serif">${index+1}</text>`;
    });
    const bytes = await image.composite([{input:Buffer.from(svg+'</svg>')}]).png().toBuffer();
    await fs.writeFile(path.join(output, file), bytes);
    Object.assign(manifest.images.find(item => item.file === file), {
      captured: '2026-11-11', capture: 'sandbox browser document only', viewport: capture.viewport,
      marked: capture.targets.map(item => item.selector), sha256: crypto.createHash('sha256').update(bytes).digest('hex')
    });
    console.log(`Annotated ${file}`);
  }
  manifest.refreshed = '2026-11-11';
  await fs.writeFile(manifestPath, JSON.stringify(manifest, null, 2)+'\n');
})().catch(error => { console.error(error); process.exitCode = 1; });
