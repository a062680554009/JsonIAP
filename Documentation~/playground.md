# Catalog Playground (development preview)

This sample is for an offline demonstration, not a checkout UI. No store credentials or purchasing SDK are needed.

1. Import the Catalog Playground sample in Package Manager from the alpha.2 development package.
2. Open Window > JsonIAP > Catalog Playground.
3. With default inputs, expect 3 valid products, 2 available, 1 missing (monthly), and 1 unexpected (retired_product).
4. Add monthly to the simulated IDs. The missing count should become zero.
5. Duplicate a product in the JSON. The validation error should replace the comparison.
6. Click Reset example to recover the defaults.

For a short demo recording: show the default state, add the missing ID, introduce a duplicate, then reset. Label the store list as simulated. Do not imply that a real purchase occurred.

This sample has not yet been compiled or visually checked in Unity.
