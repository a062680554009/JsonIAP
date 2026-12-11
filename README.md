# JsonIAP

An early-stage Unity package for defining in-app purchase product catalogs in JSON and catching configuration mistakes before connecting to a payment provider.

## Status

Initial development preview (0.1.0). The package targets Unity 2022.3 LTS and newer; Unity compilation and device testing are still pending. No real store integration, transaction processing, receipt validation, entitlements or purchase restoration is included yet.

## Installation

In Unity Package Manager, choose **Add package from git URL** and use the repository URL with the branch or commit that contains this package. Once merged, the default branch can be used:

```
https://github.com/a062680554009/JsonIAP.git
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

## Tests

Install Unity Test Framework in the consuming project and add "com.jsoniap.catalog" to the testables array in Packages/manifest.json. Open Window > General > Test Runner and run Edit Mode tests. The tests are included but have not yet been run in Unity.

## Security and roadmap

Never grant paid content based on a catalog entry or locally simulated purchase. A future Unity IAP adapter should use official store APIs and appropriate purchase verification and entitlement handling.

Next steps: compile and run tests in Unity, implement and test a Unity IAP v5 adapter, document store setup, and evaluate Android/iOS sandbox transactions. Contributions and bug reports are welcome.

## License

New package source, examples and documentation are proposed under MIT; the pre-existing resist.webp asset is excluded pending separate rights verification.
