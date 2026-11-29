namespace Dazed.Vitals.Rendering;

public readonly struct CullingData
{
    ///<summary>
    ///The reserved number for entities' section id, for classes like dynamic level geometry (which should always be drawn independently of drawn sections)
    ///</summary>
    // ? This should not be here (?)
    public const ushort EntitySectionID = ushort.MaxValue;
    public readonly HashSet<ushort> DrawnSections;

    internal CullingData(ushort[] drawnSections) => DrawnSections = [.. drawnSections];

    public bool Validate(ushort sectionID)
    {
        if (sectionID == EntitySectionID)
            return true;
        return DrawnSections.Contains(sectionID);
    }
}