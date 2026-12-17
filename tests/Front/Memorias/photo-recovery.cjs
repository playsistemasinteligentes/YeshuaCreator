const assert = require('node:assert/strict');
const fs = require('node:fs');
const http = require('node:http');
const path = require('node:path');
const {chromium} = require('playwright');
const root = path.resolve(__dirname, '../../../src/CQRS/Infrastructure/Yeshua.Central.CQRS.Infrastructure.Front/wwwroot');
const jwt = `header.${Buffer.from(JSON.stringify({sub:'8',application:'Memorias',exp:Math.floor(Date.now()/1000)+3600})).toString('base64url')}.signature`;
const fixture = `<!doctype html><html lang="pt-BR"><meta name="viewport" content="width=device-width,initial-scale=1"><div id="app"><div id="crud-container"></div></div><script>const environments={urlApi:'/apps/memorias/yapi'};localStorage.setItem('token',${JSON.stringify(jwt)});localStorage.setItem('tokenExp',String(Date.now()+3600000));sessionStorage.setItem('memorias.studio.album','5');</script><script type="module">import {renderMemoriasStudio} from '/Custon/Apps/Memorias/pages/estudio.js';await renderMemoriasStudio();window.ready=true;</script></html>`;

async function main() {
  const server = http.createServer((req,res)=>{
    const pathname = new URL(req.url,'http://localhost').pathname;
    if(pathname==='/'){res.setHeader('Content-Type','text/html');res.end(fixture);return;}
    const file = path.resolve(root,'.'+pathname);
    if(!file.startsWith(root+path.sep)||!fs.existsSync(file)){res.writeHead(404);res.end();return;}
    res.setHeader('Content-Type',file.endsWith('.js')?'text/javascript':file.endsWith('.css')?'text/css':'text/html');res.end(fs.readFileSync(file));
  });
  await new Promise(resolve=>server.listen(0,'127.0.0.1',resolve));
  const browser = await chromium.launch({channel:'msedge',headless:true});
  try {
    for(const width of [1366,375]) {
      const page = await browser.newPage({viewport:{width,height:900}}), errors=[], calls=[];
      let recovery={albumId:5,totalFotos:2,fotosAusentes:1,fotosRecuperaveis:1,publicacaoAlbumId:3,videoDisponivel:true,possuiMapa:true,emRecuperacao:false,recuperacaoFalhou:false,fotosRecuperadas:[],mensagem:'Existem fotos ausentes.'};
      let requests=0, checks=0, chunks=0;
      page.on('pageerror',error=>errors.push(error.message));page.on('dialog',dialog=>dialog.accept());
      await page.route('**/apps/memorias/yapi/**',async route=>{
        const request=route.request(), endpoint=new URL(request.url()).pathname;
        const body=request.headers()['content-type']?.includes('application/json')?request.postDataJSON():{};
        calls.push(endpoint);assert.equal(request.headers().authorization,`Bearer ${jwt}`);
        const respond=json=>route.fulfill({json}), read=items=>respond({data:{itens:items,page:1,pageSize:12,totalRegistros:items.length,hasNext:false}});
        if(endpoint.includes('ConsultarModelosVideo'))return respond({modelos:[],musicas:[]});
        if(endpoint.includes('ConsultarConfiguracao'))return respond({podeConfigurar:false,configurado:true});
        if(endpoint.includes('ListarConexoes'))return respond({configurado:true,publicacaoAutomaticaDisponivel:true,conexoes:[]});
        if(endpoint.includes('/Album/ReadAlbum'))return read([{id:5,userid:8,titulo:'Album de familia',privacidade:2,segundosporfoto:4,qualidadevideo:2,status:4}]);
        if(endpoint.includes('/AlbumFoto/ReadAlbumFoto'))return read([{id:1,albumid:5,fotoid:1,ordem:1},{id:2,albumid:5,fotoid:2,ordem:2}]);
        if(endpoint.includes('/PublicacaoAlbum/ReadPublicacaoAlbum'))return read([{id:3,albumid:5,userid:8,status:60,correlationid:'publication',youtubeurl:'https://www.youtube.com/watch?v=abcdefghijk',youtubevideoid:'abcdefghijk',canalyoutubeid:'UC'+'a'.repeat(22),canalstandardid:1,privacidadeyoutube:2}]);
        if(endpoint.includes('/ySaga/ReadySaga'))return read([{id:1,status:2}]);
        if(endpoint.includes('/ySagaStep/ReadySagaStep'))return read([]);
        if(endpoint.includes('/fotos/'))return route.fulfill({status:404,json:{message:'Foto indisponivel.'}});
        if(endpoint.includes('FotosConsultarDisponibilidadeFotos')){checks++;assert.equal(body.albumId,5);return respond(recovery);}
        if(endpoint.includes('FotosRecuperarFotosAlbum')){requests++;assert.equal(body.publicacaoAlbumId,3);recovery={...recovery,emRecuperacao:true,mensagem:'Recuperacao em andamento.'};return respond({aceito:true,mensagem:'Recuperacao solicitada.'});}
        if(endpoint.includes('InfraStarSessionUpload')){assert.equal(body.entityType,'RecuperacaoFotosAlbum');assert.equal(body.entityId,'3');return respond({uploadToken:'synthetic-video-session'});}
        if(endpoint.includes('InfraSendFile')){const data=request.postDataBuffer().toString('latin1');assert.ok(data.includes('synthetic-video-session'));const final=data.includes('name="IsFinalChunk"\r\n\r\ntrue');chunks++;return respond({success:true,isFinalized:final});}
        throw new Error('Unexpected endpoint '+endpoint);
      });
      await page.goto(`http://127.0.0.1:${server.address().port}`);await page.waitForFunction(()=>window.ready);
      await page.getByRole('button',{name:'Recuperar fotos ausentes',exact:true}).click();
      await page.waitForFunction(()=>document.getElementById('mem-recovery-state').textContent.includes('andamento'));
      assert.equal(requests,1);assert.equal(await page.locator('#mem-recover').isVisible(),false);
      const before=checks;await page.waitForTimeout(500);assert.equal(checks,before,'Sem polling de recuperacao.');
      recovery={...recovery,emRecuperacao:false,fotosAusentes:0,fotosRecuperaveis:0,fotosRecuperadas:[1]};
      await page.getByRole('button',{name:'Atualizar fotos',exact:true}).click();
      await page.getByText('#1 · Recuperada do video',{exact:true}).waitFor();
      assert.equal(await page.locator('#mem-recovery').isVisible(),false);
      recovery={...recovery,fotosAusentes:1,fotosRecuperaveis:1,videoDisponivel:false,mensagem:'Envie o MP4 desta publicacao.'};
      await page.getByRole('button',{name:'Atualizar fotos',exact:true}).click();
      await page.locator('#mem-recovery-upload').waitFor({state:'visible'});
      await page.getByLabel('Enviar MP4 desta publicacao',{exact:true}).setInputFiles({name:'album.mp4',mimeType:'video/mp4',buffer:Buffer.alloc(4*1024*1024+12)});
      await page.waitForFunction(()=>document.getElementById('mem-recovery-state').textContent.includes('andamento'));
      assert.equal(chunks,2);assert.equal(requests,2);
      recovery={...recovery,emRecuperacao:false,videoDisponivel:false};
      await page.getByRole('button',{name:'Atualizar fotos',exact:true}).click();
      await page.getByRole('button',{name:'Recuperar fotos ausentes',exact:true}).click();
      await page.waitForFunction(()=>document.getElementById('mem-recovery-state').textContent.includes('andamento'));
      assert.equal(requests,3);assert.equal(chunks,2,'Download pelo YouTube nao pede envio de MP4.');
      assert.equal(await page.evaluate(()=>document.documentElement.scrollWidth>innerWidth),false,'Sem rolagem horizontal.');
      fs.mkdirSync(path.join(__dirname,'artifacts'),{recursive:true});
      await page.locator('#mem-recovery').scrollIntoViewIfNeeded();
      await page.screenshot({path:path.join(__dirname,`artifacts/recuperacao-${width}.png`)});
      assert.deepEqual(errors,[]);await page.close();console.log(`Recuperacao de fotos passou: ${width}px`);
    }
  }finally{await browser.close();await new Promise(resolve=>server.close(resolve));}
}
main().catch(error=>{console.error(error);process.exitCode=1;});
