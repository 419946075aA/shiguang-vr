using System;
using System.IO;
using TMPro;
using UnityEngine;

namespace Shiguang.Ch03
{
    [Serializable]
    public sealed class ViewCalibrationData
    {
        // CH.03 scene content is authored facing +Z, so the default is no extra yaw.
        // Values in this file are an offset applied on top of "World Orientation".
        public float yaw;
        public float pitch;
    }

    public sealed class ViewCalibration : MonoBehaviour
    {
        [SerializeField] private TMP_Text statusText;
        private Transform world;
        private Quaternion baseRotation = Quaternion.identity;
        private ViewCalibrationData data = new ViewCalibrationData();
        private string path;

        private void Awake()
        {
            GameObject worldObject = GameObject.Find("World Orientation");
            if (worldObject != null)
                world = worldObject.transform;
            if (world != null)
                baseRotation = world.rotation;
            path = Path.Combine(Application.persistentDataPath, "view_calibration.json");
            if (File.Exists(path))
            {
                try
                {
                    data = JsonUtility.FromJson<ViewCalibrationData>(File.ReadAllText(path)) ?? new ViewCalibrationData();
                }
                catch (Exception exception)
                {
                    Debug.LogWarning("SHIGUANG_VIEW_CAL_READ_FAILED " + exception.Message);
                    data = new ViewCalibrationData();
                }
            }
            Apply();
        }

        public void YawLeft() => Adjust(-15.0f, 0.0f);
        public void YawRight() => Adjust(15.0f, 0.0f);
        public void PitchUp() => Adjust(0.0f, 15.0f);
        public void PitchDown() => Adjust(0.0f, -15.0f);

        public void Save()
        {
            File.WriteAllText(path, JsonUtility.ToJson(data, true));
            Debug.Log("SHIGUANG_VIEW_CAL " + data.yaw + "," + data.pitch + " PATH " + path);
        }

        public void ResetView()
        {
            data.yaw = 0.0f;
            data.pitch = 0.0f;
            Apply();
            Save();
        }

        private void Adjust(float yawDelta, float pitchDelta)
        {
            data.yaw = Mathf.Repeat(data.yaw + yawDelta, 360.0f);
            data.pitch = Mathf.Clamp(data.pitch + pitchDelta, -90.0f, 90.0f);
            Apply();
        }

        private void Apply()
        {
            if (world != null)
                world.rotation = baseRotation * Quaternion.Euler(data.pitch, data.yaw, 0.0f);
            if (statusText != null)
                statusText.text = "视角 " + data.yaw.ToString("0") + "°\n俯仰 " + data.pitch.ToString("0") + "°";
        }
    }
}
