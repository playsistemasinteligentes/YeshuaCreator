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
da fixture e skips. O PR #105 estava aberto/draft no head remoto
`8d50ba246eaafa30bbb96d7c9cffa66d99ac1bec`, sem checks publicados. A publicação
pelo aplicativo das alterações posteriores àquele head ainda requer verificação.
