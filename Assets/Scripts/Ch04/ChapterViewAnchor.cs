using System.Collections;
using UnityEngine;
using UnityEngine.XR;

namespace Shiguang.Ch04
{
    /// <summary>
    /// CH.04 content is authored facing Unity -Z (Blender +Y -> Unity -Z).
    /// PICO's tracking pose at launch can have any local yaw, and the headset is
    /// often still lying on the desk when the chapter starts.  Aligning to that
    /// lying pose would put the desk behind the player as soon as the headset is
    /// picked up, so wait until the head is actually upright (and stable) before
    /// applying the one-time tracking-origin yaw offset.  The room/desk keep
    /// their authored positions and head tracking stays fully live afterwards.
    /// </summary>
    public sealed class ChapterViewAnchor : MonoBehaviour
    {
        [SerializeField] private float targetWorldYaw = 180.0f;
        [SerializeField] private float minimumSettleSeconds = 0.75f;
        [SerializeField] private float uprightHoldSeconds = 0.45f;

        private bool aligned;
        private bool wasPrimaryPressed;

        public void RecenterNow()
        {
            Camera camera = Camera.main;
            if (camera != null)
                Align(camera);
        }

        private void Update()
        {
            InputDevice right = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            bool pressed = right.TryGetFeatureValue(CommonUsages.primaryButton, out bool value) && value;
            if (pressed && !wasPrimaryPressed && Time.realtimeSinceStartup > 1.0f)
            {
                Camera camera = Camera.main;
                if (camera != null && camera.transform.up.y > 0.4f)
                {
                    StopAllCoroutines();
                    Align(camera);
                }
            }
            wasPrimaryPressed = pressed;
        }

        private IEnumerator Start()
        {
            float startedAt = Time.realtimeSinceStartup;
            float uprightSince = -1.0f;
            while (!aligned)
            {
                Camera camera = Camera.main;
                if (camera != null)
                {
                    // world up, so a headset lying on its side/back does not count
                    bool upright = camera.transform.up.y > 0.4f;
                    if (upright)
                    {
                        if (uprightSince < 0.0f)
                            uprightSince = Time.realtimeSinceStartup;
                        if (Time.realtimeSinceStartup - startedAt >= minimumSettleSeconds
                            && Time.realtimeSinceStartup - uprightSince >= uprightHoldSeconds)
                        {
                            Align(camera);
                            yield break;
                        }
                    }
                    else
                    {
                        uprightSince = -1.0f;
                    }
                }
                yield return null;
            }
        }

        private void Align(Camera camera)
        {
            float localYaw = camera.transform.localEulerAngles.y;
            transform.rotation = Quaternion.Euler(0.0f, targetWorldYaw - localYaw, 0.0f);
            aligned = true;
            Debug.Log("SHIGUANG_VIEW_ANCHOR localYaw=" + localYaw.ToString("F2")
                + " origin=" + transform.eulerAngles.ToString("F2")
                + " camera=" + camera.transform.eulerAngles.ToString("F2")
                + " up=" + camera.transform.up.y.ToString("F2"));
        }
    }
}
