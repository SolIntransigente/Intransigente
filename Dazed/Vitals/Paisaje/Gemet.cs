using Dazed.Vitals.Rendering;

namespace Dazed.Vitals.Paisaje;

/// <summary>
/// (Ge)o(met)ry object present in a paisaje instance, contains all the vertices that use certain material inside a section.
/// </summary>
public class Gemet : PaisajeObject, IGeometry
{
    public GemetRenderer Renderer => m_renderer;
    private GemetRenderer m_renderer = null!;

    public ushort SectionID { get; private set;}

    public void AssignData(string pathToMaterialData, float[] verts, float[] texCoords, ushort[] indices, ushort sectionID)
    {
        m_renderer = new(pathToMaterialData, verts, texCoords, indices);
        SectionID = sectionID;
    }
    public override void DrawUpdate(in RenderingData data, in CullingData cullingData)
    {
        IGeometry.Draw(Renderer, SectionID, data, cullingData);
    }
}