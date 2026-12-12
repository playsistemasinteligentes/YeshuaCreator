import { apiFetch, getApiErrorMessage } from '/spa/scripts/ServicesGlobal/apiFetch.js?v=20261028-cadastros01';

const escape=value=>String(value??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const normalize=value=>Array.isArray(value)?value.map(normalize):value&&typeof value==='object'?Object.fromEntries(Object.entries(value).map(([k,v])=>[k[0].toLowerCase()+k.slice(1),normalize(v)])):value;
const destinations={Prontuario:'prontuario',QueixaPrincipal:'queixaPrincipal',RegistroDocumental:'registroDocumental',
    ObjetivosCurtoPrazo:'objetivosCurtoPrazo',ObjetivosLongoPrazo:'objetivosLongoPrazo',ExerciciosTarefasSugeridas:'exerciciosTarefasSugeridas',
    EncaminhamentoOutrosProfissionais:'encaminhamentoOutrosProfissionais',FrequenciaSugeridaSessooes:'frequenciaSugeridaSessooes',
    InformacoesRelevantesFuturasConsultas:'informacoesRelevantesFuturasConsultas'};
export const permiteCampoResumo=(model,key)=>Object.hasOwn(destinations,key)&&(Number(model)!==2||['Prontuario','InformacoesRelevantesFuturasConsultas'].includes(key));
export const modelosCompativeis=(catalog,model)=>catalog.modelos.filter(m=>m.ativo&&m.campos.some(f=>permiteCampoResumo(model,f.chave)));
export function camposDaSugestao(audio){
    return audio.modeloResumoId?(audio.camposResumo||[]):[
        {chave:'Prontuario',titulo:'Prontuário',texto:audio.prontuario||''},
        {chave:'QueixaPrincipal',titulo:'Queixa principal',texto:audio.queixaPrincipal||''},
        {chave:'RegistroDocumental',titulo:'Registro documental',texto:audio.registroDocumental||''}];
}
export function adicoesResumo(audio,model){
    if(!audio.modeloResumoId){
        if(!audio.prontuario)throw new Error('Resumo ainda não disponível.');
        return Number(model)===2?{prontuario:[audio.prontuario,audio.queixaPrincipal?'Queixa principal: '+audio.queixaPrincipal:'',audio.registroDocumental?'Registro documental: '+audio.registroDocumental:''].filter(Boolean).join('\n\n')}:
            {prontuario:audio.prontuario,queixaPrincipal:audio.queixaPrincipal,registroDocumental:audio.registroDocumental};
    }
    const result={};
    for(const field of camposDaSugestao(audio)){
        if(!permiteCampoResumo(model,field.chave)||Object.hasOwn(result,destinations[field.chave])||typeof field.texto!=='string')
            throw new Error('O resumo contém um campo incompatível com esta consulta.');
        result[destinations[field.chave]]=field.texto;
    }
    if(!Object.values(result).some(Boolean))throw new Error('Não há fatos relatados para os campos deste template.');
    return result;
}

function styles(){
    if(document.getElementById('cli-summary-styles'))return;
    const style=document.createElement('style');style.id='cli-summary-styles';style.textContent=`
    .cli-summary-dialog{font-family:system-ui,sans-serif;border:1px solid #bdd2c8;border-radius:14px;padding:0;width:min(780px,94vw);max-height:90dvh;color:#18372e;background:#fff}
    .cli-summary-dialog::backdrop{background:#18372e88}.cli-summary-dialog form{display:flex;flex-direction:column;max-height:88dvh}
    .cli-summary-dialog header,.cli-summary-dialog footer{padding:16px 20px;display:flex;align-items:center;justify-content:space-between;gap:12px;background:#f3f6f5;flex-shrink:0}
    .cli-summary-dialog h2{font-size:1.3rem;margin:0}.cli-summary-dialog main{overflow:auto;padding:18px 20px;display:grid;gap:16px}
    .cli-summary-dialog label{display:grid;gap:6px}.cli-summary-dialog input:not([type=checkbox]),.cli-summary-dialog select,.cli-summary-dialog textarea{width:100%;box-sizing:border-box;border:1px solid #bdd2c8;border-radius:6px;padding:10px;font:inherit;background:#fff;color:#18372e}
    .cli-summary-dialog fieldset{border:1px solid #dfeee8;border-radius:8px;padding:12px}.cli-summary-dialog .cli-summary-check{display:flex;align-items:center;gap:8px}
    .cli-summary-dialog button,.cli-summary-service button{border:1px solid #bdd2c8;border-radius:6px;padding:10px 14px;color:#185a43;background:#fff;cursor:pointer}
    .cli-summary-dialog button[type=submit]{background:#185a43;color:#fff}.cli-summary-dialog button:disabled{opacity:.55;cursor:wait}
    .cli-summary-dialog [role=alert]{color:#a32920}.cli-summary-service{display:grid;gap:8px}.cli-summary-service select{padding:10px;border:1px solid #bdd2c8;border-radius:6px;max-width:100%}`;
    document.head.append(style);
}

export async function gerenciarModelosResumo({request,selected='',onSave,signal}){
    styles();const catalog=await request('ConsultarModelosResumo',{});if(signal?.aborted)return;
    const dialog=document.createElement('dialog');dialog.className='cli-summary-dialog';dialog.setAttribute('aria-labelledby','cli-summary-title');
    dialog.innerHTML=`<form><header><h2 id="cli-summary-title">Templates do resumo</h2><button type="button" data-close aria-label="Fechar templates">Fechar</button></header><main>
        <p>Escolha as instruções e os campos que receberão a sugestão. A transcrição é a única fonte dos fatos; a revisão continua sendo sua.</p>
        <label>Template<select data-template><option value="">Novo template</option>${catalog.modelos.map(m=>`<option value="${escape(m.id)}">${escape(m.nome)}${m.sistema?' · padrão do sistema':''}${!m.ativo?' · inativo':''}</option>`).join('')}</select></label>
        <p data-origin></p><label>Nome<input data-name required maxlength="150"></label>
        <label>Orientação geral<textarea data-general maxlength="4000" rows="3"></textarea></label>
        <div data-fields>${catalog.camposDisponiveis.map(f=>`<fieldset data-field="${escape(f.chave)}"><label class="cli-summary-check"><input type="checkbox" data-enabled> ${escape(f.titulo)}</label><label>Instrução para este campo<textarea data-instruction maxlength="2000" rows="3" disabled></textarea></label><small>Até ${f.maximoCaracteres.toLocaleString('pt-BR')} caracteres no resultado.</small></fieldset>`).join('')}</div>
        <label class="cli-summary-check"><input type="checkbox" data-active checked> Disponível para novos resumos</label>
        </main><footer><span role="alert" data-status aria-live="polite"></span><button type="submit">Salvar template</button></footer></form>`;
    const find=key=>dialog.querySelector(`[data-${key}]`),form=dialog.querySelector('form'),save=form.querySelector('[type=submit]');let saving=false;
    const fill=()=>{const model=catalog.modelos.find(m=>String(m.id)===find('template').value);
        find('name').value=model?.nome||'';find('general').value=model?.orientacaoGeral||'';find('active').checked=model?.ativo??true;
        find('origin').textContent=model?.sistema?'Padrão do sistema: suas alterações serão salvas como um novo template da clínica.':'Template da sua clínica. A edição vale somente para pedidos futuros.';
        save.textContent=model?.sistema?'Salvar cópia':'Salvar template';
        dialog.querySelectorAll('[data-field]').forEach(row=>{const field=model?.campos.find(f=>f.chave===row.dataset.field);row.querySelector('[data-enabled]').checked=Boolean(field);const input=row.querySelector('textarea');input.value=field?.instrucao||'';input.disabled=!field;input.required=Boolean(field);});
    };
    find('template').value=catalog.modelos.some(m=>String(m.id)===String(selected))?selected:'';fill();find('template').onchange=fill;
    dialog.querySelectorAll('[data-enabled]').forEach(check=>check.onchange=()=>{const input=check.closest('fieldset').querySelector('textarea');input.disabled=!check.checked;input.required=check.checked;});
    form.onsubmit=async event=>{event.preventDefault();if(saving)return;
        const source=catalog.modelos.find(m=>String(m.id)===find('template').value),campos=[...dialog.querySelectorAll('[data-field]')].filter(r=>r.querySelector('[data-enabled]').checked).map(r=>({chave:r.dataset.field,instrucao:r.querySelector('textarea').value}));
        if(!campos.length){find('status').textContent='Selecione pelo menos um campo.';return;}
        saving=true;save.disabled=true;find('status').textContent='Salvando…';
        try{const result=await request('SalvarModeloResumo',{id:source&&!source.sistema?source.id:0,nome:find('name').value,orientacaoGeral:find('general').value,campos,ativo:find('active').checked});
            if(signal?.aborted)return;await onSave?.(result);dialog.close();
        }catch(error){find('status').textContent=error.message;}finally{saving=false;save.disabled=false;}
    };
    find('close').onclick=()=>{if(!saving)dialog.close();};dialog.addEventListener('cancel',e=>{if(saving)e.preventDefault();});
    const abort=()=>{dialog.close();dialog.remove();};signal?.addEventListener('abort',abort,{once:true});
    dialog.addEventListener('close',()=>{signal?.removeEventListener('abort',abort);dialog.remove();},{once:true});
    document.body.append(dialog);dialog.showModal();
}

// The generic service form owns this value and submits it through its existing CRUD.
// No catalogue is retained across actors or applications.
export async function prepararTemplateServico(){
    const input=document.getElementById('insert-templateresumoid');if(!input)return;styles();input.type='hidden';input.parentElement.querySelectorAll(':scope > button').forEach(button=>button.hidden=true);
    const base=environments.urlApi.replace(/\/$/,''),token=localStorage.getItem('token');
    const valid=()=>input.isConnected&&document.getElementById(input.id)===input&&environments.urlApi.replace(/\/$/,'')===base&&localStorage.getItem('token')===token;
    const request=async(name,body)=>{
        if(!valid())throw new Error('Reabra o serviço após a mudança de sessão.');
        const response=await apiFetch(`${base}/Clinica/Atendimentos${name}UseCase`,{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(body)}),data=normalize(await response.json().catch(()=>({})));
        if(!valid())throw new Error('A sessão mudou. Reabra o serviço.');
        if(!response.ok||data.statusCode>=400)throw new Error(getApiErrorMessage(data,response.status));return data.data??data;
    };
    let panel=input.parentElement.querySelector('.cli-summary-service');
    if(!panel){panel=document.createElement('div');panel.className='cli-summary-service';panel.innerHTML='<select aria-label="Template padrão do resumo"></select><button type="button">Gerenciar templates</button><small aria-live="polite"></small>';input.after(panel);}
    const select=panel.querySelector('select'),status=panel.querySelector('small');select.disabled=true;status.textContent='Carregando templates…';
    try{const catalog=await request('ConsultarModelosResumo',{});if(!valid())return;
        const model=Number(document.getElementById('insert-modeloconsulta')?.value)||1;
        select.innerHTML=`<option value="">${escape(catalog.modelos.find(m=>m.sistema&&m.padrao&&m.ativo)?.nome||'Padrão indisponível')} · padrão do sistema</option>`+modelosCompativeis(catalog,model).map(m=>`<option value="${escape(m.id)}">${escape(m.nome)}</option>`).join('');
        const selected=String(input.dataset.id||input.value||'');
        if(selected&&![...select.options].some(o=>o.value===selected))select.add(new Option('Template atual indisponível · selecione outro',selected));
        input.value=selected;input.dataset.id=selected;select.value=selected;select.disabled=false;status.textContent='Este padrão pode ser trocado ao gravar cada áudio. Salve o serviço para aplicar.';
        select.onchange=()=>{input.value=select.value;input.dataset.id=select.value;input.dispatchEvent(new Event('change',{bubbles:true}));};
        panel.querySelector('button').onclick=()=>gerenciarModelosResumo({request,selected:select.value||'',onSave:async result=>{if(!valid())return;if(result.ativo){input.value=String(result.id);input.dataset.id=String(result.id);}await prepararTemplateServico();}}).catch(e=>status.textContent=e.message);
    }catch(error){if(valid())status.textContent=error.message;}
}
