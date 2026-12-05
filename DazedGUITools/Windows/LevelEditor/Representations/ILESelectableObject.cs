using System;
using Dazed.Vitals.Paisaje;

namespace DazedGUITools.Windows.LevelEditor.Representations;

public interface ILESelectableObject
{
    public ObjectType ObjType {get;}
    // public SerializedElementData SerializeObject(ushort sectionID);
}