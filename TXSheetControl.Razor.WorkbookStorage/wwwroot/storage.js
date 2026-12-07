const status=document.getElementById('status');const buttons=[...document.querySelectorAll('button')];
async function run(action){buttons.forEach(b=>b.disabled=true);try{const editor=TXTextControl.TXSheetControl.getControl('spread');await editor.ready;await action(editor);}catch(error){status.textContent='Operation failed. '+error.message;}finally{buttons.forEach(b=>b.disabled=false);}}
async function reopen(editor){const response=await fetch('?handler=Workbook',{cache:'no-store'});if(!response.ok)throw new Error('Stored workbook could not be read.');const result=await editor.load(await response.arrayBuffer(),TXTextControl.TXSheetControl.StreamType.SpreadsheetML);status.textContent='Stored XLSX loaded · '+result.warnings.length+' import warnings';}
document.addEventListener('txsheetcontrolready',event=>{if(event.target.id==='spread')void run(reopen);});
document.addEventListener('txsheetcontrolerror',event=>{status.textContent=String(event.detail?.message??event.detail);});
document.getElementById('reopen').onclick=()=>run(reopen);
document.getElementById('edit').onclick=()=>run(async editor=>{const sheet=editor.workbook.sheets.at(0);sheet.cell('D5').setValue(Number(sheet.cell('D5').value)+1);status.textContent='Unsaved changes · Total: '+sheet.cell('F10').displayText;});
document.getElementById('save').onclick=()=>run(async editor=>{
 status.textContent='Saving…';
 const bytes=await editor.save(TXTextControl.TXSheetControl.StreamType.SpreadsheetML);
 const token=document.querySelector('input[name="__RequestVerificationToken"]').value;
 const response=await fetch('?handler=Save',{method:'POST',headers:{'Content-Type':'application/octet-stream','X-CSRF-TOKEN':token},body:bytes});
 if(!response.ok)throw new Error('The server rejected the save ('+response.status+'). Your browser edits are still available.');
 const result=await response.json();status.textContent='Saved · '+result.bytes.toLocaleString()+' bytes · '+new Date(result.savedAt).toLocaleTimeString();
});
