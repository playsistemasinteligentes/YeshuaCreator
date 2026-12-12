# Templates de resumo da consulta

O serviço escolhe um padrão; cada consulta pode substituí-lo ou voltar a herdar
esse padrão. A escolha é independente do modelo de consulta (completo ou
simplificado). Gravação, transcrição, atualização manual, revisão e incorporação
continuam no fluxo existente.

## Exemplos do sistema

| Template | Destinos no modelo completo |
| --- | --- |
| Essencial | Prontuário, queixa principal e registro documental |
| Objetivo e próximos passos | Os três anteriores, objetivos a curto prazo, tarefas e pontos para retomar |
| Detalhado por campos | Os nove campos existentes do registro e do plano |

Os três exemplos são fornecidos pela aplicação, sem seed no banco. Um exemplo
pode ser copiado e personalizado. Templates próprios pertencem ao tenant da
clínica e têm nome, orientação geral, instrução por campo e situação ativa/inativa.
As instruções organizam fatos explicitamente relatados; não devem inventar
diagnósticos, objetivos, condutas, tarefas ou encaminhamentos.

## Uso nas telas

1. No cadastro do serviço, escolha **Template padrão do resumo** e salve o serviço.
2. No atendimento, escolha **Usar padrão do serviço** ou outro template. A seleção
   é salva separadamente com a versão atual da consulta, preservando anotações.
3. **Gerenciar templates** permite criar ou editar os templates da clínica. Alterar
   um exemplo sempre cria uma cópia. O rodapé de ações permanece visível no celular.
4. Grave e envie o áudio como antes. Consulte os resultados pelo botão Atualizar.
5. Revise os campos da sugestão e use **Acrescentar ao rascunho**. O texto é
   acrescentado aos campos selecionados, respeitando o espaço disponível.
   Não há incorporação nem finalização automática.

No registro simplificado, somente Prontuário e Retomar na próxima consulta são
destinos válidos. O pedido contém apenas a interseção do template com os campos
da consulta. Um template sem destino compatível é recusado. Template inativo,
inexistente ou de outro tenant não é resolvido para processamento; selecione
outro, sem substituir silenciosamente a escolha por um exemplo.

## Persistência e processamento

- A DSL `M000011` declara a entidade interna `ModeloResumo` e as referências
  opcionais `Servico.ModeloResumoId` e `Sesoes.ModeloResumoId`. Ausência de escolha
  herda o serviço, que por sua vez usa Essencial quando não tem padrão definido.
- O comando interno `PersistirModeloResumo` declara a propriedade da entidade na
  DSL. A interface pública usa somente ConsultarModelosResumo, SalvarModeloResumo
  e SelecionarModeloResumoConsulta; não há CRUD genérico da tabela interna.
- Na finalização do upload, dentro da transação que cria a saga, são resolvidos
  tenant, profissional, serviço e escolha da consulta. Um snapshot contém ID,
  nome, instruções, campos, limites e modelo da consulta.
- O snapshot fica inicialmente no step do resumo. Ao terminar a transcrição,
  também acompanha o texto do step concluído. Editar templates/padrões depois
  disso não altera o pedido em andamento nem suas retentativas.
- `session.summarize` usa `contractVersion=2` e o mesmo executor/fila existentes.
  O resultado deve conter exatamente as chaves solicitadas, sem duplicação e
  dentro dos limites. Campo sem fato relatado pode voltar vazio. Prontuário,
  quando solicitado, deve conter texto.
- Sagas anteriores, sem snapshot, conservam o contrato de três campos. Repetir
  somente o resumo continua sem transcrever ou consumir a transcrição novamente.
- A seleção na consulta usa controle de versão e o mesmo vínculo de profissional
  da agenda. APIs de negócio mantêm a autorização atual; não há fluxo paralelo.
- Mudar o padrão do serviço afeta pedidos futuros das consultas que o herdam.
  Não modifica sugestões ou registros humanos já existentes.

## Validação e publicação

Foram exercitados regras de campos, herança/troca, conflito de versão, isolamento
nos parâmetros de persistência, cópia de exemplos, snapshot e retentativa pela
saga, contrato do executor, incorporação sem sobrescrita e limite antes de mutar
campos. O contrato nativo da API foi exportado sem Swagger/SQL: os três comandos
aparecem no catálogo; o proprietário interno e seu CRUD não aparecem.

As telas foram verificadas com dados fictícios em 1280 × 900 e 390 × 844,
incluindo seleção do serviço, cópia de exemplo e ações visíveis. Isso não
substitui homologação com banco, áudio e provedor reais.

A disponibilização exige ordem explícita de deploy. A publicação deve incluir
o executor de resumos do Shared, a migration/API/Worker do Clínica e o Front
compartilhado da Central. Atualize o executor antes de aceitar novos pedidos v2.
Use os alvos e scripts oficiais existentes; não é necessária nova infraestrutura.
Nesta implementação nenhuma migration ou operação real de produção foi executada.
