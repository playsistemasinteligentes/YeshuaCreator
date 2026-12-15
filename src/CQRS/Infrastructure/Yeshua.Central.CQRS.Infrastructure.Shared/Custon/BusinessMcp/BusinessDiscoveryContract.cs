using System.Text.Json;
using System.Text.Json.Nodes;

namespace Central.BusinessMcp;

// One wire contract for both adapters of the existing MCP. Discovery remains
// metadata-only; none of these fields changes destination authorization.
public static class BusinessDiscoveryContract
{
    public const string OperationsInput = """
    {"type":"object","properties":{
      "application":{"type":"string","minLength":1,"maxLength":100},
      "query":{"type":["string","null"],"maxLength":200},
      "operation":{"type":["string","null"],"maxLength":300},
      "element":{"type":"string","minLength":1,"maxLength":1500,"description":"Exact typed DSL element ID returned in documentation. Returns that document and paginated relations; do not combine with operation/query."},
      "offset":{"type":"integer","minimum":0},
      "limit":{"type":"integer","minimum":1,"maximum":50}
    },"required":["application"],"additionalProperties":false}
    """;
    public static JsonElement OperationsOutput { get; } = BuildOutput();

    private static JsonElement BuildOutput()
    {
        var schema = JsonNode.Parse("""
        {"type":"object","properties":{
          "operations":{"type":"array","items":{"type":"object","properties":{
            "application":{"type":"string"},"id":{"type":"string"},"description":{"type":"string"},
            "documentation":{"type":"object"},
            "inputSchema":{},"outputSchema":{},"method":{"type":"string"},"path":{"type":"string"},
            "requiresAuthentication":{"type":"boolean"},
            "requestContentTypes":{"type":"array","items":{"type":"string"}},
            "responseContentTypes":{"type":"array","items":{"type":"string"}},
            "structuredParameters":{"type":"boolean"}
          },"required":["application","id","description","inputSchema","outputSchema","method","path",
              "requiresAuthentication","requestContentTypes","responseContentTypes","structuredParameters"],"additionalProperties":false}},
          "total":{"type":"integer","minimum":0},"offset":{"type":"integer","minimum":0},
          "element":{"type":"object"},"paginationTarget":{"const":"relations"},
          "limit":{"type":"integer","minimum":1,"maximum":50},
          "next":{"anyOf":[{"type":"null"},{"type":"object","properties":{
            "tool":{"type":"string","const":"yeshua_business_operations"},"arguments":{}
          },"required":["tool","arguments"],"additionalProperties":false}]}
        },"required":["operations","total","offset","limit","next"],"additionalProperties":false}
        """)!;
        schema["properties"]!["next"]!["anyOf"]![1]!["properties"]!["arguments"] = JsonNode.Parse(OperationsInput);
        return JsonSerializer.SerializeToElement(schema);
    }
}
