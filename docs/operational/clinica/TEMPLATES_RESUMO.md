# Templates de resumo da Clínica

Todos os templates são registros do banco, inclusive Essencial, Objetivo e
próximos passos e Detalhado por campos. As definições iniciais ficam na migration
M000012. A API não contém exemplos fixos nem mistura IDs de código com IDs do banco.

## Uso

1. No serviço, escolha **Template padrão do resumo** e salve. A referência é a FK
   numérica `Servico.TemplateResumoId`. Sem escolha específica, usa o padrão do
   sistema instalado no banco.
2. No atendimento, confirme o padrão ou escolha outro antes de gravar. Essa
   escolha vale para aquele áudio; não grava um vínculo no agendamento/consulta.
3. **Gerenciar templates** permite criar do zero, editar os próprios templates ou
   salvar uma cópia de um padrão. A cópia recebe novo ID positivo e pertence à
   clínica. Alterar o padrão por migration não altera cópias.
4. Grave e envie normalmente. O ID escolhido acompanha o envio recuperável,
   incluindo reenvio depois de fechar a página. Um envio parado permite escolher
   explicitamente outro template antes de reenviar; a troca não altera pedidos
   já aceitos pela saga. Para gravações antigas sem esse
   metadado, o servidor resolve o padrão disponível ao concluir o upload.
5. Atualize os resultados, revise e use **Acrescentar ao rascunho**. Só os campos
   solicitados recebem acréscimos; anotações existentes são preservadas e o
   sistema verifica os limites antes de modificar qualquer campo.

As ações de salvar/cópia ficam no rodapé visível do editor, no computador e no
celular. Templates inativos não são oferecidos para novos áudios. Uma escolha
inexistente, incompatível ou de outro tenant é recusada, sem fallback silencioso.
No modelo simplificado, somente Prontuário e Retomar na próxima consulta são
campos válidos. A revisão humana e a finalização do prontuário continuam explícitas.

## Persistência e proteção

A capacidade genérica está em [STANDARD_CONFIGURATION.md](../STANDARD_CONFIGURATION.md).
O tenant standard é identificado por `yTenant.SystemRole=configuration.standard`,
com ID alocado pela Central. Não é o tenant de uma pessoa e não recebe login.

`TemplateResumo` tem PK `int identity`, nome, configuração de instruções/campos,
situação e campos convencionais da Engine. `StandardKey` é interno à migration.
Leituras incluem apenas a clínica atual e os padrões; gravações comuns só afetam
registros da própria clínica. A Engine também protege a FK do serviço contra
referências de outros clientes no mesmo lote SQL, sem consulta HTTP/SQL extra.
O editor usa os Commands existentes ConsultarModelosResumo/SalvarModeloResumo;
seus IDs agora são inteiros. `Id=0` solicita uma nova inserção/cópia.

M000012 preserva e converte os templates próprios anteriores, atribuindo novos
IDs e preenchendo a FK dos serviços. As colunas/tabela do protótipo ficam apenas
como dados legados, fora dos contratos de escrita ativos. Não se apagam registros
ou snapshots históricos. O endpoint antigo SelecionarModeloResumoConsulta está
retirado da descoberta e responde 410, sem gravar nada. A declaração histórica
permanece para não modificar o histórico de autorização já projetado.

## Saga existente

Ao concluir o upload, a transação que cria PsychologySessionInsight resolve o ID
selecionado e guarda uma cópia das instruções, campos, limites e modelo de consulta.
O snapshot fica no step do resumo e depois junto à transcrição concluída. Edições
posteriores no cadastro não alteram o processamento ou suas retentativas.

A saga publica pela mesma Outbox/fila; o adaptador existente chama o provedor e
responde pela Inbox. Não há novo executor, worker ou arquitetura. O contrato v2
exige exatamente os campos solicitados. Processamentos antigos preservam seus
snapshots ou o contrato v1 de três campos. Repetir o resumo não repete a transcrição
nem sua cobrança. A Clínica continua responsável por validar e apresentar a sugestão.

## Validação e disponibilização

A validação inclui SQL Server 2019 LocalDB com duas bases temporárias exclusivas:
instalação/projeção do tenant, três seeds, conversão de templates anteriores,
isolamento, leitura por ID, FK, cópia, bloqueio de alterações dos padrões e upsert
idempotente sem alterar cópias. Também há testes da Engine, da saga, dos campos de
resumo, do gravador/recuperação e inspeção do editor em desktop/celular.
Isso não homologa chamadas pagas ao provedor nem áudio real em produção.

A publicação permanece interrompida. Quando autorizada, o deploy oficial deve
instalar a migration da Central antes da Clínica e incluir seu Front. O Shared
continua usando o adaptador de resumo existente. Seu Dockerfile normaliza a leitura
dos arquivos públicos copiados com umask 077 e testa o import como usuário agent;
não altera arquivo de senhas nem privilégios. Nenhuma migration de produção foi
executada por esta implementação.
