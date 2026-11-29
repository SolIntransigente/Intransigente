using Dazed.Vitals;
using Dazed.Vitals.FileHandling;
using Dazed.Vitals.Operations;
using Dazed.Vitals.Paisaje;
using Dazed.Vitals.Rendering;
using DazedGUITools.Windows.LevelEditor.LevelEditorTools;
using DazedGUITools.Windows.LevelEditor.Representations;
using OpenTK.Graphics.OpenGL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;

namespace DazedGUITools.Windows.LevelEditor
{
    internal static class LevelEditorContext
    {
        internal static readonly LoggingDomain logDom = new("Editor.Levels", "SIN");

        private const short HeightOffset = 45/*pixels*/;
        private const short WidthOffset = 15/*pixels*/;
        private static int s_fbo, s_rbo;
        internal static int FrameBufferTexture { get; private set; }
        public static short Width => s_width;
        public static short Height => s_height;
        public static float AspectRatio { get; internal set; }
        private static short s_width = 1, s_height = 1;

        private static ILevelEditorTool s_currentTool = null!;
        public static ILESelectableObject? CurrentObject { get; private set; }
        public static GeometryRepresentation? SelectedGeometry { get; private set; }
        public static int SelectedVertexIndex { get; private set; }
        private static int s_maximumVertexIndex;

        private static readonly List<SectionRepresentation> s_sections = new ();
        private static readonly Dictionary<SectionRepresentation, List<GeometryRepresentation>> s_sectionGeometry = new ();
        public static int ObjectCount { get; private set; }

        public static List<SectionRepresentation> AllSections => s_sections;
        private static readonly List<IDynamicRepresentation> allDynamic = [];

        public static SectionRepresentation CurrentlySelectedSection => s_currentSection;
        public static List<GeometryRepresentation> CurrentSectionGeometry => s_sectionGeometry[CurrentlySelectedSection];

        public readonly static Type[] PaisajeObjectTypes;

        private readonly static VertexHighlight s_vertexHighlight;
        private static SectionRepresentation s_currentSection;

        static LevelEditorContext()
        {
            s_currentSection = null!;
            CreateAndAddNewSection();
            PaisajeObjectTypes = CommonUtilities.FindAllOfInterfaceType(typeof(IDynamic));
            AspectRatio = 1;
            s_vertexHighlight = new();
        }

        private static IDynamicRepresentation InstantiateEntity(Type ofType)
        {
            return (IDynamicRepresentation)new EntityRepresentation(ofType);
        }
        private static IDynamicRepresentation InstantiateDynamicGeometry(Type ofType, GeometryShape shape)
        {
            return (IDynamicRepresentation)DigemetRepresentation.InstantiateOfShape(ofType, shape, LevelEditorCamera.Position);
        }

        internal static void CreateAndAddNewSection()
        {
            var section = new SectionRepresentation((ushort)s_sections.Count);
            s_sections.Add(section);
            if (s_currentSection == null)
                s_currentSection = section;
            s_sectionGeometry.Add(section, new());
        }

        public static void SelectSection(ushort index)
        {
            s_currentSection = s_sections[index];
        }

        internal static void Initialize(short width, short height)
        {
            SetTool(new TranslateLETool());
            LevelEditorCamera.Initialize();
            TryUpdateSize(width, height);
        }

