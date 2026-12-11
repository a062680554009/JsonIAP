# JsonIAP

**Development: v0.2.0-alpha.2 · Published: v0.2.0-alpha.1** · MIT (package source only)

An early-stage Unity package for defining in-app purchase product catalogs in JSON and catching configuration mistakes before connecting to a payment provider.

## Status

Alpha preview. Core targets Unity 2022.3 LTS and newer, but the only reported tested editor is Unity 6000.5.4f1 on Windows. For the published alpha.1 code, the maintainer's console output on 2026-12-11 reports 18/18 Edit Mode tests passing with and without the optional Unity IAP 5.4.0 sample included (36 executions, 18 distinct cases; exit code 0 in both runs). The sample was included in the second compilation, not exercised against a real store. Original XML and editor logs were not independently inspected. Device testing, transaction verification and entitlement storage are still pending.

## Installation

In Unity Package Manager, choose **Add package from git URL** and use the following published tag URL. The alpha.1 Git URL resolved correctly in a maintainer test, but the runtime and test assemblies were missing and no tests were discovered. The published tag lacks Unity asset metadata. Use the embedded local runner for alpha.1 evaluation or a corrected alpha.2 candidate once validated; do not treat alpha.1 Git installation as functional.

```
https://github.com/a062680554009/JsonIAP.git#v0.2.0-alpha.1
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

## Catalog Playground (alpha.2 development sample)

Import the Catalog Playground sample from the development version and open **Window > JsonIAP > Catalog Playground**. Edit JSON, simulate store IDs, and compare available, missing and unexpected products. No SDK, account, or purchase is required. The new sample is not yet compiled in Unity. See [demo guide](Documentation~/playground.md).

## Optional Unity IAP integration

Install Unity In-App Purchasing 5.4.x separately in Package Manager, then import the Unity IAP v5 Bridge sample. See [integration guide](Documentation~/iap-v5.md). The core catalog has no purchasing dependency. The sample does not automatically fulfill or confirm purchases and is not production-ready.

## Tests

Install Unity Test Framework in the consuming project and add "com.jsoniap.catalog" to the testables array in Packages/manifest.json. Open Window > General > Test Runner and run Edit Mode tests. Both local test configurations were reported passing on Unity 6000.5.4f1. For repeatable Windows runs in a disposable project, see [local test runner](Tools~/README.md) and [verification plan](Documentation~/testing.md).

## Security and roadmap

Never grant paid content based on a catalog entry or locally simulated purchase. The sample uses official store APIs, but production purchase verification and durable, idempotent entitlement handling must be provided by the integrating application.

Next steps: verify Git URL installation, collect reproducible test XML, test the optional IAP adapter against sandbox stores, implement application-specific verification and fulfillment, and evaluate Android/iOS sandbox transactions. Contributions and bug reports are welcome.

## License

Package source, examples and documentation are provided under MIT. The pre-existing resist.webp asset is not covered by the license. It remains in the repository for preservation; do not reuse or redistribute it without separate rights verification. The local test runner excludes it.
