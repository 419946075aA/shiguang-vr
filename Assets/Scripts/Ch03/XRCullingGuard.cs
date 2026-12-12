using UnityEngine;

namespace Shiguang.Ch03
{
    /// <summary>
    /// PICO/Unity XR can leave the camera's culling matrix narrower than the
    /// actual stereo FOV (or stale when the head turns), so whole models are
    /// frustum-culled until the player looks straight at the direction used for
    /// that matrix.  Rebuild a conservative culling frustum from the current
    /// head pose every frame.  This affects culling only; rendering still uses
    /// the HMD projection.  The scene is small (~13k triangles), so the extra
    /// overdraw is negligible.
    /// </summary>
    [DefaultExecutionOrder(10000)]
    [RequireComponent(typeof(Camera))]
    public sealed class XRCullingGuard : MonoBehaviour
    {
        [SerializeField] private float cullingFieldOfView = 150.0f;

        private Camera targetCamera;

        private void Awake()
        {
            targetCamera = GetComponent<Camera>();
        }

        private void OnPreCull()
        {
            if (targetCamera == null)
                return;
            float aspect = Mathf.Max(targetCamera.aspect, 1.0f);
            Matrix4x4 projection = Matrix4x4.Perspective(
                Mathf.Clamp(cullingFieldOfView, 60.0f, 170.0f),
                aspect,
                targetCamera.nearClipPlane,
                targetCamera.farClipPlane);
            targetCamera.cullingMatrix = projection * targetCamera.worldToCameraMatrix;
            targetCamera.useOcclusionCulling = false;
        }

        private void OnDisable()
        {
            if (targetCamera != null)
                targetCamera.ResetCullingMatrix();
        }
    }
}