        private static void SetUpFrameBuffer()
        {
            if (s_fbo == 0)
                s_fbo = GL.GenFramebuffer();
            GL.BindFramebuffer(FramebufferTarget.Framebuffer, s_fbo);
            if (FrameBufferTexture == 0)
                FrameBufferTexture = GL.GenTexture();
            GL.BindTexture(TextureTarget.Texture2D, FrameBufferTexture);
            GL.TexImage2D(TextureTarget.Texture2D, 0, PixelInternalFormat.Rgb, s_width, s_height, 0, PixelFormat.Rgb, PixelType.UnsignedByte, 0);
            GL.TextureParameter(FrameBufferTexture, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);
            GL.TextureParameter(FrameBufferTexture, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
            GL.FramebufferTexture2D(FramebufferTarget.Framebuffer, FramebufferAttachment.ColorAttachment0, TextureTarget.Texture2D, FrameBufferTexture, 0);

            if (s_rbo == 0)
                s_rbo = GL.GenRenderbuffer();
            GL.BindRenderbuffer(RenderbufferTarget.Renderbuffer, s_rbo);
            GL.RenderbufferStorage(RenderbufferTarget.Renderbuffer, RenderbufferStorage.Depth24Stencil8, s_width, s_height);

            GL.FramebufferTexture(FramebufferTarget.Framebuffer, FramebufferAttachment.ColorAttachment0, FrameBufferTexture, 0);
            GL.FramebufferRenderbuffer(FramebufferTarget.Framebuffer, FramebufferAttachment.DepthStencilAttachment, RenderbufferTarget.Renderbuffer, s_rbo);

            var status = GL.CheckFramebufferStatus(FramebufferTarget.Framebuffer);
            if (status != FramebufferErrorCode.FramebufferComplete)
            {
                string message = "Frame buffer failed with status: " + status.ToString();
                Scriptorium.Error(message, logDom);
            }
            LevelEditorCamera.UpdateProjection();
        }

        internal static void TryUpdateSize(short x, short y)
        {
            if (x <= 0) 
                return;
            if (y <= 0)
                return;
            if(x == s_width && y == s_height) return;
            s_width = (short)MathF.Max(1, x - WidthOffset);
            s_height = (short)MathF.Max(1, y - HeightOffset);
            AspectRatio = s_width / (float)s_height;
            SetUpFrameBuffer();
        }

        internal static void Draw()
        {
            GL.BindFramebuffer(FramebufferTarget.Framebuffer, s_fbo);
            GL.Clear(ClearBufferMask.DepthBufferBit | ClearBufferMask.ColorBufferBit);
            GL.Enable(EnableCap.DepthTest);
            GL.Enable(EnableCap.CullFace);
            GL.Viewport(0, 0, s_width, s_height);
            //DRAWING--------------------------
            s_currentTool?.Operate();
            for(int i = 0; i < s_sections.Count; i++)
            {
                if (!s_sections[i].Visible)
                    continue;
                foreach (var geom in s_sectionGeometry[s_sections[i]])
                    geom.Draw();
            }
            for(int d = 0; d < allDynamic.Count; d++)
                allDynamic[d].Draw();
            //END DRAWING----------------------
            GL.Disable(EnableCap.DepthTest);
            GL.Disable(EnableCap.CullFace);
            RenderSelectedVertex();
            GL.Viewport(0, 0, MainWindow.Width, MainWindow.Height);
            GL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
        }

        private static void RenderSelectedVertex()
        {
            if(SelectedGeometry == null)
                return;
            s_vertexHighlight.DrawAt(SelectedGeometry.VertexAt(SelectedVertexIndex).Position);
        }

        internal static void AddSelectedVertexPosition(Vector3 addedPos) => SelectedGeometry?.AddPosition(SelectedVertexIndex, addedPos);

        internal static void SetTool(ILevelEditorTool tool)
        {
            s_currentTool?.Terminate();
            s_currentTool = tool;
            tool.Initialize();
        }

        internal static void SelectObject(ILESelectableObject? obj)
        {
            CurrentObject = obj;
            SelectedVertexIndex = 0;
            TrySetMaximumVertCount();
        }

        private static void TrySetMaximumVertCount()
        {
            if (CurrentObject == null || !CommonUtilities.IsOfInterface(CurrentObject, typeof(IGeometryRepresentation)))
                return;
            SelectedGeometry = (GeometryRepresentation) CurrentObject;
            s_maximumVertexIndex = SelectedGeometry.VertexCount - 1;
        }

        internal static void TrySelectObject(Vector3 position, Vector3 direction)
        {
            //Make direction get 100 units further
            direction = Vector3.Normalize(direction) * 100;
            float closestDistSqr = float.MaxValue;
            int closestIndex = -1;
            for (int i = 0; i < CurrentSectionGeometry.Count; i++)
            {
                GeometryRepresentation rep = CurrentSectionGeometry[i];
                bool state = rep.WithinPoints(position, position + direction, out float distSqr);
                if (!state)
                    continue;
                if (Vector3.Dot(direction, Vector3.Max(rep.Center, new(0.1f))) < 0)
                    continue;
                if (distSqr > closestDistSqr)
                    continue;
                closestDistSqr = distSqr;
                closestIndex = i;
            }
            if (closestIndex == -1)
                return;
            SelectObject(CurrentSectionGeometry[closestIndex]);
        }

        internal static void ChangeVertex(bool add = true)
        {
            if (SelectedGeometry == null)
                return;
            SelectedVertexIndex += add ? 1 : -1;
            if(SelectedVertexIndex > s_maximumVertexIndex)
                SelectedVertexIndex = 0;
            if(SelectedVertexIndex < 0)
                SelectedVertexIndex = s_maximumVertexIndex;
        }

        internal static void DeleteCurrentQuad()
        {
            if (SelectedGeometry == null)
                return;
            if (s_sectionGeometry.TryGetValue(SelectedGeometry.ParentedSection, out var val))
                val.Remove(SelectedGeometry);
            else
                throw new NullReferenceException(nameof(s_sectionGeometry) + " | " + nameof(SelectedGeometry));
            s_sectionGeometry[SelectedGeometry.ParentedSection] = val;
            ObjectCount--;
        }

        internal static void AddNewQuad(Vector3 min, Vector3 max)
        {
            var quad = GeometryRepresentation.QuadGeometry(min, max);
            if (s_sectionGeometry.TryGetValue(CurrentlySelectedSection, out var geoL))
                geoL.Add(quad);
            else
                geoL = [quad];
            s_sectionGeometry[CurrentlySelectedSection] = geoL;
            SelectObject(quad);
            ObjectCount++;
        }

        internal static void AddGeometryPosition(Vector3 addedPos)
        {
            if (SelectedGeometry == null)
                return;
            SelectedGeometry.AddPosition(addedPos);
        }

        internal static VertexData? GetCurrentVertex()
        {
            if (SelectedGeometry == null)
                return null;
            return SelectedGeometry.VertexAt(SelectedVertexIndex);
        }

        internal static void CreateDynamicObject(Type baseType, Type ofType)
        {
            IDynamicRepresentation newObj;
            if (baseType == typeof(Entity))
                newObj = InstantiateEntity(ofType);
            else if(baseType == typeof(Digemet))
                //TODO: Change the geometry shape option implementation, as making the user specify with GUI what shape they desire
                newObj = InstantiateDynamicGeometry(ofType, GeometryShape.Quad);
            else
                throw new NotImplementedException("There is no implementation for dynamic object of type: " + baseType.Name);
            allDynamic.Add(newObj);
            SelectObject(newObj);
            Scriptorium.Warn($"{ofType.Name} | Instantiated", logDom);
            ObjectCount++;
        }

        internal static void DestroyDynamic(IDynamicRepresentation rep)
        {
            if (!allDynamic.Contains(rep))
            {
                Scriptorium.Error("Representation value is not present in level", logDom);
                return;
            }
            allDynamic.Remove(rep);
            rep.Destroy();
            ObjectCount--;
        }

        /// <summary>
        /// Process and serializes a Paisaje and stores it as a file in the paisajes folder, this file cannot be read by the editor 
        /// as data is lost on the process of compacting geometry into groups that share material and section.
        /// </summary>
        /// <param name="name">The name for the paisaje file</param>
        /// <returns>An operation result</returns>
        internal static OpsResultSimple TryProcessPaisaje(string name)
        {
            string fileName = name + CommonPaths.PaisajeExtension;
            string fileDirectory = Path.Combine(MainWindow.ProjectResourcesFolder, CommonPaths.MapDataFolderName);
            OpsResultSimple state = Secretary.CreateNewFile(Path.Combine(fileDirectory, fileName));
            if (!state.Successful)
                return state;
            try
            {
                var Elements = SerializeAllElements();
                Elements.ThrowIfUnsuccessful();
                PaisajeVariables Variables = SerializeAllVariables();
                SerializedPaisaje paisaje = new(Elements.Value, Variables);
                OpsResultSimple saveOps = Cereal.SaveData(paisaje, fileDirectory, fileName);
                if (!saveOps)
                    return saveOps;
                return OpsResultSimple.MessagedSuccessfulResult($"Paisaje of name <{name}> successfully saved!");
            }
            catch (Exception ex)
            {   
                Scriptorium.LogException(ex, logDom);
                return OpsResultSimple.FailedResult("Paisaje saving operation failed with exception: \n" + ex.Message);
            }
        }

        private static PaisajeVariables SerializeAllVariables()
        {
            return new(1, Color.White, null, []);
        }

        private static OpsResult<SerializedElementData[]> SerializeAllElements()
        {
            if (s_sections.Count == 0)
                return OpsResult<SerializedElementData[]>.FailedResult("There are no available sections for the paisaje to be saved");
            if (ObjectCount == 0)
                return OpsResult<SerializedElementData[]>.FailedResult("There are no objects in the paisaje");
            List<SerializedElementData> elements = new();
            // ushort elementsIndex = 0;

            List<SerializationGeometryInfo> geometryInfo = [];
            Dictionary<SerializationGeometryInfo, List<SerializedElementData>> unprocessedGeometryData = [];

            //* Accumulates all geometry into groups derived from section and material, so then geometry that shares section and material are turned into a single geometry piece
            for (int i = 0; i < s_sections.Count; i++)
                for (int g = 0; g < s_sectionGeometry[s_sections[i]].Count; g++)
                {
                    ushort sectionID = s_sections[i].SectionUniqueID;
                    SerializedElementData serializedElementData = s_sectionGeometry[s_sections[i]][g].SerializeObject(sectionID);
                    SerializationGeometryInfo info = new(sectionID, serializedElementData.Geometry!.Value.MaterialDataPath);
                    if (unprocessedGeometryData.ContainsKey(info))
                    {
                        var list = unprocessedGeometryData[info];
                        list.Add(serializedElementData);
                        unprocessedGeometryData[info] = list;
                        continue;
                    }
                    geometryInfo.Add(info);
                    unprocessedGeometryData.Add(info, [serializedElementData]);
                }
            //* Process accumulated geometry data
            for (int a = 0 ; a < geometryInfo.Count; a++)
            {
                List<Half> posData = [];
                List<Half> texCoordData = [];
                List<ushort> indexData = [];
                var list = unprocessedGeometryData[geometryInfo[a]];
                ushort indexOffset = 0;
                for (int u = 0; u < list.Count; u++)
                {
                    SerializedGeometry geo = list[u].Geometry!.Value;
                    posData.AddRange(geo.VertexData);
                    texCoordData.AddRange(geo.TextureCoordinates);
                    indexData.AddRange(ApplyIndexOffset(geo.Indices, indexOffset));
                    indexOffset += GetIndexOffset(geo.Indices);
                }
                elements.Add(new(null, new([.. posData], [.. texCoordData], [.. indexData], geometryInfo[a].MaterialPath, geometryInfo[a].SectionID)));
            }
        
            for (int d = 0; d < allDynamic.Count; d++)
                elements.Add(allDynamic[d].SerializeObject(CullingData.EntitySectionID));
            return OpsResult<SerializedElementData[]>.SuccessfulResult([.. elements]);
        }

        private static ushort[] ApplyIndexOffset(ushort[] indices, ushort indexOffset)
        {
            ushort[] offset = new ushort[indices.Length];
            for (int i = 0; i < indices.Length; i++)
                offset[i] = (ushort)(indices[i] + indexOffset);
            return offset;
        }

        private static ushort GetIndexOffset(ushort[] indices)
        {
            ushort biggest = 0;
            for (int i = 0; i < indices.Length; i++)
                biggest = ushort.Max(indices[i], biggest);
            return biggest;
        }

        internal static void ConvertVertexData(VertexData[] allVerts, out Half[] vertData, out Half[] texCoords)
        {
            vertData = new Half[allVerts.Length * 3];
            texCoords = new Half[allVerts.Length * 2];
            ushort posOffset = 0;
            ushort texCoordOffset = 0;
            for (int i = 0; i < allVerts.Length; i++)
            {
                vertData[posOffset++] = (Half)allVerts[i].Position.X;
                vertData[posOffset++] = (Half)allVerts[i].Position.Y;
                vertData[posOffset++] = (Half)allVerts[i].Position.Z;
                // Texture coordinates:
                float[] coords = allVerts[i].GetTextureCoordinates();
                texCoords[texCoordOffset++] = (Half)coords[0];
                texCoords[texCoordOffset++] = (Half)coords[1];
            }
        }

        internal static void ConvertDynamicProperties(DynamicObjectProperty[] properties, out string[] fieldsAndParameters, out object[] values)
        {
            fieldsAndParameters = new string[properties.Length];
            values = new object[properties.Length];
            for (int i = 0; i < properties.Length; i++)
            {
                fieldsAndParameters[i] = properties[i].ParameterName;
                values[i] = properties[i].m_paramValue;
            }
        }
    }
}
