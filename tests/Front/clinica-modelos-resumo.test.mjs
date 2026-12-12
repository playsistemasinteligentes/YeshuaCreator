import test from 'node:test';
import assert from 'node:assert/strict';
import {readFile} from 'node:fs/promises';
const base=new URL('../../src/CQRS/Infrastructure/Yeshua.Central.CQRS.Infrastructure.Front/wwwroot/Custon/Apps/Clinica/pages/',import.meta.url);
const source=(await readFile(new URL('modelos-resumo.js',base),'utf8')).replace(/^import .*;\r?\n/gm,'');
const url='data:text/javascript;base64,'+Buffer.from(source).toString('base64');
const helpers=await import(url);
const panelSource=(await readFile(new URL('atendimentos.js',base),'utf8')).replace(/^import .*;\r?\n/gm,'');
const {ClinicPanel}=await import('data:text/javascript;base64,'+Buffer.from(`const {adicoesResumo,camposDaSugestao,modelosCompativeis,gerenciarModelosResumo}=await import(${JSON.stringify(url)});\n${panelSource}\nexport{ClinicPanel};`).toString('base64'));
test('each declared destination goes to its existing consultation field, including plans',()=>{
    const names=['Prontuario','QueixaPrincipal','RegistroDocumental','ObjetivosCurtoPrazo','ObjetivosLongoPrazo','ExerciciosTarefasSugeridas','EncaminhamentoOutrosProfissionais','FrequenciaSugeridaSessooes','InformacoesRelevantesFuturasConsultas'];
    const result=helpers.adicoesResumo({modeloResumoId:'detalhado',camposResumo:names.map(chave=>({chave,texto:chave}))},1);
    assert.deepEqual(Object.keys(result),names.map(k=>k[0].toLowerCase()+k.slice(1)));
});
test('simple consultation rejects hidden fields; legacy summaries keep their existing merge behavior',()=>{
    assert.throws(()=>helpers.adicoesResumo({modeloResumoId:'detalhado',camposResumo:[{chave:'QueixaPrincipal',texto:'x'}]},2),/incompatível/);
    assert.throws(()=>helpers.adicoesResumo({modeloResumoId:'detalhado',camposResumo:[{chave:'__proto__',texto:'x'}]},1),/incompatível/);
    assert.equal(helpers.adicoesResumo({prontuario:'Registro',queixaPrincipal:'Queixa',registroDocumental:'Fatos'},2).prontuario,'Registro\n\nQueixa principal: Queixa\n\nRegistro documental: Fatos');
});
function fixture(){
    const nodes=new Map();const panel=Object.create(ClinicPanel.prototype);
    panel.el=key=>{if(!nodes.has(key))nodes.set(key,{value:'',maxLength:1000});return nodes.get(key);};
    panel.current={id:9,versao:4,modeloConsulta:1,sugestoesIncorporadas:'',modeloResumoId:'',modeloResumoPadraoId:'essencial'};
    panel.data={audios:[{sagaId:7,modeloResumoId:'detalhado',camposResumo:[{chave:'ObjetivosCurtoPrazo',texto:'Objetivo relatado'},{chave:'InformacoesRelevantesFuturasConsultas',texto:'Retomar assunto'}]}]};
    panel.save=async()=>{};panel.renderPatient=()=>{};panel.feedback=()=>{};panel.edits=0;return panel;
}
test('adopting a template appends only selected fields, preserves notes and cannot be applied twice',async()=>{
    const panel=fixture();panel.el('objetivosCurtoPrazo').value='Escrito pelo profissional';panel.el('prontuario').value='Não alterar';
    await panel.adopt(7);
    assert.equal(panel.el('objetivosCurtoPrazo').value,'Escrito pelo profissional\n\nObjetivo relatado');
    assert.equal(panel.el('informacoesRelevantesFuturasConsultas').value,'Retomar assunto');assert.equal(panel.el('prontuario').value,'Não alterar');
    await assert.rejects(panel.adopt(7),/já foi incorporada/);
});
test('capacity failure does not partially alter any field',async()=>{
    const panel=fixture();panel.el('informacoesRelevantesFuturasConsultas').maxLength=2;
    await assert.rejects(panel.adopt(7),/excede/);assert.equal(panel.el('objetivosCurtoPrazo').value,'');
});
test('changing or inheriting a template uses the consultation version without replacing notes',async()=>{
    const panel=fixture();let request;panel.request=async(name,body)=>{request={name,body};return {versao:5,modeloResumoId:body.modeloResumoId,modeloResumoEfetivoId:body.modeloResumoId||'essencial'};};
    await panel.selectSummaryTemplate('objetivo');assert.equal(request.name,'SelecionarModeloResumoConsulta');assert.equal(request.body.versao,4);assert.equal(panel.current.versao,5);
    await panel.selectSummaryTemplate('');assert.equal(request.body.versao,5);assert.equal(panel.current.modeloResumoEfetivoId,'essencial');
});
