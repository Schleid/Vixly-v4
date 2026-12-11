const fs=require('node:fs'),path=require('node:path');
const root=path.resolve(__dirname,'../..');
const audit=JSON.parse(fs.readFileSync(path.join(root,'artifacts/operations-help-v2/workflow-source-audit.json'),'utf8'));
const walk=p=>fs.readdirSync(p,{withFileTypes:true}).flatMap(e=>e.isDirectory()?walk(path.join(p,e.name)):[path.join(p,e.name)]);
const components=walk(path.join(root,'src/Operations/Vixly.Operations.Web/Components')).filter(f=>f.endsWith('.razor'));
const overrides={
 'receive-packages-at-the-dock':'ScanPage','inspection-station':'InspectionPage','inspection-queue':'InspectionWorkPage',
 'unidentified-packages':'ParcelPage','parcels':'ParcelPage','print-labels':'LabelsToPrintPage','stock-counts':'StockCountPage',
 'missing-package-reports':'TicketPage','counter-drop-off':'CounterCustomerPage','customers':'CustomerPage',
 'take-a-payment':'CashierInvoicePage','cash-drawers':'CashDrawerPage','invoices':'InvoicePage','credit-notes-and-voids':'InvoicePage','refunds':'InvoicePage',
 'credit-accounts':'CreditAccountPage','supply-discounts':'CounterSuppliesPanel','bills-and-vendors':'BillPage',
 'bundles':'BundlePage','fill-a-bundle':'FillBundlePage','repack-boxes':'RepackBoxPage','dispatches':'DispatchPage',
 'dispatch-documents':'DispatchPage','events':'EventTimelinePage','receive-an-arrival':'ArrivalPage','customs':'ArrivalPage',
 'arrival-discrepancies':'ArrivalPage','pickup-counter':'PickupReleaseForm','plan-deliveries':'DeliveriesPage','drive-a-route':'DeliveryStopForms',
 'manage-a-staff-account':'StaffMemberPage','licences-and-devices':'DeviceDetailPage','roles-and-warehouses':'RoleFormPage',
 'scheduled-reports':'ReportPage','reports':'ReportPage','printers':'PrintersPage','customers-mailbox':'WarehouseFormPage',
 'support-calls':'SupportPage','website-marketing':'SiteEditorPage','customer-reviews':'SiteTestimonialsPage',
 'plan-shipments':'BillingPage','ticket-desk':'TicketPage','company-shipments':'CounterShipmentPage'
};
const extras=[{slug:'counter-drop-off-parcels',component:'CounterShipmentPage',title:{en:'Enter each box at the counter',fr:'Saisir chaque carton au comptoir',es:'Introducir cada caja en mostrador'}},
 {slug:'credit-notes-decision',component:'InvoicePage',title:{en:'Decide another person’s credit request',fr:'Décider une demande d’avoir',es:'Decidir una solicitud de crédito'}}];
const specs=audit.map(a=>{let component=overrides[a.slug]||path.basename(a.sources.find(s=>s.path.endsWith('.razor')).path,'.razor');const title={};for(const l of ['en','fr','es']){const f=a.article.replace('Help\\en\\','Help\\'+l+'\\').replace('Help/en/','Help/'+l+'/');title[l]=fs.readFileSync(path.join(root,f),'utf8').match(/^title: (.+)$/m)[1];}return{slug:a.slug,component,title};}).concat(extras);
for(const s of specs){const file=components.find(f=>path.basename(f)===s.component+'.razor');if(!file)throw Error(s.component);const src=fs.readFileSync(file,'utf8');s.source=path.relative(root,file).replaceAll('\\','/');s.bare=!src.includes('<EditorShell')&&!src.includes('<html');}
fs.writeFileSync(path.join(__dirname,'workflow-scenes.json'),JSON.stringify(specs,null,2)+'\n');
console.log(specs.length+' real task-form scenes');
