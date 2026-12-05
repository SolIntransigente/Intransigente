using Newtonsoft.Json;

namespace Dazed.Vitals.Paisaje;

[method: JsonConstructor]
public readonly struct SerializedGeometry(float[] vertData, float[] texCoords, ushort[] indices, string materialDataPath)
{
    [JsonProperty("v")] public readonly float[] VertexData = vertData;
    [JsonProperty("t")] public readonly float[] TextureCoordinates = texCoords;
    [JsonProperty("i")] public readonly ushort[] Indices = indices;
    [JsonProperty("m")] public readonly string MaterialDataPath = materialDataPath;
}