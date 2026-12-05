using System.Reflection;
using Dazed.Vitals.AssetReference;
using Dazed.Vitals.Rendering;

namespace Dazed.Vitals.Paisaje
{
    /// <summary>
    /// The class which every element that constitutes a paisaje derives from.
    /// </summary>
    public abstract class PaisajeObject
    {
        internal uint ObjectUniqueIdentifier { get; private set; }

        internal static PaisajeObject ConstructGeometry(uint id, ushort sectionID, SerializedGeometry geometry)
        {
            var rawObj = Activator.CreateInstance<Gemet>();
            ((PaisajeObject)rawObj).ObjectUniqueIdentifier = id;
            ((IGeometry)(rawObj)).AssignData(geometry.MaterialDataPath, geometry.VertexData, geometry.TextureCoordinates, geometry.Indices, sectionID);
            return (PaisajeObject)rawObj;
        }

        internal static PaisajeObject ConstructDynamic(Type type, uint id, SerializedDynamic dynamic)
        {
            var rawObj = Activator.CreateInstance(type)!;
            ((PaisajeObject)rawObj).ObjectUniqueIdentifier = id;
            if (dynamic.Geometry != null)
            {
                var value = dynamic.Geometry.Value;
                ((IGeometry)(rawObj)).AssignData(value.MaterialDataPath, value.VertexData, value.TextureCoordinates, value.Indices, CullingData.EntitySectionID);
            }
            ((PaisajeObject)rawObj).InterpretData(dynamic);
            ((PaisajeObject)rawObj).OnCreation();
            ((PaisajeObject)rawObj).AfterCreation();
            return (PaisajeObject)rawObj;
        }

        internal virtual void OnCreation(){}
        protected virtual void AfterCreation(){}
        public virtual void DrawUpdate(in RenderingData data, in CullingData cullingData){}

        private void InterpretData(SerializedDynamic data)
        {
            for (var i = 0; i < data.FieldsAndParameters.Length; i++)
            {
                if (data.FieldsAndParameters[i].StartsWith("param_"))
                    InterpretAsParameter(data.FieldsAndParameters[i], data.Values[i]);
                else
                    InterpretAsField(data.FieldsAndParameters[i], data.Values[i]);
            }
        }
        private void InterpretAsField(string dataField, object o)
        {
            FieldInfo? fieldInfo = GetType().GetField(dataField, BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
            if (fieldInfo == null)
            {
                if (DebugState.DebugMedium) Scriptorium.Message($"Field <{dataField}> not found, might have been deleted or renamed", DazedInstance.LoggingDomain);
                return;
            }
            if (o.GetType() == typeof(string) && fieldInfo.FieldType == typeof(AssetPath))
            {
                fieldInfo.SetValue(this, new AssetPath((string)o));
                return;
            }
            fieldInfo.SetValue(this, Cereal.TryUnSerializeObject(o, fieldInfo.FieldType));
        }

        private void InterpretAsParameter(string dataField, object o)
        {
            MethodInfo? methodInfo = GetType().GetMethod(dataField, BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.Public);
            if (methodInfo == null)
            {
                if (DebugState.DebugMedium) Scriptorium.Warn($"There is no set method with name <{dataField}>, it might have been deleted or renamed.", DazedInstance.LoggingDomain);
                return;
            }
            methodInfo.Invoke(this, [o]);
        }
    }
}
