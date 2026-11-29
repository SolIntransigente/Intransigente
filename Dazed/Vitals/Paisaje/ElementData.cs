using Newtonsoft.Json;

namespace Dazed.Vitals.Paisaje;

[method: JsonConstructor]
public readonly struct SerializedElementData(SerializedDynamic? dynamic, SerializedGeometry? geometry)
{
	[JsonProperty("d")] public readonly SerializedDynamic? Dynamic = dynamic;
	[JsonProperty("g")] public readonly SerializedGeometry? Geometry = geometry;
}