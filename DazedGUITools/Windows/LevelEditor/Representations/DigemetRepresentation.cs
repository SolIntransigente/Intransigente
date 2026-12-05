using System;
using System.Numerics;
using Dazed.Vitals.Paisaje;

namespace DazedGUITools.Windows.LevelEditor.Representations;

internal class DigemetRepresentation : GeometryRepresentation, IDynamicRepresentation
{
    public Type OfType{ get; private set; }

    public override ObjectType ObjType => ObjectType.Both;

    public bool NotVisible { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

    public DynamicObjectProperty[] Properties { get; private set; }

    internal static DigemetRepresentation InstantiateOfShape(Type ofType, GeometryShape shape, Vector3 Center)
    {
        if (shape == GeometryShape.Quad)
        {
            var v0 = new Vector3(Center.X - 1, Center.Y - 1, Center.Z);
            var v1 = new Vector3(Center.X + 1, Center.Y + 1, Center.Z);
            return QuadGeometry(v0, v1, ofType);
        }
        throw new NotImplementedException($"Shape {shape} hasn't been implemented yet");
    }

    /// <summary>
    /// Constructs a quad geometry by taking the max and min vertex - Order doesn't matter
    /// </summary>
    /// <returns>A new quad</returns>
    public static DigemetRepresentation QuadGeometry(Vector3 v0, Vector3 v1, Type OfType)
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

        return new DigemetRepresentation([maxVert, bottomRight, minVert, topLeft], [/*First triangle: */0, 1, 3, /*The other triangle:*/ 1, 2, 3], OfType);
    }

    public DigemetRepresentation(VertexData[] data, ushort[] indices, Type ofType) : base(data, indices)
    {
        if (!ofType.IsSubclassOf(typeof(Digemet)))
            throw new ArgumentException("Type specified is not of a Digemet (Dynamic geometry instance)", nameof(ofType));
        OfType = ofType;
        Properties = IDynamicRepresentation.GetAllTypeProperties(OfType);
    }

    void IDynamicRepresentation.Draw()
    {
        base.Draw();
    }

    public new SerializedDynamic SerializeObject()
    {
        LevelEditorContext.ConvertDynamicProperties(Properties, out string[] fieldsAndParameters, out object[] values);
        return new(Mundo.GetTypeIdentifier(OfType), fieldsAndParameters, values, base.SerializeObject());
    }
}