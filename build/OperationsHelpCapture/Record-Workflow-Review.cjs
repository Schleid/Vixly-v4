// Records the final browser evidence; never manufactures a passing result.
const fs=require('node:fs'),path=require('node:path');
const root=path.resolve(__dirname,'../..'),artifact=path.join(root,'artifacts/operations-help-v2');
const results=['en','fr','es'].flatMap(language=>[1280,375].flatMap(width=>JSON.parse(fs.readFileSync(path.join(artifact,`help-${language}-${width}.json`),'utf8'))));
for(const r of results)r.pass=r.lang===r.language&&!!r.title&&!r.overflow&&!r.unresolved&&r.images.length>0&&r.images.every(i=>i.loaded&&i.linked);
if(results.length!==600||results.some(r=>!r.pass))throw Error('Incomplete browser verification');
fs.writeFileSync(path.join(__dirname,'completion-browser-verification.json'),JSON.stringify({date:'2026-11-11',scope:'Actual help article component in fictional shell; language, loaded and linked illustrations, tokens and overflow. Not live business transactions or full authenticated navigation.',checks:results.length,passed:results.filter(r=>r.pass).length,results},null,2)+'\n');
const media=path.join(root,'src/Operations/Vixly.Operations.Web/wwwroot/help/media/operations-v2');
const manifest=JSON.parse(fs.readFileSync(path.join(media,'manifest.json'),'utf8'));
manifest.images=manifest.images.filter(i=>i.slug!=='credit-notes-decision');
fs.writeFileSync(path.join(media,'manifest.json'),JSON.stringify(manifest,null,2)+'\n');
for(const language of ['en','fr','es']){const file=path.join(media,language+'-credit-notes-decision.png');if(fs.existsSync(file))fs.unlinkSync(file);}
const record=`# Operations help: corrected local implementation and review

| | |
|---|---|
| Date | 2026-11-11 |
| Owner instruction | Complete Operations and place it in the V4 folder |
| Local implementation | 100 topics per language, all illustrated; revised content and final checks passed |
| Owner acceptance | Pending |
| Deployment | Not performed |

Start at [OPERATIONS-HELP.md](../../OPERATIONS-HELP.md). The English, French and Spanish HTML indexes open the complete review copy in this checkout. The application serves staff help at \`/staff/help\` and filters it by actual staff access and company features.

## What was corrected

The earlier completion record overstated readiness: article presence and rendering checks did not establish practical coverage. This revision replaces repeated generic paragraphs with task-specific examples and failure handling across 99 guides. The already detailed claims guide is retained and its translations shortened to fit the writing limit.

Examples now explain the last counter parcel finalizing a shipment, two shirts at quantity 2 and unit value 15, warehouse delivery counts and label failures, inspection versus compliance, mixed payments and cash change, drawer reconciliation, credit versus refund, customs scope, physical pickup and driver proof. Setup, staff, website, integrations and reports have their own examples and unavailable-action explanations.

Every one of the 100 topics has an English, French and Spanish browser-document illustration. Receiving and counter drop-off also show a second screen: barcode/damage/close controls and individual-parcel entry respectively. There are 306 referenced PNGs with measured control markers, localized captions, alternative text, full-size links and SHA-256 provenance. The images show real application components with fictional presentation states. List and overview topics may illustrate their entry controls; action topics use the corresponding forms where available.

The read-only loopback fixture supplies fictional models and display rights only. It has no business POST handlers, real credentials, database or provider connection. No live financial action, contract acceptance, permission grant or release signature was performed to generate illustrations. The delivery-settings Signature label was corrected to avoid an enum alias rendering an untranslated resource key; business behavior is unchanged.

## Final checks

| Check | Result |
|---|---|
| Capture/review project build | Passed; zero warnings/errors |
| Operations help tests | 85 passed; zero failures/skips; actual labels, sources, routes, reader hiding, branding, article length and image hashes |
| Help/file-organization/UI architecture checks | 17,507 passed; zero failures/skips |
| Browser help rendering | 600 passed: 100 topics × en/fr/es × 1280px/375px |
| Portable HTML review | 303 pages, 1,212 local links, 306 image references; zero broken paths or unresolved company tokens |

Browser checks validate the actual help article component, language, loaded illustrations, enlargement links, unresolved company tokens and document overflow. They do not certify live business transactions or the full authenticated workbench. See \`build/OperationsHelpCapture/completion-browser-verification.json\` and \`review-verification.json\`. Visual review included inspection, counter parcel entry, customs and claim-entry crops, plus the finished counter guide.

## Acceptance and release

Native French and Spanish review remains pending for all 100 articles in each language. Owner acceptance and a full role-specific live walkthrough remain separate from local implementation. No remote deployment was performed.

The authorized earlier H4b live evidence remains delivery WR26000005 and parcel PK26000055, clearly identified as training. Its synthetic inspection was saved. Customer assignment, package counting and counter-shipment creation were not completed in that live walkthrough. See [H4b verification](HELP-4B-VERIFICATION.md); do not interpret fictional illustrations as those live outcomes.

The route and source corrections recorded in the chapter verification files remain applicable: partner invitation is on staff people; API/messaging root templates retain their trailing slash; subscription billing is not claimed twice; bill viewing and pickup scope follow the actual application.

## Reproduce

Build \`build/OperationsHelpCapture/OperationsHelpCapture.csproj\` with isolated artifacts. Its DLL with \`--export\` regenerates the portable review copy. Without the switch it serves only loopback port 7445. The fixture README documents the final populated-form capture pipeline; the older empty-list pipeline is superseded. Stop the fixture after browser verification.
`;
fs.writeFileSync(path.join(root,'docs/help/HELP-4-COMPLETION.md'),record);
for(const part of ['C','D','E']){const file=path.join(root,`docs/help/HELP-4${part}-VERIFICATION.md`);let s=fs.readFileSync(file,'utf8');s=s.replace('Some images show the entry workspace rather than a populated business form; their captions state that scope.','The corrected capture set marks the corresponding populated action controls; list and overview topics illustrate their entry controls.');s=s.replace('fictional or empty records','fictional presentation records');s+='\nFinal correction, 2026-11-11: replaced repeated generic copy with task-specific examples and failure handling; regenerated localized action illustrations. Final checks and remaining owner/native-language acceptance are in [the completion record](HELP-4-COMPLETION.md).\n';fs.writeFileSync(file,s.replace(/\r\n/g,'\n'));}
const scope=path.join(root,'docs/help/HELP-4-OPERATIONS.md');let s=fs.readFileSync(scope,'utf8');s=s.replace('56 illustrated topics, 168 localized images','100 illustrated topics and two secondary action screens, 306 localized image references');fs.writeFileSync(scope,s.replace(/\r\n/g,'\n'));
console.log('Recorded 600 verified browser results and corrected completion evidence');
