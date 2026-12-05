using Dazed.Vitals.Rendering;
using OpenTK.Graphics.OpenGL;

namespace Dazed.Vitals.Paisaje;

public class GemetRenderer : IDisposable
{
    private const byte ByteSizeOfShort = 2;
    private readonly ushort m_indicesCount;

    public Material GemetMaterial => m_mat;
    private readonly Material m_mat;

    private readonly int m_vao;

    public GemetRenderer(string pathToMaterialData, float[] verts, float[] texCoords, ushort[] indices)
    {
        if(verts == null || verts.Length == 0 || texCoords == null || texCoords.Length == 0 || indices == null || indices.Length == 0)
        {
            Scriptorium.Error("A paisaje geometry object tried to be created with empty or null arguments", DazedInstance.LoggingDomain);
            Scriptorium.Error($"verts array is <{(verts == null ? "null" : "empty")}>", DazedInstance.LoggingDomain);
            Scriptorium.Error($"Texture coordinates array is <{(texCoords == null ? "null" : "empty")}>", DazedInstance.LoggingDomain);
            Scriptorium.Error($"Indices array is <{(indices == null ? "null" : "empty")}>", DazedInstance.LoggingDomain);
            throw new ArgumentException();
        }
        m_mat = Material.GetMaterialInstance(pathToMaterialData);
        
        var arrayBufferData = ArrangeData(verts, texCoords);

        var vertexBufferObject = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, vertexBufferObject);
        GL.BufferData(BufferTarget.ArrayBuffer, arrayBufferData.Length * sizeof(float), arrayBufferData, BufferUsageHint.StaticDraw);
        // GL.BufferStorage(BufferTarget.ArrayBuffer, arrayBufferData.Length * sizeof(int), arrayBufferData, BufferStorageFlags.None);

        var elementBufferObject = GL.GenBuffer();
        m_vao = GL.GenVertexArray();
        GL.BindVertexArray(m_vao);
        SetAttributePointer();
        
        m_indicesCount = (ushort) indices.Length;
        GL.BindBuffer(BufferTarget.ElementArrayBuffer, elementBufferObject);
        GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(ushort), indices, BufferUsageHint.StaticDraw);
        // GL.BufferStorage(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(ushort), indices, BufferStorageFlags.None);

        GL.BindVertexArray(0);
    }

    private void SetAttributePointer()
    {
        int positionLocation = m_mat.GetAttribLocation("aPos");
        GL.EnableVertexAttribArray(positionLocation);
        GL.VertexAttribPointer(positionLocation, 3, VertexAttribPointerType.Float, false, 5 * sizeof(float), 0);

        int textCoord = m_mat.GetAttribLocation("aTexCoords");
        GL.EnableVertexAttribArray(textCoord);
        GL.VertexAttribPointer(textCoord, 2, VertexAttribPointerType.Float, false, 5 * sizeof(float), 3 * sizeof(float));
    }

    private static float[] ArrangeData(float[] verts, float[] texCoords)
    {
        float[] vertData = new float[verts.Length + texCoords.Length];
        short positionOffset = 0, texCoordOffset = 0;
        for(short i = 0; i < vertData.Length;)
        {
            short offset = 0;
            //Position
            vertData[i + offset++] = verts[positionOffset++];
            vertData[i + offset++] = verts[positionOffset++];
            vertData[i + offset++] = verts[positionOffset++];
            //Texture coordinates
            vertData[i + offset++] = texCoords[texCoordOffset++];
            vertData[i + offset++] = texCoords[texCoordOffset++];
            i += offset;
        }
        return vertData;
    }

    public void Draw(in RenderingData data)
    {
        if (m_mat == null)
        {
            if (DebugState.DebugLow)
                Scriptorium.Warn("A mesh can not be drawn because it has no shader", DazedInstance.LoggingDomain);
            return;
        }
        GL.BindVertexArray(m_vao);
        Artist.SetCommonValues(m_mat, in data);
        m_mat.UseMaterial();
        GL.DrawElements(PrimitiveType.Triangles, m_indicesCount, DrawElementsType.UnsignedShort, 0);
        GL.BindVertexArray(0);
    }

    public void Dispose()
    {
        GL.DeleteVertexArray(m_vao);
        GC.SuppressFinalize(this);
    }
}