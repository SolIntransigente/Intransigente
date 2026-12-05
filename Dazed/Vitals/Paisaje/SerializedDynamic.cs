using Newtonsoft.Json;

namespace Dazed.Vitals.Paisaje;

[method: JsonConstructor]
public readonly struct SerializedDynamic(string typeName, string[] fieldsAndParameters, object[] values, SerializedGeometry? geometry)
{
    [JsonProperty("T")] public readonly string TypeName = typeName;
    [JsonProperty("F")] public readonly string[] FieldsAndParameters = fieldsAndParameters;
    [JsonProperty("V")] public readonly object[] Values = values;
    [JsonProperty("G")] public readonly SerializedGeometry? Geometry = geometry;
}