# Auditoria de modelo e esforço do Codex — 2026-12-01

Task: `677d7462750743138c7172db11a723ad`.

**Resultado: alteração persistente bloqueada pelo filesystem do sandbox;
validação em nova execução falhou antes da chamada ao modelo. Não houve troca
de modelo, conta, esforço, MCP, restart, merge ou deploy.**

## Estado anterior e estado após a investigação

| Item | Anterior observado | Após a investigação |
| --- | --- | --- |
| Modelo da sessão desta task | `gpt-6.1-sol` | Nenhuma alteração aplicada |
| Esforço explicitamente registrado | `null` (sem override) | Nenhuma alteração aplicada |
| Padrão indicado pelo catálogo e documentação | `medium` | Nenhuma alteração aplicada |
| Novo modelo/esforço persistentes | Não aplicável | Não configurados nem confirmados |

O valor `medium` é uma inferência do padrão, não uma confirmação de parâmetro
efetivamente enviado ao backend. O registro da sessão não contém um esforço
resolvido explícito. Não declarar confirmação de `xhigh`.

## Evidências locais, sem credenciais

- CLI instalada: `codex-cli 0.164.0`, confirmada pelo executável em
  `/app/agent/node_modules/@openai/codex-linux-x64/vendor/x86_64-unknown-linux-musl/bin/codex`.
  `codex` não estava no PATH do shell desta investigação; a tentativa pelo nome
  simples retornou código 127. As consultas seguintes usaram o caminho absoluto.
- Registro nativo:
  `/home/agent/.codex/sessions/2026/12/01/rollout-2026-12-01T13-44-31-01a231d9-9199-75d3-a651-384940cf76a2.jsonl`.
  `session_meta`: origem `codex_sdk_ts`, versão `0.164.0`, provider `openai`,
  workspace desta task. `turn_context.model` e
  `turn_context.collaboration_mode.settings.model`: `gpt-6.1-sol`;
  `collaboration_mode.settings.reasoning_effort`: `null`.
- `/home/agent/.codex/config.toml` existe e pôde ser lido. Contém somente a
  chave superior `projects`, sem modelo, esforço ou seletor de perfil.
  SHA-256: `ac106e52afa153bb9da4a2f533b539e9cd53b202fd8ae9c5c2fb9e2486bfd776`.
  Acesso de escrita negado pelo sandbox, apesar do proprietário e modo 0600.
- Não foram encontrados `.codex/config.toml` neste workspace,
  `/etc/codex/config.toml`, `/etc/codex/requirements.toml` ou
  `/home/agent/.codex/requirements.toml`.
- O runner instalado `/app/agent/codex-task.mjs` e o arquivo correspondente
  no repositório têm o mesmo SHA-256:
  `16da40cbc5e194d79c7f43fac72e9191dc874757629e3313155c7916b0ce998e`.
  Não passam modelo nem esforço nas opções da thread/configuração do SDK.
  O arquivo instalado não é gravável neste sandbox.
- Os argumentos visíveis do processo `codex exec` desta task não incluem
  `--model`, perfil ou override de esforço. Incluem autenticação ChatGPT e
  sandbox `workspace-write`; os valores de MCP não foram reproduzidos.
- A leitura de `/proc/<pid>/environ` dos processos do serviço foi negada com
  `PermissionError`. Portanto, a inspeção de overrides do serviço está
  **incompleta**. Não há acesso confirmado à configuração do host/Compose
  efetivamente aplicada. O container usa `docker-init`; não há systemd ativo
  em `/run/systemd/system` nem socket Docker montado. Nada disso foi contornado.
- O código existente `CodexProcessEnvironment.Apply` usa uma allowlist sem
  variáveis de modelo/esforço. Isso é evidência de código, não substitui a
  leitura do ambiente efetivo do serviço.

## Compatibilidade e disponibilidade

