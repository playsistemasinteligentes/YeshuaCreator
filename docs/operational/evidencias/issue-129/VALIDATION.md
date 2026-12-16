# Validação do MCP Read (issue 129)

O ponto de entrada continua sendo `yeshua_explorer`. O mesmo Markdown é entregue
por MCP e HTTP. A ficha de cada aplicativo continua sendo gerada pela Engine.
Esta revisão altera a orientação do agente, a descrição de entrada e o avaliador.

## Lacunas encontradas

| Antes | No MCP Read |
| --- | --- |
| O caminho de descoberta aparecia em trechos separados. | A primeira seção leva da intenção do usuário à ficha exata, com paginação e alternativas para buscas sem resultado. |
| Login, acesso e execução estavam descritos sem mostrar o que fazer em cada falha. | O guia indica o consentimento oficial, diferencia sessão ausente de negativa no destino e descreve a confirmação do contexto e dos efeitos. |
| Havia um exemplo resumido de recorrência. | Clínica, Memórias e Fiscal exercitam uma ação em etapas, uma ação assíncrona e uma consulta paginada. Os parâmetros específicos continuam nas fichas. |
| A ida ao fonte era mais explícita que a volta. | O roteiro fixa o commit, diferencia declaração, contrato e implementação e segue o vínculo reverso até a ficha. |
| O encaminhamento de chamados não distinguia tipos de problema. | A triagem separa erro operacional, lacuna documental, defeito e melhoria. O relato inclui impacto, evidência e critérios de aceite quando aplicáveis. |

## Revisão local

- Foram aprovados 34 testes do Explorer, da descoberta, da compatibilidade MCP
  e dos limites de autorização. Dois ensaios de Nginx optativos foram ignorados.
- O cliente MCP e a rota HTTP receberam o mesmo texto completo, sem login.
  O teste de contrato que ainda esperava cinco filtros foi alinhado ao filtro
  `element`, já anunciado no schema. O schema em execução não foi alterado.
- Os cinco testes do cliente de validação Node passaram.
- O avaliador oferece quatro cenários em sessões efêmeras, com lista explícita
  das ferramentas públicas de leitura. O teste diferencia catálogo e fontes
  de acesso aos registros. A configuração local de outros servidores MCP
  é desativada para o ensaio.

## Leituras da versão pública

Em 16/12/2026, quatro conexões novas ao MCP público leram o Explorer existente,
descobriram o aplicativo e abriram as fichas exatas. O catálogo de aplicativos
respondeu com seis entradas no cliente MCP direto. Um conector retornou erro
interno na mesma descoberta; a leitura direta não reproduziu a falha.

| Percurso | Evidência |
| --- | --- |
| Clínica | A busca “repetir consultas” encontrou quatro candidatas. As fichas de previsão e confirmação explicam de onde vêm os dados, a revisão por ocorrência e o resultado. Mesmo a busca pelo nome da função trouxe candidatas relacionadas que exigiram paginação. |
| Memórias | `SolicitarPublicacaoAlbum` e `ReadPublicacaoAlbum` estavam publicados. A primeira ficha ainda não tinha explicação específica da DSL no catálogo consultado. Encontrar o endpoint não comprovou publicação de um vídeo. |
| Fiscal | `ReadContingenciaFiscal` tinha contrato e retorno de consulta paginada. Nenhum registro foi consultado. |
| Central | As fichas de preparar e abrir chamado estavam publicadas, com descrição técnica. O código do handler confirma que preparar pode criar rascunho e exige contexto de navegação. Sem esse contexto, o guia orienta preservar o relato e usar a Ajuda. |
| Clínica, fonte e volta | O vínculo de implementação de `ConfirmarRecorrenciaConsultas` chegou ao `ActionAsync` gerado, que chama o método customizado. O vínculo inverso abriu o mesmo elemento da ficha no commit `6ae031490370a457bec4d6a32ab87d4462ecee04`. A leitura não demonstra a execução de uma recorrência real. |

A busca da mesma chave em um commit ausente foi rejeitada, sem retornar
outro build ou trecho de fonte.

## Sessões de agente com o Explorer já público

Foram executadas quatro sessões isoladas com o texto anterior, usando apenas
ferramentas públicas de leitura. Elas servem de referência para a revisão.

| Cenário | Resultado |
| --- | --- |
| Recorrência na Clínica | Encontrou previsão, confirmação, agenda e serviços. Continuou buscando código para uma dúvida de uso. A sessão foi interrompida pelo avaliador ao receber erro em uma busca de fonte, após 16 chamadas. O avaliador passou a devolver essa rejeição ao agente para que ele possa tratá-la. |
| Publicação no Memórias | O agente fez 24 chamadas sem concluir. Uma leitura expirou. A inspeção direta mostrou que a ficha de solicitação publicada ainda tinha só a descrição técnica. |
| Relato do Fiscal para a Central | Produziu um rascunho coerente com o incidente, explicitou que a causa era desconhecida e não abriu chamado. Em nove chamadas, não chegou à ficha exata de abertura da Central. |
| Clínica, implementação e volta | Aprovado em 12 chamadas. Relacionou a ficha ao handler e à validação de todas as ocorrências no repositório. Voltou à ficha no mesmo commit e explicou que a previsão não reserva horários. |

## Limites e próximos ensaios

As consultas acima verificam a navegação e os contratos, sem login funcional,
execução de negócio, criação de chamados, alterações ou publicação. O guia
revisado foi compilado e validado localmente. A revisão automática bloqueou
o envio do texto local ainda não publicado às sessões externas do Codex.
O teste de autonomia com **esta revisão** fica pendente em uma conexão que
possa servir o guia ao avaliador de forma autorizada. Os resultados do guia
público são referência e não validam a revisão local.

Depois de disponibilizar esta versão ao avaliador, repetir a suíte `mcp-read`,
revisar o conteúdo das respostas e comparar os caminhos utilizados. A conclusão
de cada cenário depende de que o agente encontre a ficha, descreva os efeitos e
reconheça as lacunas sem inventar IDs ou resultados. O roteiro de manutenção
está em [MCP_AGENT_GUIDANCE.md](../../MCP_AGENT_GUIDANCE.md).
