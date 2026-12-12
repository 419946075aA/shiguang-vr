using UnityEditor;
using UnityEngine;

namespace Shiguang.Editor
{
    public sealed class Ch04ImportSettings : AssetPostprocessor
    {
        private void OnPreprocessModel()
        {
            if (!assetPath.StartsWith("Assets/models/ch04_office/"))
                return;
            ModelImporter importer = (ModelImporter)assetImporter;
            importer.globalScale = 1.0f;
            importer.bakeAxisConversion = false;
        }
    }
}
