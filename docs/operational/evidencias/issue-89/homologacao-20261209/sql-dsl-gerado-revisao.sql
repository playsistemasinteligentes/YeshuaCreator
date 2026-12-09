-- Gerado offline para revisao. Nao executar diretamente.
-- Extraido da saida do teste de geracao offline.
-- M000006: tabelas diagnosticas e suas FKs standard
 CREATE TABLE [SessaoDiagnosticaChamado] ([Id] VARCHAR(32)  PRIMARY KEY  , [ChamadoId] VARCHAR(32)   NOT NULL, [EstadoJson] VARCHAR(MAX)   NULL, [TenantID] INT   NULL, [Deleted] BIT   NULL, [Changed] DATETIME   NULL, [UserId] INT   NULL, [OperationalEntityId] VARCHAR(32)   NOT NULL);
 CREATE TABLE [PacoteEvidenciaDiagnostica] ([Id] VARCHAR(32)  PRIMARY KEY  , [ManifestoJson] VARCHAR(MAX)   NULL, [TenantID] INT   NULL, [Deleted] BIT   NULL, [Changed] DATETIME   NULL, [UserId] INT   NULL, [OperationalEntityId] VARCHAR(32)   NOT NULL);

IF OBJECT_ID(N'SessaoDiagnosticaChamado', N'U') IS NOT NULL
   AND OBJECT_ID(N'yTenant', N'U') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_SessaoDiagnosticaChamado_yTenant_TenantID')
BEGIN
    ALTER TABLE [SessaoDiagnosticaChamado]
    ADD CONSTRAINT [FK_SessaoDiagnosticaChamado_yTenant_TenantID]
    FOREIGN KEY([TenantID])
    REFERENCES [yTenant]([Id]);
END;

IF OBJECT_ID(N'SessaoDiagnosticaChamado', N'U') IS NOT NULL
   AND OBJECT_ID(N'yUser', N'U') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_SessaoDiagnosticaChamado_yUser_UserId')
BEGIN
    ALTER TABLE [SessaoDiagnosticaChamado]
    ADD CONSTRAINT [FK_SessaoDiagnosticaChamado_yUser_UserId]
    FOREIGN KEY([UserId])
    REFERENCES [yUser]([Id]);
END;

IF OBJECT_ID(N'PacoteEvidenciaDiagnostica', N'U') IS NOT NULL
   AND OBJECT_ID(N'yTenant', N'U') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_PacoteEvidenciaDiagnostica_yTenant_TenantID')
BEGIN
    ALTER TABLE [PacoteEvidenciaDiagnostica]
    ADD CONSTRAINT [FK_PacoteEvidenciaDiagnostica_yTenant_TenantID]
    FOREIGN KEY([TenantID])
    REFERENCES [yTenant]([Id]);
END;

IF OBJECT_ID(N'PacoteEvidenciaDiagnostica', N'U') IS NOT NULL
   AND OBJECT_ID(N'yUser', N'U') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_PacoteEvidenciaDiagnostica_yUser_UserId')
BEGIN
    ALTER TABLE [PacoteEvidenciaDiagnostica]
    ADD CONSTRAINT [FK_PacoteEvidenciaDiagnostica_yUser_UserId]
    FOREIGN KEY([UserId])
    REFERENCES [yUser]([Id]);
END;
-- M000007: sem SQL de schema
-- S000010: colunas opcionais de identidade
     ALTER TABLE [ySaga] ADD [DiagnosticSessionId]  VARCHAR(32)   NULL;   ALTER TABLE [ySaga] ADD [DiagnosticPolicyRevision]  VARCHAR(32)   NULL;   ALTER TABLE [ySaga] ADD [DiagnosticStartedAtUtc]  DATETIME   NULL;
     ALTER TABLE [ySagaStep] ADD [DiagnosticSessionId]  VARCHAR(32)   NULL;   ALTER TABLE [ySagaStep] ADD [DiagnosticPolicyRevision]  VARCHAR(32)   NULL;   ALTER TABLE [ySagaStep] ADD [DiagnosticStartedAtUtc]  DATETIME   NULL;
     ALTER TABLE [yInbox] ADD [DiagnosticSessionId]  VARCHAR(32)   NULL;   ALTER TABLE [yInbox] ADD [DiagnosticPolicyRevision]  VARCHAR(32)   NULL;   ALTER TABLE [yInbox] ADD [DiagnosticStartedAtUtc]  DATETIME   NULL;
     ALTER TABLE [yOutbox] ADD [DiagnosticSessionId]  VARCHAR(32)   NULL;   ALTER TABLE [yOutbox] ADD [DiagnosticPolicyRevision]  VARCHAR(32)   NULL;   ALTER TABLE [yOutbox] ADD [DiagnosticStartedAtUtc]  DATETIME   NULL;