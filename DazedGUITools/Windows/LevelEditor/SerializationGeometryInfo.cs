using System;
using System.Diagnostics.CodeAnalysis;

namespace DazedGUITools.Windows.LevelEditor.Representations;

public readonly struct SerializationGeometryInfo(ushort sectionID, string materialPath) : IEquatable<SerializationGeometryInfo>
{
    public readonly ushort SectionID = sectionID;
    public readonly string MaterialPath = materialPath;

    public override bool Equals([NotNullWhen(true)] object? obj) => obj != null && ((SerializationGeometryInfo)obj).GetHashCode() == this.GetHashCode();
    public override int GetHashCode() => SectionID.GetHashCode() + MaterialPath.GetHashCode();
    public bool Equals(SerializationGeometryInfo other) => Equals(obj: other);

    public static bool operator ==(SerializationGeometryInfo left, SerializationGeometryInfo right) => left.Equals(right);

    public static bool operator !=(SerializationGeometryInfo left, SerializationGeometryInfo right) => !(left == right);
}