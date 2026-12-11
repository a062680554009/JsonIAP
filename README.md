# JsonIAP

An early-stage Unity package for defining in-app purchase product catalogs in JSON and catching configuration mistakes before connecting to a payment provider.

## Status

Development preview (0.2.0). Core targets Unity 2022.3 LTS and newer. An optional Unity IAP 5.4.x integration example maps catalogs to store products, connects, fetches products and purchases, and exposes purchase events. Compilation, device testing, production transaction verification and entitlement storage are still pending.

## Installation

In Unity Package Manager, choose **Add package from git URL** and use the repository URL with the branch or commit that contains this package. Use this URL for the current preview; after merging, remove the branch suffix.

```
https://github.com/a062680554009/JsonIAP.git#feature/jsoniap-catalog-preview
```

## Define a catalog

```json
{
  "schemaVersion": 1,
  "products": [
    { "id": "coins_100", "type": "consumable" },
    { "id": "unlock_all", "type": "nonConsumable" }
  ]
}
```

Place your JSON file in Assets and select it, then use **Assets > JsonIAP > Validate selected catalog**. An example catalog can also be imported from the package Samples tab.

## Runtime usage

```csharp
using JsonIAP;
using UnityEngine;

public class CatalogExample : MonoBehaviour
{
    [SerializeField] private TextAsset catalogJson;

    private void Start()
    {
        if (catalogJson == null) return;
        if (!CatalogLoader.TryLoad(catalogJson.text, out var catalog, out var errors))
        {
            foreach (var error in errors) Debug.LogError(error);
            return;
        }

        foreach (var product in catalog.Products)
            Debug.Log(product.Id + ": " + product.Type);
    }
}
```

The loader checks schema version, missing products, duplicate IDs, supported product types and a conservative identifier format (lowercase letters, digits, dots and underscores; 1–100 characters; starts with a letter or digit). This is a package convention, not a guarantee of acceptance by every store. Supported types are consumable, nonConsumable and subscription. Unity's JsonUtility ignores unknown fields; this is semantic validation, not strict JSON Schema validation.

## Optional Unity IAP integration

Install Unity In-App Purchasing 5.4.x separately in Package Manager, then import the Unity IAP v5 Bridge sample. See [integration guide](Documentation~/iap-v5.md). The core catalog has no purchasing dependency. The sample does not automatically fulfill or confirm purchases and is not production-ready.

## Tests

Install Unity Test Framework in the consuming project and add "com.jsoniap.catalog" to the testables array in Packages/manifest.json. Open Window > General > Test Runner and run Edit Mode tests. The tests are included but have not yet been run in Unity. For repeatable Windows runs in a disposable project, see [local test runner](Tools~/README.md) and [verification plan](Documentation~/testing.md).

## Security and roadmap

Never grant paid content based on a catalog entry or locally simulated purchase. The sample uses official store APIs, but production purchase verification and durable, idempotent entitlement handling must be provided by the integrating application.

Next steps: compile and run tests in Unity, test the optional Unity IAP v5 adapter, implement application-specific verification and fulfillment, and evaluate Android/iOS sandbox transactions. Contributions and bug reports are welcome.

## License

New package source, examples and documentation are proposed under MIT; the pre-existing resist.webp asset is excluded pending separate rights verification.
