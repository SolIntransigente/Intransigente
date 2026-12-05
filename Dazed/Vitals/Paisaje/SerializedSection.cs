using Newtonsoft.Json;

namespace Dazed.Vitals.Paisaje;

public readonly struct SerializedSection
{
    [JsonProperty("S")] public readonly ushort SectionID;
    [JsonProperty("G")] public readonly SerializedGeometry[] Geometry;

    [JsonConstructor]
    public SerializedSection(ushort sectionID, SerializedGeometry[] geometry)
    {
        SectionID = sectionID;
        Geometry = geometry;
    }
}