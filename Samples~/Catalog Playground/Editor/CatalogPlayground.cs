using System;
using UnityEditor;
using UnityEngine;

namespace JsonIAP.Samples
{
    public sealed class CatalogPlayground : EditorWindow
    {
        private const string DefaultJson = @"{
  ""schemaVersion"": 1,
  ""products"": [
    { ""id"": ""coins_100"", ""type"": ""consumable"" },
    { ""id"": ""unlock_all"", ""type"": ""nonConsumable"" },
    { ""id"": ""monthly"", ""type"": ""subscription"" }
  ]
}";
        [SerializeField] private string json = DefaultJson;
        [SerializeField] private string simulatedIds = "coins_100, unlock_all, retired_product";
        private Vector2 scroll;
        private ProductCatalog catalog;
        private CatalogAvailability availability;
        private string error;

        [MenuItem("Window/JsonIAP/Catalog Playground")]
        public static void Open() => GetWindow<CatalogPlayground>("JsonIAP Playground");

        private void OnEnable() => Evaluate();

        private void Evaluate()
        {
            catalog = null;
            availability = null;
            error = null;
            if (!CatalogLoader.TryLoad(json, out catalog, out var issues))
            {
                error = string.Join("\n", issues);
                return;
            }
            var ids = (simulatedIds ?? "").Split(new[] { ',', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            for (var i = 0; i < ids.Length; i++) ids[i] = ids[i].Trim();
            availability = CatalogAvailability.Compare(catalog, ids);
        }

        private void OnGUI()
        {
            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.LabelField("JSON Catalog Playground", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Offline demonstration only. Simulated store IDs are not purchases or proof of ownership.", MessageType.Info);
            EditorGUI.BeginChangeCheck();
            EditorGUILayout.LabelField("Product catalog JSON");
            json = EditorGUILayout.TextArea(json, GUILayout.MinHeight(160));
            EditorGUILayout.LabelField("Simulated store IDs (comma or newline separated)");
            simulatedIds = EditorGUILayout.TextArea(simulatedIds, GUILayout.MinHeight(45));
            if (EditorGUI.EndChangeCheck()) Evaluate();
            if (GUILayout.Button("Reset example"))
            {
                json = DefaultJson;
                simulatedIds = "coins_100, unlock_all, retired_product";
                Evaluate();
                GUI.FocusControl(null);
            }
            EditorGUILayout.Space();
            if (error != null) EditorGUILayout.HelpBox(error, MessageType.Error);
            else if (catalog != null && availability != null)
            {
                EditorGUILayout.LabelField("Valid products: " + catalog.Products.Count, EditorStyles.boldLabel);
                foreach (var item in catalog.Products)
                    EditorGUILayout.LabelField(item.Id, item.Type.ToString());
                ShowGroup("Available", availability.Available, MessageType.Info);
                ShowGroup("Missing", availability.Missing, MessageType.Warning);
                ShowGroup("Unexpected", availability.Unexpected, MessageType.Warning);
            }
            EditorGUILayout.EndScrollView();
        }

        private static void ShowGroup(string label, System.Collections.Generic.IReadOnlyList<string> ids, MessageType type)
        {
            EditorGUILayout.HelpBox(label + " (" + ids.Count + "): " + (ids.Count == 0 ? "None" : string.Join(", ", ids)), ids.Count == 0 ? MessageType.Info : type);
        }
    }
}
