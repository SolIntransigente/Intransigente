using System.Numerics;
using Dazed.Vitals;
using Dazed.Vitals.AssetReference;
using Dazed.Vitals.Enforcer;
using Dazed.Vitals.Paisaje;
using Dazed.Vitals.Rendering;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace Intransigente
{
    [PaisajeElement(PlayerEntityName)]
    public class PlayerEntity : Entity
    {
        public const string PlayerEntityName = "player";

        public override AssetPath PathToMesh => Mesh;
        public override AssetPath PathToMaterialData => Material;
        [PaisajeExpose]
        private AssetPath Material;
        [PaisajeExpose]
        private AssetPath Mesh;
        public override string ObjectSharedName => PlayerEntityName;

        protected override bool DefinesContracts => true;

        protected override Contract[] GetAllContracts()
        {
            return [new(UpdateCall, ContractInfo.UpdateInfo)];
        }

        protected override void AfterCreation()
        {
            ExposedData.RetrieveAll(GetType(), this);            
            Artist.MainCamera.Transform.Parent = Transformation;
        }

        private void UpdateCall()
        {
            UpdateInput();
        }

        private void UpdateInput()
        {
            Vector3 movement = Vector3.Zero;
            Vector3 rotation = Vector3.Zero;
            if (Input.IsKeyDown(Keys.W))
                movement += Vector3.UnitZ;
            if (Input.IsKeyDown(Keys.S))
                movement -= Vector3.UnitZ;
            if (Input.IsKeyDown(Keys.A))
                movement -= Vector3.UnitX;
            if (Input.IsKeyDown(Keys.D))
                movement += Vector3.UnitX;
            if (Input.IsKeyDown(Keys.E))
                movement += Vector3.UnitY;
            if (Input.IsKeyDown(Keys.Q))
                movement -= Vector3.UnitY;
            if (Input.IsKeyDown(Keys.Left))
                rotation -= Vector3.UnitY;
            if (Input.IsKeyDown(Keys.Right))
                rotation += Vector3.UnitY;
            Transformation.Rotate(rotation, Chronos.DeltaTime * 100);
            Transformation.MoveLocal(movement, Chronos.DeltaTime);
        }

        protected override void DestroyCall()
        {
            //Dispose
        }
    }
}
