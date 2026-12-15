SET NOCOUNT ON;

IF COL_LENGTH(N'OI_Builds', N'CorrelationVersion') IS NULL
    ALTER TABLE OI_Builds ADD CorrelationVersion INT NOT NULL CONSTRAINT DF_OI_Builds_CorrelationVersion DEFAULT (1);

IF OBJECT_ID(N'OI_SymbolReferences', N'U') IS NULL
BEGIN
    CREATE TABLE OI_SymbolReferences
    (
        ReferenceId UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        BuildId UNIQUEIDENTIFIER NOT NULL,
        TargetSymbolId UNIQUEIDENTIFIER NOT NULL,
        ContainingFunctionId UNIQUEIDENTIFIER NULL,
        FileId UNIQUEIDENTIFIER NOT NULL,
        ReferenceKind NVARCHAR(40) NOT NULL,
        Line INT NOT NULL,
        ColumnNumber INT NOT NULL,
        ResolutionKind NVARCHAR(40) NOT NULL
    );
END;

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'OI_SymbolReferences') AND name=N'IX_OI_SymbolReferences_Target')
    CREATE INDEX IX_OI_SymbolReferences_Target ON OI_SymbolReferences(BuildId, TargetSymbolId)
        INCLUDE (ContainingFunctionId, FileId, ReferenceKind, Line, ColumnNumber);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'OI_SymbolReferences') AND name=N'IX_OI_SymbolReferences_File')
    CREATE INDEX IX_OI_SymbolReferences_File ON OI_SymbolReferences(BuildId, FileId, Line)
        INCLUDE (TargetSymbolId, ContainingFunctionId, ReferenceKind, ColumnNumber);
