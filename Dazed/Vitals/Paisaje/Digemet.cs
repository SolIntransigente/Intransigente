using System.Numerics;
using Dazed.Vitals.Rendering;

namespace Dazed.Vitals.Paisaje;

/// <summary>
/// (Di)namic (Ge)o(me)try that is present inside a paisaje, is constructed in the level editor but functions like an entity
/// </summary>
public abstract class Digemet : PaisajeObject, IDynamic, IGeometry
{
    public Transform Transformation => m_transform;
    private Transform m_transform = null!;

    public GemetRenderer Renderer => m_renderer;

    public bool Exists => m_exists;
    private bool m_exists;

    private GemetRenderer m_renderer = null!;
    public ushort SectionID => CullingData.EntitySectionID;

    //SectionID is ignored, as it has no effect on dynamic level geometry
    public void AssignData(string pathToMaterialData, float[] verts, float[] texCoords, ushort[] indices, ushort sectionID)
    {
        // Vector3 center = Vector3.Zero;
        float centerX = 0;
        float centerY = 0;
        float centerZ = 0;
        for(short i = 0; i < verts.Length;)
        {
            short offset = 0;
            centerX += verts[i + offset++];
            centerY += verts[i + offset++];
            centerZ += verts[i + offset++];
            i += offset;
        }
        float factor = (1f / verts.Length / 3f);
        // center /= verts.Length / 3f;
        centerX = centerX * factor;
        centerY = centerY * factor;
        centerZ = centerZ * factor;
        float[] newVerts = new float[verts.Length];
        //Offsets vertex positions to then assign the position of the Gemet at the center of all its vertex
        for(int v = 0; v < verts.Length;)
        {
            short offset = 0;
            newVerts[v + offset] = (verts[v + offset++] - centerX);
            newVerts[v + offset] = (verts[v + offset++] - centerY);
            newVerts[v + offset] = (verts[v + offset++] - centerZ);
            v += offset;
        }

        m_renderer = new(pathToMaterialData, newVerts, texCoords, indices);
        m_transform = new () {Position = new(centerX, centerY, centerZ)};
        m_exists = true;
    }

    public override void DrawUpdate(in RenderingData data, in CullingData cullingData)
    {
        IGeometry.Draw(Renderer, SectionID, data, cullingData);
    }

    public void Destroy()
    {
        if (!m_exists)
            return;
        m_exists = false;
        m_renderer.Dispose();
    }
}