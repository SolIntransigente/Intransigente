using Dazed.Vitals.Rendering;
namespace Dazed.Vitals.Paisaje;
public interface IGeometry
{
    public GemetRenderer Renderer {get;}
    public ushort SectionID { get; }

    public void AssignData(string pathToMaterialData, float[] verts, float[] texCoords, ushort[] indices, ushort sectionID);
    public static void Draw(GemetRenderer renderer, ushort sectionID, in RenderingData data, in CullingData cullingData)
    {
        if (!cullingData.Validate(sectionID))
            return;
        renderer.Draw(data);
    }
}