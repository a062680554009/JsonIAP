using UnityEditor;
using UnityEngine;

namespace JsonIAP.Editor
{
    internal static class CatalogValidationMenu
    {
        private const string Menu = "Assets/JsonIAP/Validate selected catalog";

        [MenuItem(Menu, true)]
        private static bool CanValidate() =>
            Selection.activeObject is TextAsset;

        [MenuItem(Menu)]
        private static void Validate()
        {
            var asset = Selection.activeObject as TextAsset;
            if (asset == null) return;
            if (CatalogLoader.TryLoad(asset.text, out var catalog, out var errors))
                Debug.Log("JsonIAP: Valid catalog with " + catalog.Products.Count + " products.", asset);
            else
                foreach (var error in errors) Debug.LogError("JsonIAP: " + error, asset);
        }
    }
}
