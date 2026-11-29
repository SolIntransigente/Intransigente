using System;
using System.Collections.Generic;
using System.Reflection;
using Dazed.Vitals;
using Dazed.Vitals.Paisaje;

namespace DazedGUITools.Windows.LevelEditor.Representations;

internal class EntityRepresentation : IDynamicRepresentation
{
    public Type OfType { get; private set; }
    public DynamicObjectProperty[] Properties { get; private set; }

    public bool NotVisible { get; set; }

    public ObjectType ObjType => ObjectType.DynamicObject;

    public EntityRepresentation(Type ofType)
    {
        if (!ofType.IsSubclassOf(typeof(Entity)))
            throw new ArgumentException("Type specified is not of an entity", nameof(ofType));
        OfType = ofType;
        Properties = IDynamicRepresentation.GetAllTypeProperties(OfType);
    }

    public void Destroy()
    {
    }

    public void Draw()
    {
    }

    public SerializedElementData SerializeObject(ushort sectionID)
    {
        LevelEditorContext.ConvertDynamicProperties(Properties, out string[] fieldsAndParameters, out object[] values);
        SerializedDynamic data = new(OfType.Name, fieldsAndParameters, values);
        return new(data, null);
    }
}