O catálogo nativo em `/home/agent/.codex/models_cache.json`, coletado em
`2026-12-01T13:44:32.729261382Z` para CLI `0.164.0`, anuncia entre outros
`gpt-6.1-sol` e `gpt-6-astra`, ambos com suporte a `xhigh`. Não foi copiado
o identificador de identidade do cache. Não foi lido nem exportado `auth.json`.

A documentação oficial recomenda um Astra disponível para os trabalhos mais
exigentes e descreve `gpt-6.1-sol` como próximo do Astra com custo menor:
[Models](https://learn.chatgpt.com/docs/models).
Assim, `gpt-6-astra` com `xhigh` é um candidato de qualidade entre os modelos
do cache. A mesma documentação já anuncia `gpt-6.2-astra`, ausente desse cache;
o acesso da conta a ele não foi confirmado. O cache sozinho não prova qual é
o melhor modelo atualmente acessível à conta nem substitui uma execução aceita.

[GPT-6.1 Sol](https://developers.openai.com/api/docs/models/gpt-6.1-sol)
documenta `medium` como padrão e suporte a `xhigh`.
[Advanced Configuration](https://learn.chatgpt.com/docs/config-file/config-advanced)
documenta `model`, `model_reasoning_effort`, configuração em `CODEX_HOME` e
overrides CLI. Nenhuma configuração candidata foi aplicada ao serviço.

## Verificações executadas

1. Leitura sanitizada de configuração, catálogo, argumentos dos processos,
   metadados da sessão e comparação dos hashes do runner: concluídas com os
   limites de acesso acima.
2. `codex --version` e `codex exec --help` pelo caminho absoluto: código 0.
   Houve aviso de filesystem somente leitura ao tentar preparar aliases de PATH.
3. Probe nativo separado de `app-server`, com `initialize` e intenção de
   `model/list`: encerrou sem resposta JSON; não produziu catálogo atualizado.
   Somente esse subprocesso de diagnóstico foi encerrado pelo harness.
4. Nova execução isolada, sem retomada de conversa e com o mesmo `CODEX_HOME`:

   ```text
   <binário instalado> exec --ephemeral --sandbox read-only --color never \
     -m gpt-6-astra -c 'model_reasoning_effort="xhigh"' \
     'Responda somente CONFIG_PROBE_OK. Nao use ferramentas nem leia arquivos.'
   ```

   **Falhou, código 1**, antes de confirmar acesso ou parâmetros efetivos:

   ```text
   Error: failed to initialize in-process app-server client: Read-only file system (os error 30)
   ```

   O override era exclusivo do probe; não constitui persistência. Não foi
   alterado HOME, CODEX_HOME, permissões ou sandbox para fazê-lo passar.
5. `yeshua_health({})`: `mcp`, `loki`, `tempo` e `prometheus` retornaram
   `healthy`. Nenhuma configuração MCP foi alterada.

Não foram executadas suites de aplicações: a única alteração da branch é este
registro de auditoria. O probe de nova execução falhou explicitamente.

## Pendência operacional concreta

É necessário um executor autorizado com escrita na configuração real do Codex
e leitura dos overrides efetivos do serviço. Nesse contexto, consultar o catálogo
atual da mesma conta, confirmar o Astra de maior qualidade disponível e seu
suporte a `xhigh`, aplicar somente `model`/`model_reasoning_effort` na fonte
efetiva e validar uma nova execução, com evidência dos parâmetros resolvidos.
Preservar o conteúdo existente, a autenticação e o MCP.

O fluxo do projeto inicia processo novo por turno; não foi demonstrada
necessidade de restart. Não reiniciar o container durante esta tarefa. Se algum
override exigir restart, a ociosidade precisa ser confirmada externamente antes
da intervenção. A proteção atual não permite concluir a aplicação nem sua
validação operacional por esta task.

Publicação desta evidência pelo aplicativo ainda não verificada; nenhuma URL
de PR ou commit futuro é presumida.
