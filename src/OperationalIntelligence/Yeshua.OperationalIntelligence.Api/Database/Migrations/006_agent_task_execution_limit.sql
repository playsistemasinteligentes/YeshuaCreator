-- Existing orders intentionally keep NULL (no implicit limit or inferred reason).
ALTER TABLE OI_AgentTaskMessages ADD
    ExecutionLimitSeconds INT NULL,
    StopReason VARCHAR(40) NULL,
    StartedAtUtc DATETIME2(7) NULL,
    LastHeartbeatAtUtc DATETIME2(7) NULL,
    LastProgressAtUtc DATETIME2(7) NULL;

-- Compile this constraint only after ALTER TABLE has created its column.
-- The migration runner submits each resource as one SQL Server batch.
EXEC(N'ALTER TABLE OI_AgentTaskMessages ADD CONSTRAINT CK_OI_AgentTaskMessages_ExecutionLimit
    CHECK (ExecutionLimitSeconds IS NULL OR ExecutionLimitSeconds BETWEEN 1 AND 4294967)');
ALTER TABLE OI_AgentTaskMessages DROP CONSTRAINT CK_OI_AgentTaskMessages_Status;
ALTER TABLE OI_AgentTaskMessages ADD CONSTRAINT CK_OI_AgentTaskMessages_Status
    CHECK (Status IN ('Queued', 'Running', 'Completed', 'Failed', 'Interrupted', 'Paused', 'Cancelled'));
