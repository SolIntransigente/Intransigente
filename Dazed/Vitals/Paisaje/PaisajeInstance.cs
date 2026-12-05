using Dazed.Vitals.Rendering;

namespace Dazed.Vitals.Paisaje;

public class PaisajeInstance
{
    private readonly PaisajeObject[] m_objects;
    private readonly uint[] m_dynamicObjsIndices;
    
    public PaisajeVariables PaisajeVariables => m_vars;
    private PaisajeVariables m_vars;

    private readonly uint m_currentIndex;
    
    public PaisajeInstance(string assetAbsolutePath)
    {
        var spOperation = Cereal.LoadData<SerializedPaisaje>(assetAbsolutePath);
        spOperation.ThrowIfUnsuccessful();
        var sp = spOperation.Value;
        m_objects = new PaisajeObject[sp.ElementsCount];
        List<uint> indicesToDynamics = [];

        m_vars = sp.PaisajeVariables;
        uint objIndex = 0;
        for (ushort i = 0; i < sp.Dynamics.Length; i++)
        {
            var obj = PaisajeObject.ConstructDynamic(Mundo.GetElementType(sp.Dynamics[i].TypeName), m_currentIndex++, sp.Dynamics[i]);
            indicesToDynamics.Add(objIndex);
            m_objects[objIndex++] = obj;
        }
        m_dynamicObjsIndices = [.. indicesToDynamics];
        for (ushort s = 0; s < sp.Sections.Length; s++)
            for (ushort i = 0; i < sp.Sections[s].Geometry.Length; i++)
            {
                var geo = sp.Sections[s].Geometry[i];
                var obj = PaisajeObject.ConstructGeometry(m_currentIndex++, s, geo);
                m_objects[objIndex++] = obj;
            }
    }

    public void Render(in RenderingData data, in CullingData cullingData)
    {
        foreach (var obj in m_objects)
            obj.DrawUpdate(data, cullingData);
    }

    internal void Destroy()
    {
        foreach(var index in m_dynamicObjsIndices)
           ((IDynamic)(m_objects[index])).Destroy();
    }
}