using Newtonsoft.Json;

namespace Dazed.Vitals.Paisaje;

[method: JsonConstructor]
public readonly struct SerializedPaisaje(SerializedDynamic[] dynamics, SerializedSection[] sections, PaisajeVariables variables, int count)
{
    [JsonProperty("D")] public readonly SerializedDynamic[] Dynamics = dynamics;
    [JsonProperty("S")] public readonly SerializedSection[] Sections = sections;
    [JsonProperty("V")] public readonly PaisajeVariables PaisajeVariables = variables;
    [JsonProperty("C")] public readonly int ElementsCount = count;
}