using UnityEngine;
using UnityEngine.XR;

namespace Shiguang.Interaction
{
    public static class Rig
    {
        public static bool IsController(InputDevice device)
        {
            if (!device.isValid)
                return false;
            if ((device.characteristics & InputDeviceCharacteristics.Controller) != 0)
                return true;
            if ((device.characteristics & InputDeviceCharacteristics.HandTracking) != 0)
                return false;
            return device.TryGetFeatureValue(CommonUsages.trigger, out _);
        }

        public static InputDevice GetController(XRNode node)
        {
            InputDevice device = InputDevices.GetDeviceAtXRNode(node);
            return IsController(device) ? device : default;
        }
    }
}
