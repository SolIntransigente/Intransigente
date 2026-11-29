using System.Numerics;
using Dazed.Vitals.Enforcer;

namespace Dazed.Vitals.Rendering
{
    public class ViewportCamera : IDisposable
    {
        private static bool _mainCameraDisposed;
        public static ViewportCamera MainCamera { get; private set; }
        public bool IsMainCamera { get; private set; }
        private ContractHolder m_contractHolder;
        public float FieldOfView
        {
            get => _fov;
            set
            {
                _fov = value;
                ReloadProjection();
            }
        }
        private float _fov;

        public float NearClipPlane
        {
            get => _nearClipPlane;
            set
            {
                _nearClipPlane = value;
                ReloadProjection();
            }
        }
        private float _nearClipPlane;
        public float FarClipPlane
        {
            get => _farClipPlane;
            set
            {
                _farClipPlane = value;
                ReloadProjection();
            }
        }
        private float _farClipPlane;

        public Matrix4x4 View => _viewMatrix;
        private Matrix4x4 _viewMatrix;
        public Matrix4x4 Projection => _projMatrix;
        private Matrix4x4 _projMatrix;
        public readonly Transform Transform;
        
        public Frustum ViewFrustum { get; private set; }

        public Vector3 Forward => -Transform.Forward;

        public ViewportCamera(float fovInDegrees)
        {
            Transform = new Transform();
            _fov = fovInDegrees;
            _nearClipPlane = 0.3f;
            _farClipPlane = 100f;
            ReloadProjection();
            Artist.OnWidowResize += ReloadProjection;
            if (MainCamera == null || _mainCameraDisposed)
            {
                MainCamera = this;
                IsMainCamera = true;
                _mainCameraDisposed = false;
            }
            else
                Artist.AssignSecondaryCamera(this);
            Transform.TransformationChange += ReloadView;
            ReloadView(default);
            m_contractHolder = new([new(Dispose, ContractInfo.QuitInfo)]);
            // Phone.SubscribeToApplicationQuit(Dispose);
        }

        private void ReloadView(Matrix4x4 obj)
        {
            _viewMatrix = Matrix4x4.CreateLookAt(Transform.Position, (Transform.Position - Transform.Forward), Transform.Up);
            RecalculateViewFrustum();
        }

        private void ReloadProjection()
        {
            _projMatrix = Matrix4x4.CreatePerspectiveFieldOfView(MathTeacher.DegreesToRadians * _fov, Artist.DesiredCameraAspectRatio, _nearClipPlane, _farClipPlane);
            RecalculateViewFrustum();
        }

        private void RecalculateViewFrustum() => ViewFrustum = new Frustum(_viewMatrix * _projMatrix);

        public void Move(Vector3 movement, float factor = 1)
        {
            if (movement == Vector3.Zero)
                return;
            Vector3 normalizedMovement = Transform.Forward * movement.Z + Transform.Up * movement.Y  + Transform.Right * movement.X;
            Transform.Position += Vector3.Normalize(normalizedMovement) * factor;
        }

        public void Dispose()
        {
            if (IsMainCamera)
            {
                if(DebugState.DebugMedium)
                    Scriptorium.Warn("Main camera disposed", DazedInstance.LoggingDomain);
                _mainCameraDisposed = true;
            }
            else
                Artist.RemoveSecondaryCamera();
            Transform.TransformationChange -= ReloadView;
            Artist.OnWidowResize -= ReloadProjection;
            m_contractHolder.Dispose();
            // Phone.UnSubscribeToApplicationQuit(Dispose);
            GC.SuppressFinalize(this);
        }
    }
}
