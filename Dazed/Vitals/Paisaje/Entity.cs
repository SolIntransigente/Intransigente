using Dazed.Vitals.AssetReference;
using Dazed.Vitals.Enforcer;
using Dazed.Vitals.Rendering;

namespace Dazed.Vitals.Paisaje;

public abstract class Entity : PaisajeObject, IDynamic, IEntity
{
    private ContractHolder? m_contractHolder;
    public Transform Transformation => m_transform;
    protected Transform m_transform = null!;
    public abstract AssetPath PathToMesh {get;}
    public abstract AssetPath PathToMaterialData {get;}
    public string Identifier => $"{ObjectSharedName}: {ObjectUniqueIdentifier}";
    //TODO: implement this
    //? implement "this"... what exactly?
    public abstract string ObjectSharedName {get;}

    /// <summary>
    /// Equivalent to <seealso cref="Exists"/>, marks that it's not disposed and if it has been initialized
    /// </summary>
    public bool Available => m_initialized && !m_disposed;
    public bool m_disposed;
    public bool m_initialized;

    public Mesh? InstantiatedMesh => m_mesh;

    /// <summary>
    /// Equivalent to <seealso cref="Available"/>, marks that it's not disposed and if it has been initialized
    /// </summary>
    public bool Exists => Available;

    protected Mesh? m_mesh;
    protected Material? m_material;
    internal override void OnCreation()
    {
        m_transform = new();
        m_material = Material.GetMaterialInstance(PathToMaterialData);
        m_mesh = Mesh.GetMeshInstance(PathToMesh.AssetRelativePath, m_material);
        m_mesh.ApplyRelativeToTransform(System.Numerics.Matrix4x4.Identity);
        m_contractHolder = SetContracts();
        m_initialized = true;
    }

    protected virtual bool DefinesContracts { get; }= true;

    private ContractHolder? SetContracts()
    {
        if (!DefinesContracts)
            return null;
        var contracts = GetAllContracts();
        if (contracts == null)
            return new([new(Destroy, ContractInfo.QuitInfo)]);
        return new([new(Destroy, ContractInfo.QuitInfo), .. contracts]);
    }

    protected virtual Contract[] GetAllContracts()
    {
        return null!;
    }

    public void Destroy()
    {
        if(m_disposed)
            return;
        m_disposed = true;
        m_mesh?.Dispose();
        m_contractHolder?.Dispose();
        // Phone.UnSubscribeToApplicationQuit(Destroy);
        DestroyCall();
    }
    protected abstract void DestroyCall();
}