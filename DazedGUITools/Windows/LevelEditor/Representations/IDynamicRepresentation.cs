using System;
using System.Collections.Generic;
using System.Reflection;
using Dazed.Vitals;
using Dazed.Vitals.Paisaje;

namespace DazedGUITools.Windows.LevelEditor.Representations;

internal interface IDynamicRepresentation : ILESelectableObject
{
    public Type OfType { get; }
    public DynamicObjectProperty[] Properties {get;}

    public void ApplyValue(int index, object val)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Properties.Length);
        ArgumentOutOfRangeException.ThrowIfLessThan(index, 0);
        Properties[index].SetValue(val);    
    }

    public static DynamicObjectProperty[] GetAllTypeProperties(Type ofType)
    {
        List<DynamicObjectProperty> props = new();
        var fields = ofType.GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
        foreach(var field in fields)
        {
            var att = field.GetCustomAttribute<PaisajeExposeAttribute>();
            if (att == null)
                continue;
            if (!GetAppropriateProperty(field, out var obj))
                continue;
            props.Add(obj);
        }
        return [.. props];
    }

    private static bool GetAppropriateProperty(FieldInfo field, out DynamicObjectProperty obj)
    {
        try
        {
            obj = new(field.Name, CommonUtilities.GetDefaultOfStruct(field.FieldType), field.FieldType);
            return true;
        }
        catch (Exception ex)
        {
            obj = null!;
            Scriptorium.LogException(ex, LevelEditorContext.logDom);
            return false;
        }
    }

    public SerializedDynamic SerializeObject();

    public void Destroy();
    public void Draw();
}