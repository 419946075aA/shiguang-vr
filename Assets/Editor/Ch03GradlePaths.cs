using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using UnityEditor.Android;
using UnityEngine;

namespace Shiguang.Editor
{
    public sealed class Ch03GradlePaths : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 1000;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            string root = Directory.GetParent(path)?.FullName;
            // Let Unity select its SDK. A local ASCII alias can be supplied for
            // Windows installations where the generated Gradle path is garbled.
            string sdk = Environment.GetEnvironmentVariable("SHIGUANG_ANDROID_SDK");
            if (!string.IsNullOrEmpty(root) && !string.IsNullOrWhiteSpace(sdk))
            {
                sdk = Path.GetFullPath(sdk);
                if (!Directory.Exists(Path.Combine(sdk, "platforms")))
                    throw new DirectoryNotFoundException("Invalid SHIGUANG_ANDROID_SDK: " + sdk);
                SetProperty(Path.Combine(root, "local.properties"), "sdk.dir", sdk);
                string aapt2 = Environment.GetEnvironmentVariable("SHIGUANG_AAPT2");
                if (!string.IsNullOrWhiteSpace(aapt2))
                {
                    aapt2 = Path.GetFullPath(aapt2);
                    if (!File.Exists(aapt2)) throw new FileNotFoundException("Invalid SHIGUANG_AAPT2", aapt2);
                    SetProperty(Path.Combine(root, "gradle.properties"), "android.aapt2FromMavenOverride", aapt2);
                }
            }

            string manifestPath = Path.Combine(path, "src/main/AndroidManifest.xml");
            if (!File.Exists(manifestPath)) return;
            XDocument manifest = XDocument.Load(manifestPath);
            XName androidName = "{http://schemas.android.com/apk/res/android}name";
            var internetPermissions = manifest.Root.Elements("uses-permission")
                .Where(item => (string)item.Attribute(androidName) == "android.permission.INTERNET").ToList();
            if (internetPermissions.Count == 0) return;
            internetPermissions.ForEach(item => item.Remove());
            manifest.Save(manifestPath);
            Debug.Log("SHIGUANG_OFFLINE_PERMISSIONS_REMOVED " + internetPermissions.Count);
        }

        private static void SetProperty(string path, string key, string value)
        {
            string prefix = key + "=";
            string[] lines = File.Exists(path) ? File.ReadAllLines(path) : Array.Empty<string>();
            var kept = lines.Where(line => !line.TrimStart().StartsWith(prefix, StringComparison.Ordinal)).ToList();
            kept.Add(prefix + value.Replace('\\', '/').Replace(":", "\\:"));
            File.WriteAllLines(path, kept);
        }
    }
}
