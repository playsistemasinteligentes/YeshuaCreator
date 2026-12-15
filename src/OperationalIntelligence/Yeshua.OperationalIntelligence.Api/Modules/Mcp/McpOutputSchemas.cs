using System.Text.Json;
using System.Text.Json.Nodes;

namespace Yeshua.OperationalIntelligence.Api.Modules.Mcp;

// Static contracts, built once. Dynamic telemetry/SQL values deliberately remain JSON.
public static class McpOutputSchemas
{
    private static readonly IReadOnlyDictionary<string, JsonElement> Schemas = Build();
    private static readonly JsonElement Empty = JsonSerializer.SerializeToElement(new { type = "object" });

    public static JsonElement For(string name) => Schemas.TryGetValue(name.Replace('.', '_'), out var schema) ? schema : Empty;

    private static IReadOnlyDictionary<string, JsonElement> Build()
    {
        var text = Type("string");
        var integer = Type("integer");
        var number = Type("number");
        var boolean = Type("boolean");
        var strings = Array(text);
        var json = new JsonObject();
        var build = Object(("buildId", text), ("application", text), ("version", text),
            ("commitSha", Nullable(text)), ("sourceSolution", text), ("generatedAtUtc", text));
        build["properties"]!["correlationVersion"] = integer.DeepClone();
        var file = Object(("file", text), ("reason", text), ("artifactKind", text),
            ("sourceRole", text), ("ownership", text), ("editable", boolean), ("sourceOfTruth", text));
        var match = Object(("symbolId", text), ("matchKind", text), ("symbolKind", text),
            ("qualifiedName", text), ("file", Nullable(text)), ("startLine", Nullable(integer)), ("endLine", Nullable(integer)));
        match["properties"]!["symbolKey"] = Nullable(text);
        var reference = Object(("kind", text), ("symbol", text), ("accessKind", Nullable(text)),
            ("containingFunction", Nullable(text)), ("file", text), ("line", integer), ("column", integer));
        var chain = Object(("direction", text), ("depth", integer), ("path", text),
            ("referenceFile", Nullable(text)), ("referenceLine", Nullable(integer)), ("isRoot", boolean));
        chain["properties"]!["symbolKey"] = Nullable(text);
        var evidence = Object(("source", text), ("evidenceType", text), ("description", text),
            ("application", text), ("version", text), ("collectedAtUtc", text), ("confidence", number), ("data", json));
        var questionContext = Object(("buildId", text), ("application", text), ("version", text),
            ("question", Nullable(text)), ("purpose", text), ("agentInstruction", text), ("sourceSolution", text),
            ("generatedAtUtc", text), ("summary", Object(("symbolCount", integer), ("readReferenceCount", integer),
                ("writeReferenceCount", integer), ("otherReferenceCount", integer), ("callChainCount", integer), ("sourceFileCount", integer))),
            ("sourceFiles", Array(Object(("file", text), ("score", integer), ("reasons", strings), ("relevantLines", Array(integer)),
                ("artifactKind", text), ("sourceRole", text), ("ownership", text), ("editable", boolean), ("sourceOfTruth", text)))),
            ("warnings", strings));
        var signal = Object(("kind", text), ("symbol", text), ("file", Nullable(text)),
            ("line", Nullable(integer)), ("evidence", text), ("confidence", number));
        var logSource = Object(("extractedSignals", Array(signal)), ("context", Nullable(questionContext)),
            ("sourceContents", Array(Object(("file", text), ("score", integer), ("reasons", strings),
                ("relevantLines", Array(integer)), ("artifactKind", text), ("sourceRole", text),
                ("ownership", text), ("editable", boolean), ("sourceOfTruth", text), ("content", text), ("truncated", boolean)))),
            ("evidence", Array(evidence)), ("warnings", strings));
        var telemetry = Object(("source", text), ("query", text), ("fromUtc", Nullable(text)),
            ("toUtc", Nullable(text)), ("httpStatusCode", Nullable(integer)), ("data", json), ("warnings", strings));
        var dashboardSummary = Object(("uid", text), ("title", text), ("version", integer),
            ("panelCount", integer), ("tags", strings), ("sourceFile", text));
        var dashboardVariable = Object(("name", text), ("label", text), ("type", text),
            ("query", Nullable(text)), ("includeAll", boolean), ("multi", boolean));
        var threshold = Object(("color", text), ("value", Nullable(number)));
        var fieldOverride = Object(("matcher", text), ("matchValue", Nullable(text)),
            ("unit", Nullable(text)), ("minimum", Nullable(number)), ("maximum", Nullable(number)));
        var queryTarget = Object(("refId", text), ("datasource", Nullable(text)), ("queryLanguage", text),
            ("query", Nullable(text)), ("queryMode", text), ("legend", Nullable(text)), ("interval", Nullable(text)));
        var panelTechnical = Object(("unit", Nullable(text)), ("minimum", Nullable(number)), ("maximum", Nullable(number)),
            ("reducers", strings), ("thresholds", Array(threshold)), ("fieldOverrides", Array(fieldOverride)),
            ("targets", Array(queryTarget)));
        var panel = Object(("id", integer), ("title", text), ("type", text), ("description", text),
            ("semanticSections", Map(text)), ("normalizationStatus", text),
            ("layout", Object(("x", integer), ("y", integer), ("width", integer), ("height", integer))),
            ("technical", panelTechnical), ("reviewHints", strings), ("rawConfiguration", Nullable(json)));
        var dashboardCatalog = Object(("generatedAtUtc", text), ("dashboards", Array(dashboardSummary)), ("warnings", strings));
        var dashboardContract = Object(("generatedAtUtc", text), ("uid", text), ("title", text),
            ("description", text), ("version", integer), ("schemaVersion", integer), ("panelCount", integer),
            ("tags", strings), ("sourceFile", text), ("variables", Array(dashboardVariable)),
            ("panels", Array(panel)), ("warnings", strings));
        var diseaseCounts = Object(("total", integer), ("excessiveWait", integer),
            ("staleProcessing", integer), ("recurrentExecution", integer),
            ("repeatedFailure", integer), ("terminalFailure", integer));
        var queueHealth = Object(("environment", text), ("service", text), ("operation", text),
            ("queue", text), ("overallStatus", text), ("overallLabel", text),
            ("queueStatus", text), ("queueStatusLabel", text), ("itemStatus", text),
            ("itemStatusLabel", text), ("reason", text), ("recommendedAction", text),
            ("eligibleBacklog", integer), ("oldestEligibleAgeSeconds", integer),
            ("sampleAgeSeconds", integer), ("heartbeatAgeSeconds", Nullable(integer)),
            ("processedLastFiveMinutes", number), ("diseases", diseaseCounts));
        var queueHealthResult = Object(("generatedAtUtc", text),
            ("summary", Object(("totalQueues", integer), ("healthyQueues", integer),
                ("degradedQueues", integer), ("sickQueues", integer),
                ("unavailableQueues", integer), ("totalSickItems", integer))),
            ("queues", Array(queueHealth)), ("warnings", strings));
        var queueItemEvidence = Object(("observedAtUtc", Nullable(text)), ("tenantId", integer), ("queue", text),
            ("itemType", text), ("itemReference", text), ("disease", text), ("severity", text),
            ("eligibleAgeSeconds", integer), ("processingAgeSeconds", integer),
            ("executionCount", integer), ("retryCount", integer), ("lastOutcome", text),
            ("operationalEntityId", Nullable(text)), ("rootOperationId", Nullable(text)),
            ("executionId", Nullable(text)), ("errorSignature", Nullable(text)));
        var queueItemTrace = Object(("status", text), ("query", Nullable(text)),
            ("matchCount", integer), ("executionId", Nullable(text)),
            ("rootOperationId", Nullable(text)), ("data", Nullable(json)));
        var queueItemDiagnosis = Object(("generatedAtUtc", text), ("queue", text),
            ("itemReference", text), ("healthStatus", text), ("disease", text),
            ("diseaseMeaning", text), ("causeClassification", text), ("causeConfidence", text),
            ("explanation", text), ("latestEvidence", Nullable(queueItemEvidence)),
            ("trace", queueItemTrace), ("recommendedActions", strings), ("warnings", strings));
        var queueSickItems = Object(("generatedAtUtc", text), ("queue", text),
            ("healthStatus", text), ("itemCount", integer), ("diseaseCounts", Map(integer)),
            ("items", Array(queueItemEvidence)), ("recommendedNextStep", text), ("warnings", strings));
        var queueItemDiagnosisOutput = new JsonObject
        {
            ["type"] = "object",
            ["anyOf"] = new JsonArray(queueSickItems.DeepClone(), queueItemDiagnosis.DeepClone())
        };
        var logs = new JsonObject
        {
            ["type"] = "object",
            ["anyOf"] = new JsonArray(telemetry.DeepClone(), Object(("telemetry", telemetry),
                ("knowledgeReferences", Nullable(logSource)), ("warnings", strings)))
        };
        var accountStatus = Object(("sessionId", text), ("state", text), ("queuePaused", boolean),
            ("account", Nullable(Object(("type", text), ("email", Nullable(text)), ("planType", Nullable(text))))),
            ("login", Nullable(Object(("loginId", text), ("verificationUrl", text), ("userCode", text), ("waitingUntilUtc", text)))),
            ("limits", Array(Object(("limitId", text), ("primary", Nullable(Window())), ("secondary", Nullable(Window()))))),
            ("instruction", text));
        var health = Object(("mcp", text), ("loki", text), ("tempo", text), ("prometheus", text));
        // Partial backend health fixtures/implementations remain compatible.
        health["required"] = new JsonArray("mcp");
        var searchArguments = JsonSerializer.SerializeToNode(McpToolSchemas.SourceSearch())!;
        foreach (var name in new[] { "application", "version", "buildId", "query", "file", "line", "endLine" })
            searchArguments["properties"]![name] = Nullable(searchArguments["properties"]![name]!);
        var deployStep = new JsonObject
        {
            ["type"] = "object", ["properties"] = new JsonObject
            {
                ["module"] = text.DeepClone(), ["stage"] = text.DeepClone(), ["timestampUtc"] = text.DeepClone(),
                ["durationSeconds"] = number.DeepClone(), ["exitCode"] = integer.DeepClone(),
                ["images"] = strings.DeepClone(), ["diagnostic"] = text.DeepClone()
            },
            ["required"] = new JsonArray("module", "stage"), ["additionalProperties"] = false
        };
        var deployEvent = new JsonObject
        {
            ["type"] = "object", ["properties"] = new JsonObject
            {
                ["event"] = text.DeepClone(), ["requestId"] = text.DeepClone(), ["target"] = text.DeepClone(),
                ["environment"] = text.DeepClone(), ["module"] = text.DeepClone(), ["stage"] = text.DeepClone(),
                ["timestampUtc"] = text.DeepClone(), ["sequence"] = integer.DeepClone(), ["sha"] = text.DeepClone(),
                ["durationSeconds"] = number.DeepClone(), ["exitCode"] = integer.DeepClone(),
                ["status"] = text.DeepClone(), ["startedAtUtc"] = text.DeepClone(),
                ["elapsedSeconds"] = number.DeepClone(), ["images"] = strings.DeepClone(), ["message"] = text.DeepClone()
            },
            ["required"] = new JsonArray("event", "sequence", "timestampUtc"), ["additionalProperties"] = false
        };
        var schemas = new Dictionary<string, JsonNode>(StringComparer.Ordinal)
        {
            ["yeshua_deploy"] = new JsonObject
            {
                ["type"] = "object",
                ["properties"] = new JsonObject
                {
                    ["requestId"] = text.DeepClone(), ["target"] = text.DeepClone(),
                    // Optional legacy receipt field; never accepted for new execution.
                    ["releaseTag"] = text.DeepClone(), ["status"] = text.DeepClone(),
                    ["startedAtUtc"] = text.DeepClone(),
                    ["finishedAtUtc"] = text.DeepClone(), ["exitCode"] = integer.DeepClone(),
                    ["instruction"] = text.DeepClone(),
                    ["sha"] = text.DeepClone(), ["durationSeconds"] = number.DeepClone(),
                    ["currentStep"] = deployStep.DeepClone(), ["lastCompletedStep"] = deployStep.DeepClone(),
                    ["lastProgressUtc"] = text.DeepClone(), ["lastHeartbeatUtc"] = text.DeepClone(),
                    ["heartbeatStale"] = boolean.DeepClone(), ["error"] = deployStep.DeepClone(),
                    ["checkpoints"] = Array(deployEvent), ["nextCursor"] = text.DeepClone(),
                    ["hasMore"] = boolean.DeepClone(), ["cursorTruncated"] = boolean.DeepClone(),
                    ["telemetrySource"] = text.DeepClone(),
                    ["observability"] = Object(("dashboardUid", text), ("logsQuery", text), ("metricsQuery", text), ("available", boolean), ("data", json))
                },
                ["required"] = new JsonArray("status"), ["additionalProperties"] = false
            },
            ["yeshua_business_applications"] = Object(("applications", Array(Object(("id", text))))),
            ["yeshua_business_operations"] = JsonNode.Parse(Central.BusinessMcp.BusinessDiscoveryContract.OperationsOutput.GetRawText())!,
            ["yeshua_business_execute"] = Object(("outcome", text), ("correlationId", text), ("httpStatus", Nullable(integer)), ("data", Nullable(json))),
            ["yeshua_health"] = health,
            ["yeshua_explorer"] = Object(("guide", text)),
            ["yeshua_app_explore"] = Object(("scope", text), ("retrievedAtUtc", text), ("catalogUrl", text),
                ("applications", Array(Object(("application", text), ("title", text), ("entryUrl", text),
                    ("loginUrl", text), ("registerUrl", text), ("recoveryUrl", text), ("screens", strings)))),
                ("sources", Array(Object(("url", text), ("content", text)))), ("notice", text)),
            ["yeshua_source_search"] = Object(("kind", text), ("build", Nullable(build)),
                ("applications", Array(Object(("applicationId", text), ("name", text), ("buildCount", integer)))),
                ("builds", Array(build)), ("matches", Array(match)), ("references", Array(reference)),
                ("chains", Array(chain)), ("sourceFiles", Array(file)),
                ("snippets", Array(Object(("file", text), ("startLine", integer), ("endLine", integer),
                    ("totalLines", integer), ("content", text), ("complete", boolean)))),
                ("next", Array(Object(("reason", text), ("arguments", searchArguments), ("url", text)))), ("warnings", strings)),
            ["yeshua_logs_query"] = logs,
            ["yeshua_errors_query"] = logs,
            ["yeshua_traces_query"] = telemetry,
            ["yeshua_metrics_query"] = telemetry,
            ["yeshua_storage_usage"] = Object(("reportPath", text), ("retrievedAtUtc", text),
                ("ageSeconds", number), ("isStale", boolean), ("report", json), ("warnings", strings)),
            ["yeshua_observability_dashboards_list"] = dashboardCatalog,
            ["yeshua_observability_dashboard_get"] = dashboardContract,
            ["yeshua_queue_health_query"] = queueHealthResult,
            ["yeshua_queue_item_diagnose"] = queueItemDiagnosisOutput,
            ["yeshua_logs_source_context"] = logSource,
            ["yeshua_database_select"] = Object(("connection", text), ("executedAtUtc", text),
                ("elapsedMilliseconds", integer), ("rowCount", integer), ("truncated", boolean),
                ("columns", Array(Object(("name", text), ("dataType", text)))),
                ("rows", Array(new JsonObject { ["type"] = "object", ["additionalProperties"] = true })), ("warnings", strings)),
            ["yeshua_task_send"] = Object(("taskId", text), ("requestId", text), ("status", text),
                ("acceptedAtUtc", text), ("duplicate", boolean)),
            ["yeshua_task_read"] = Object(("tasks", Array(Object(("selectionNumber", Nullable(integer)),
                    ("taskId", text), ("title", text), ("status", text), ("createdAtUtc", text), ("updatedAtUtc", text)))),
                ("messages", Array(Object(("requestId", text), ("status", text), ("message", text), ("mode", text), ("baseRef", Nullable(text)),
                    ("executionLimitSeconds", Nullable(integer)), ("stopReason", Nullable(text)),
                    ("startedAtUtc", Nullable(text)), ("lastHeartbeatAtUtc", Nullable(text)),
                    ("lastProgressAtUtc", Nullable(text)), ("heartbeatStale", boolean),
                    ("response", Nullable(text)), ("progress", Nullable(text)), ("createdAtUtc", text), ("updatedAtUtc", text)))),
                ("instruction", text), ("activeExecution", Nullable(Object(("taskId", text), ("requestId", text), ("restartRequested", boolean))))),
            ["yeshua_agent_restart"] = Object(("taskId", text), ("requestId", text), ("status", text), ("instruction", text)),
            ["yeshua_codex_status"] = accountStatus,
            ["yeshua_codex_auth"] = Object(("requestId", text), ("action", text), ("duplicate", boolean), ("status", accountStatus))
        };
        schemas["yeshua_source_search"]["properties"]!["documentation"] = Array(Object(
            ("elementId", text), ("kind", text), ("name", text), ("commitSha", text),
            ("navigation", Object(("tool", text), ("arguments", JsonNode.Parse(Central.BusinessMcp.BusinessDiscoveryContract.OperationsInput)!)))));
        schemas["yeshua_business_applications"]["properties"]!["applications"]!["items"]!["properties"]!["documentation"] = Nullable(json);
        return schemas.ToDictionary(pair => pair.Key, pair => JsonSerializer.SerializeToElement(pair.Value), StringComparer.Ordinal);
    }

    private static JsonObject Window() => Object(("usedPercent", Type("number")),
        ("windowDurationMins", Nullable(Type("integer"))), ("resetsAt", Nullable(Type("integer"))));
    private static JsonObject Type(string type) => new() { ["type"] = type };
    private static JsonObject Array(JsonNode item) => new() { ["type"] = "array", ["items"] = item.DeepClone() };
    private static JsonObject Map(JsonNode item) => new() { ["type"] = "object", ["additionalProperties"] = item.DeepClone() };
    private static JsonObject Nullable(JsonNode item) => new() { ["anyOf"] = new JsonArray(item.DeepClone(), Type("null")) };
    private static JsonObject Object(params (string Name, JsonNode Schema)[] fields) => new()
    {
        ["type"] = "object",
        ["properties"] = new JsonObject(fields.Select(field => KeyValuePair.Create<string, JsonNode?>(field.Name, field.Schema.DeepClone()))),
        ["required"] = new JsonArray(fields.Select(field => (JsonNode?)JsonValue.Create(field.Name)).ToArray()),
        ["additionalProperties"] = false
    };
}
