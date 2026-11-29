using Dazed.Vitals;
using Dazed.Vitals.Paisaje;
using Dazed.Vitals.Rendering;
using OpenTK.Graphics.OpenGL;
using System;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace DazedGUITools.Windows.LevelEditor.Representations
{
    internal class GeometryRepresentation : IGeometryRepresentation
    {
        public SectionRepresentation ParentedSection {get; set;}

        public int VertexCount {get; private init;}

        private int _vertexArrayObject, _elementBufferObject, _vertexBufferObject;
        private readonly VertexData[] m_vertData;

        public Vector3 Center => m_center;
        private Vector3 m_center;
        private readonly ushort[] m_indices;

        public string MaterialPath { get; set; } 
        private Material GeometryMaterial;

        private bool m_destroyed;
        private static event Action? OnMaterialReload;

        public Vector2 XAxisBound, YAxisBound, ZAxisBound;

        public bool FlipTextureCoordinateX
        {
            get => m_flipX;
            set
            {
                m_flipX = value;
                UpdateTextureCoordinates();
            }
        }

        public bool FlipTextureCoordinateY
        {
            get => m_flipY;
            set
            {
                m_flipY = value;
                UpdateTextureCoordinates();
            }
        }

        public bool UseZToYTextureCoordinate
        {
            get => m_useZtoY;
            set
            {
                m_useZtoY = value;
                UpdateTextureCoordinates();
            }
        }
        public bool UseZToXTextureCoordinate
        {
            get => m_useZtoX;
            set
            {
                m_useZtoX = value;
                UpdateTextureCoordinates();
            }
        }

        public virtual ObjectType ObjType => ObjectType.Geometry;

        private bool m_useZtoY, m_useZtoX;

        private void UpdateTextureCoordinates()
        {
            for (int i = 0; i < VertexCount; i++)
            {
                m_vertData[i].m_flipX = m_flipX;
                m_vertData[i].m_flipY = m_flipY;
                m_vertData[i].m_useZtoY = m_useZtoY;
                m_vertData[i].m_useZtoX = m_useZtoX;
            }
            UpdateData();
        }

        private bool m_flipX, m_flipY;

        /// <summary>
        /// Constructs a quad geometry by taking the max and min vertex - Order doesn't matter
        /// </summary>
        /// <returns>A new quad</returns>
        public static GeometryRepresentation QuadGeometry(Vector3 v0, Vector3 v1)
        {
            var min = Vector3.Min(v0, v1);
            var max = Vector3.Max(v1, v0);

            var minVert = new VertexData(min);
            var maxVert = new VertexData(max);
            var topLeft = new VertexData(minVert, maxVert, new(true, false, false));
            var bottomRight = new VertexData(minVert, maxVert, new(false, true, true));

            var n = Vector3.Cross(max - min, topLeft.Position - min);
            var normal = Vector3.Normalize(n);
            minVert.Normal = normal;
            maxVert.Normal = normal;

            return new GeometryRepresentation([maxVert, bottomRight, minVert, topLeft], [/*First triangle: */0, 1, 3, /*The other triangle:*/ 1, 2, 3]);
        }

        protected  GeometryRepresentation(VertexData[] vertexData, ushort[] indices)
        {
            if (vertexData.Length < 3)
                throw new ArgumentOutOfRangeException(nameof(vertexData), "Vertex count must be at least 3");
            m_vertData = vertexData;
            VertexCount = vertexData.Length;
            m_indices = indices;
            m_center = new();
            ParentedSection = LevelEditorContext.CurrentlySelectedSection;
            MaterialPath = "default" + CommonPaths.MaterialExtension;
            bool trySet = TrySetMaterial(MaterialPath, out string msg);
            if (!trySet)
            {
                Scriptorium.Warn(msg, LevelEditorContext.logDom);
            }
            UpdateData();
            OnMaterialReload += ReloadMaterial;
        }

        public static void CallReloadAll(object? source)
        {
            bool hadException = false;
            try
            {
                OnMaterialReload?.Invoke();
            }
            catch (Exception ex)
            {
                hadException = true;
                Scriptorium.LogException(ex, LevelEditorContext.logDom);
            }
            if(DebugState.DebugMedium || hadException)
                Scriptorium.Message("From object source: " + (source == null ? "null" : source.ToString()), LevelEditorContext.logDom);
        }

        private void ReloadMaterial()
        {
            if (!TrySetMaterial(MaterialPath, out string msg))
                Scriptorium.Warn(msg, LevelEditorContext.logDom);
        }

        public void Destroy()
        {
            if (m_destroyed)
                return;
            m_destroyed = true;
            OnMaterialReload -= ReloadMaterial;
            FreeBuffers();
        }

        private void FreeBuffers()
        {
            GL.DeleteBuffer(_vertexBufferObject);
            GL.DeleteBuffer(_vertexArrayObject);
            GL.DeleteBuffer(_elementBufferObject);
        }

        private void UpdateData()
        {
            PrepareData();
            UpdateBuffers();
        }

        private void UpdateBuffers()
        {
            float[] vertData = new float[m_vertData.Length * 3 + m_vertData.Length * 2];
            var realIndex = 0;
            for (int i = 0; i < vertData.Length;)
            {
                var offset = 0;
                Vector3 pos = m_vertData[realIndex].Position;
                float[] texCoord = m_vertData[realIndex].GetTextureCoordinates();
                vertData[i + offset++] = pos.X;
                vertData[i + offset++] = pos.Y;
                vertData[i + offset++] = pos.Z;
                /*--------------Texture coordinates---------------*/
                vertData[i + offset++] = texCoord[0];
                vertData[i + offset++] = texCoord[1];
                i += offset;
                realIndex++;
            }
            if (_vertexBufferObject == 0)
                _vertexBufferObject = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject);
            GL.BufferData(BufferTarget.ArrayBuffer, vertData.Length * sizeof(float), vertData, BufferUsageHint.DynamicDraw);

            if (_elementBufferObject == 0)
                _elementBufferObject = GL.GenBuffer();
            if (_vertexArrayObject == 0)
                _vertexArrayObject = GL.GenVertexArray();
            GL.BindVertexArray(_vertexArrayObject);
            SetAttributes();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, _elementBufferObject);
            GL.BufferData(BufferTarget.ElementArrayBuffer, m_indices.Length * sizeof(ushort), m_indices, BufferUsageHint.DynamicDraw);

            GL.BindVertexArray(0);
        }

        private void SetAttributes()
        {
            int positionLocation = GeometryMaterial.GetAttribLocation("aPos");
            GL.EnableVertexAttribArray(positionLocation);
            GL.VertexAttribPointer(positionLocation, 3, VertexAttribPointerType.Float, false, 5 * sizeof(float), 0);

            int textCoord = GeometryMaterial.GetAttribLocation("aTexCoords");
            GL.EnableVertexAttribArray(textCoord);
            GL.VertexAttribPointer(textCoord, 2, VertexAttribPointerType.Float, false, 5 * sizeof(float), 3 * sizeof(float));
        }

        private void PrepareData()
        {   
            Vector2 deltaX, deltaY, deltaZ;
            deltaX = deltaY = deltaZ = Vector2.Zero;
            for (int i = 0; i < m_vertData.Length; i++)
            {
                m_center += m_vertData[i].Position;
                deltaX = new(float.Min(deltaX.X, m_vertData[i].Position.X), float.Max(deltaX.Y, m_vertData[i].Position.X));
                deltaY = new(float.Min(deltaY.X, m_vertData[i].Position.Y), float.Max(deltaY.Y, m_vertData[i].Position.Y));
                deltaZ = new(float.Min(deltaZ.X, m_vertData[i].Position.Z), float.Max(deltaZ.Y, m_vertData[i].Position.Z));
            }
            XAxisBound = deltaX;
            YAxisBound = deltaY;
            ZAxisBound = deltaZ;

            m_center /= m_vertData.Length;
            for (int i = 0; i < m_vertData.Length; i++)
                m_vertData[i].Center = m_center;

            var v0 = m_vertData[0].Position;
            var v1 = m_vertData[1].Position;
            var v2 = m_vertData[2].Position;
            var n = Vector3.Cross(v0 - v1, v2 - v1);
            var normal = Vector3.Normalize(n);
            for(int i = 0; i < m_vertData.Length; i++)
                m_vertData[i].Normal = normal;
        }

        internal void Draw()
        {
            GL.BindVertexArray(_vertexArrayObject);
            //Setting "model" value, as most shaders would actually implement it
            GeometryMaterial.TrySetMatrix4("model", Matrix4x4.Identity);
            GeometryMaterial.SetMatrix4("projection", LevelEditorCamera.Projection);
            GeometryMaterial.SetMatrix4("view", LevelEditorCamera.View);
            GeometryMaterial.UseMaterial();
            GL.DrawElements(PrimitiveType.Triangles, m_indices.Length, DrawElementsType.UnsignedShort, 0);
            GL.BindVertexArray(0);
        }

        internal void MoveVertex(int index, Vector3 toPosition)
        {
            if (index > m_vertData.Length)
                return;
            if (index < 0)
                return;
            m_vertData[index].Position = toPosition;
            UpdateData();
        }

        public VertexData VertexAt(int index)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(index, m_vertData.Length);
            ArgumentOutOfRangeException.ThrowIfNegative(index);
            return m_vertData[index];
        }

        internal void AddPosition(Vector3 addedPos)
        {
            for(short i = 0; i < m_vertData.Length; i++)
            {
                if (!m_vertData[i].IsAbsoluteVertex)
                    continue;
                m_vertData[i].AddPosition(addedPos);
            }
            UpdateData();
        }

        internal void AddPosition(int index, Vector3 addedPos)
        {
            var vert = VertexAt(index);
            if (vert == null)
                return;
            for(short i = 0; i < m_vertData.Length; i++)
                if (i == index)
                    continue;
                else if(vert.Position + addedPos == m_vertData[i].Position)
                    return;
            vert.AddPosition(addedPos);
            UpdateData();
        }

        internal void FlipNormal()
        {
            ushort[] newIndex = new ushort[m_indices.Length];
            for (ushort i = 0; i < newIndex.Length; i++)
                newIndex[i] = m_indices[m_indices.Length - i - 1];
            for (ushort i = 0; i < newIndex.Length; i++)
                m_indices[i] = newIndex[i];
            UpdateData();
        }

        public void SetPosition(int index, Vector3 toPosition)
        {
            var vert = VertexAt(index);
            if (vert == null)
                return;
            for(short i = 0; i < m_vertData.Length; i++)
                if (i == index)
                    continue;
                else if(toPosition == m_vertData[i].Position)
                    return;
            vert.Position = toPosition;
            UpdateData();
        }

        private static readonly string s_matPath = Path.Combine(MainWindow.ProjectResourcesFolder, CommonPaths.MaterialFolderName);
        public bool TrySetMaterial(string relativePath, out string message) 
        {
            message = string.Empty;
            relativePath = relativePath.ToLower();
            string path = Path.Combine(s_matPath, relativePath);
            if (!path.EndsWith(CommonPaths.MaterialExtension)) 
            {
                message = $"File is not material, or does not have the appropriate extension '{CommonPaths.MaterialExtension}'";
                return false;
            }
            var data = Cereal.SafeLoadData<SerializedMaterialData>(path, out bool successful);
            if (!successful) 
            {
                message = "File failed at being deserialized";
                return false;
            }
            try 
            { 
                Material.TryRemoveInstance(GeometryMaterial);
                var matInstance = Material.GetMaterialInstance(data);
                GeometryMaterial = matInstance;
            }
            catch (Exception ex) 
            {
                message = ex.Message;
                return false;
            }
            MaterialPath = relativePath;
            GeometryMaterial.ReloadAllParameters(true);
            TrySetLightData();
            return true;
        }

        private void TrySetLightData()
        {
            GeometryMaterial.TrySetVector3("ambientColor", Vector3.One);
        }

        internal void ForceUpdate()
        {
            if (DebugState.DebugMedium) Scriptorium.Warn("Forced to update", LevelEditorContext.logDom);
            UpdateData();
        }

        public void SwapZParenting()
        {
            for(int i = 0; i < VertexCount; i++)
                if (m_vertData[i].IsAbsoluteVertex)
                    continue;
                else
                    m_vertData[i].Flag.useZ0 = !m_vertData[i].Flag.useZ0; 
            UpdateData();
        }

        internal bool WithinPoints(Vector3 line0, Vector3 line1, out float distSqr)
        {
            Vector3 min = Vector3.Min(line0, line1);
            Vector3 max = Vector3.Max(line0, line1);
            distSqr = 0;
            if (!WithinAxisBound(min.X, max.X, XAxisBound) && !WithinAxisBound(min.Y, max.Y, YAxisBound) && !WithinAxisBound(min.Z, max.Z, ZAxisBound))
                return false;
            //Should change this to be relative to intersection with geometry
            distSqr = Vector3.Distance(m_center, line0);
            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static bool WithinAxisBound(float min, float max, Vector2 axisBound) => MathTeacher.Within(min, axisBound.X, max) || MathTeacher.Within(min, axisBound.Y, max);

        protected virtual SerializedDynamic? GetDynamicData() => null; 

        public SerializedElementData SerializeObject(ushort sectionID)
        {
            LevelEditorContext.ConvertVertexData(m_vertData, out Half[] vertData, out Half[] texCoords);
            return new(GetDynamicData(), new(vertData, texCoords, m_indices, MaterialPath, sectionID));
        }

        internal static string GetRelative(string absPath) => Path.GetRelativePath(s_matPath, absPath);
    }
}
