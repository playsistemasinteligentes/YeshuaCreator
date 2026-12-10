A Ajuda prepara sessão D2 vinculada ao chamado e libera a reprodução após
prontidão. O Front compartilhado registra ações, admissão e resultado HTTP e
liga a linha do tempo a logs/traces. Web Locks protege a sessão contra cópia
entre abas. A atualização online, propagação assíncrona, drenagem e polling
existente usam as bordas Engine/Shared e a saga normal.

A consolidação limita headers/corpo, valida ator/tenant/sessão/revisão e verifica
as tuplas por chamada em Loki/Tempo. A narração revisada após consolidação atualiza
a referência privada. O pacote também inclui snapshot estrutural sanitizado,
imagem derivada com revisão explícita e prazo, classificação baseada em
observações e navegação pelo chamado. NeverCapture prevalece.

Refs #89. **Aceite integral e cadeia real ainda pendentes.** O operador autorizou
a migration exclusivamente em homologação. O destino `YESHUA_CENTRAL` no servidor
`29f1f197bc1d` foi confirmado, mas ainda falta confirmar homologação e disponibilizar
ao Studio uma conexão de escrita identificável. Nenhuma migration, escrita SQL ou
publicação de mensagem foi executada. Dois testes de infraestrutura
permanecem skipped. GETs limitados a Loki/Tempo passaram sem inserção de dados;
não comprovam ingestão e correlação reais. Não foi feito merge ou deploy.

Refs #38. A investigação permanece inconclusiva: acesso aos originais/chunks
5 e 6 foi negado. Os dados anteriores foram preservados, sem contornar permissões
ou divulgar áudio.

Validação e matriz: docs/operational/evidencias/issue-89/homologacao-20261209/VALIDATION.md.
Builds Studio/API/Worker/Front passaram; revisão offline das migrations passou;
testes Central, Engine, Node e Chromium estão documentados com falhas iniciais
da fixture e skips. Em 10/12 o PR #105 foi confirmado aberto/draft no head
`a0e844ab9aa0a2615521914bfeaf2f3b1ceebb81`, sem checks. A publicação pelo
aplicativo das alterações posteriores àquele head ainda requer verificação.
Após o deploy Shared informado, o banco mantém as
migrations pendentes; o lançador instalado retornou permissão negada ao agent.
A natureza de homologação, os destinos efetivos do Studio e o escopo do teste
integrado continuam por confirmar. Evidências: `retomada-20261210/VALIDATION.md`.
Na revisão seguinte passaram 180 testes .NET (3 skips), 30 Node e 19 verificações
Chromium; cadeia real segue pendente. Ver `revisao-pr105-20261210/VALIDATION.md`.
