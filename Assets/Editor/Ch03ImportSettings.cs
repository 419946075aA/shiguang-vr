using UnityEditor;
using UnityEngine;

namespace Shiguang.Editor
{
    public sealed class Ch03ImportSettings : AssetPostprocessor
    {
        private void OnPreprocessModel()
        {
            if (!assetPath.StartsWith("Assets/models/ch03_office/"))
                return;
            ModelImporter importer = (ModelImporter)assetImporter;
            // Blender source is authored in meters: CH03_OfficeShell is 16.4 x 12.4 x 2.92 m
            // and CH03_Desk is 2.4 x 0.8 x 0.74 m.  With globalScale = 2 Unity imported the
            // shell at 32.8 x 24.8 x 5.84 m and the desk at 4.8 x 1.6 x 1.48 m, so the
            // factor double-scaled correct data.  Keep the FBX axis conversion as a root
            // rotation (bakeAxisConversion = false); PlaceModel composes with it instead of
            // overwriting it.
            importer.globalScale = 1.0f;
            importer.bakeAxisConversion = false;
        }
    }
}
