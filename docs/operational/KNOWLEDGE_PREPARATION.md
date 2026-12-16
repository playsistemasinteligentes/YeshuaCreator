# Preparação do conhecimento da aplicação

`scripts/operational/prepare-knowledge.py` coordena os produtores existentes:

1. Confirma um checkout limpo e fixa o SHA completo do Git.
2. O Studio exporta a DSL, avaliando os métodos documentais somente nesse modo.
3. A Engine gera o contrato nativo pelos tipos e bindings HTTP reais. Arquivos intermediários e binários ficam em diretório temporário, sem sobrescrever o checkout ou uma API local em execução.
4. O AIContextBuilder coleta índice semântico e fontes da mesma aplicação e SHA.
5. Confere cobertura, versão e hashes; entrega o pacote depois que todos os passos passam.

Na raiz do checkout, com uma pasta nova fora dele:

```powershell
python scripts/operational/prepare-knowledge.py --application Clinica --output C:/temp/conhecimento-clinica --no-restore
```

`--no-restore` usa dependências restauradas. Sem essa opção, permite o restore habitual. Pode repetir `--application` para outras aplicações do catálogo. A Clínica usa o manifesto de projetos revisado; nos demais casos as referências reais de API, Studio, Worker e Front definem o corpus, sem incluir a implementação da Engine. Referências dinâmicas exigem manifesto revisado.

O pacote contém `knowledge.json` com SHA, hashes e cobertura; `<app>/catalog/` com fichas JSON e manifesto; `<app>/sources/` com schema/dados do índice e fontes comprimidos; `<app>/coverage.json`; e o manifesto do coletor.

O indexador também é compilado e executado em uma saída temporária própria,
evitando substituir o binário em uso por outra coleta. Isso não altera o produtor,
o corpus ou o formato do índice.

**Preparar não publica.** O comando não abre conexão SQL, aplica migrations, importa índices ou faz deploy. O host operacional continua consumidor: carrega o catálogo estático no início e consulta o índice existente quando solicitado. Distribuir catálogo ou importar SQL exige ação posterior explícita. O modo anterior `--reverse-engineering`, que publica no banco, permanece separado.

Uma árvore suja ou alterada durante a preparação invalida o pacote. Não há fallback para outra versão. Fichas e fontes precisam da mesma aplicação e SHA para navegação. Preparar não atualiza o índice instalado no servidor.

## Documentação da Clínica

As migrations existentes M000001–M000012 são a fonte oficial; não há nova migration numerada. Textos longos e vínculos ficam em arquivos parciais `Mxxxxxx.Documentacao.cs`, junto das declarações. Todos usam `Documentacao` e métodos estáticos nomeados. Tipos, nomes JSON, opções, limites e relações são projetados deterministicamente, sem IA no build ou na consulta.

Cobertura pública:

- Guia do aplicativo, também devolvido na descoberta de aplicativos.
- 13 entidades de domínio e 105 campos declarados com documentação específica.
- 20 operações de negócio: agenda, atendimento, revisão, configuração e templates.
- 300 caminhos de entrada/saída, incluindo coleções e campos aninhados.
- 22 operações herdadas/manuais orientadas no contexto da Clínica.
- 294 operações HTTP no total. As outras 252 fichas recebem explicação técnica de CRUD, seleção de referências ou metadata gerada pela Engine, ligada às entidades e campos. As 18 entidades compartilhadas de infraestrutura e os campos automáticos recebem descrição técnica gerada, sem serem contados como autoria clínica.

A cobertura rejeita entidades, campos declarados ou operações clínicas sem autoria. Também verifica descrições e explicação das operações. O relatório distingue autoria de projeção técnica: um nome técnico sozinho não conta como documentação clínica escrita.

Os caminhos incluem configuração inicial, paciente, serviço/modelo, agendamento simples, previsão/revisão/confirmação de recorrência, início/encerramento, rascunho/finalização/correção, upload, transcrição/resumo, templates e cadastros financeiros. Ficam explícitos o fuso no agendamento simples, horário local sem segundos na recorrência, versão de concorrência, aceite versus conclusão e revisão profissional das sugestões.

Uploads manuais que leem `HttpContext` têm os campos multipart explicados no texto. Não se inventa um binding tipado que a API não declarou; uma resposta opaca continua opaca no contrato. Cobertura documental não comprova que o executor genérico suporte todo arquivo ou operação real.

## Documentação do Memórias

As migrations existentes e seus arquivos parciais documentam o aplicativo,
quatro entidades públicas de domínio, 45 campos, 11 comandos de negócio e 83
caminhos de entrada/saída. Outras 35 operações herdadas/manuais/CRUD recebem
orientação contextual; o contrato nativo contém 194 operações. As fichas de
infraestrutura restantes mantêm a projeção técnica da Engine. A entidade
`CanalStandard` e o command de reserva recebem documentação interna sem serem
expostos. Fluxo, limites e validação em
[DOCUMENTACAO.md](memorias/DOCUMENTACAO.md).

A verificação de autoria usa a identidade do aplicativo (`missingDomainAuthoring`),
mantendo `missingClinicalAuthoring` nos relatórios da Clínica. Preparar Clínica ou
Memórias exige cobertura completa. Propriedades `readOnly` não contam como entrada
preenchível e `writeOnly` não contam como saída, sem removê-las do contrato real.

## Limites

Validação local em 15/12/2026: o comando completo terminou para o commit
`f0ca5a9d52be7538ed4cbbbe8b532e310c883536`. Foram indexados 2.717 arquivos
e 35.028 símbolos; as 1.643 referências únicas das fichas foram encontradas
nesse índice, sem referências ausentes. Os nove arquivos do pacote tiveram
seus hashes conferidos. Evidência e cobertura:
[validation.json](evidencias/clinica-documentation-20261215/validation.json).
O pacote SQL/fontes permanece fora do Git e não foi importado.

Não há homologação com pacientes ou bancos reais nesta entrega. Os testes de descoberta exercitam o catálogo real e seus vínculos, sem executar negócio.

- #121: otimização da consolidação no modo somente banco e alocações a frio continuam como débito técnico. O runner não foi reorganizado.
- #122: apresentação humana estática e Presença ficam para a próxima etapa, consumindo o mesmo pacote. Não há portal, worker ou serviço novo.
