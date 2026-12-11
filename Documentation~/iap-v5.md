# Unity IAP 5.4.x integration preview

The catalog package itself requires no purchasing SDK. The optional sample targets the native StoreController API in Unity IAP 5.4.x. The maintainer reported a successful compilation with the optional sample included on Unity 6000.5.4f1 with IAP 5.4.0 requested. Sandbox tests remain pending. Do not use it to take real payments before completing verification.

1. Install Unity In-App Purchasing 5.4.x in a separate Unity test project.
2. Install JsonIAP from its alpha commit or tag and import both samples through Package Manager.
3. Add JsonIapStoreExample to a persistent game object; assign the example JSON or a catalog with your own sandbox product IDs.
4. Configure the appropriate Apple or Google test store and matching product IDs. Initialize any services required by your Unity configuration.
5. In application bootstrap code, subscribe to PendingPurchase, PurchasesFetched, PurchaseFailed, ConfirmationResult, StoreError and AvailabilityChanged before awaiting InitializeAsync. Keep only one controller instance. InitializeAsync starts product retrieval; Ready is set only after purchase history is returned, and is not proof of ownership.
6. Display prices from the store Product metadata rather than trusting JSON prices. Enable purchase controls only for available products and after checking ownership, applicable parental gates and in-flight transaction state. TryPurchase requests a transaction; true means submitted to SDK, not successful payment.
7. Verify each pending order against the appropriate store or trusted backend; persist a transaction identifier and fulfillment atomically, so a repeated callback cannot grant the same content twice. Only then call ConfirmAfterVerifiedFulfillment. Never grant anything merely because a product is present in the catalog.
8. Reconcile previously purchased non-consumables and current subscription entitlements from verified purchase history. Consumables must not be granted again from confirmed order history. The sample fetches history but does not provide an Apple restore button, entitlement ledger, retry/reconnection logic or a verifier.
9. Handle cancellation, deferred transactions, failed confirmation, offline recovery, refunds and revocation before shipping. Never log full receipts or credentials.

## Sandbox checklist

- [ ] Package imports and Edit Mode tests pass.
- [ ] Invalid and duplicate catalog identifiers are rejected.
- [ ] Missing products are reported and cannot be purchased through the sample.
- [ ] Offline launch leaves purchase UI disabled.
- [ ] Purchase success, cancellation and deferred payment are handled.
- [ ] Replayed pending order does not duplicate fulfillment.
- [ ] Confirmation happens only after verified durable fulfillment.
- [ ] Failed confirmation can be safely retried.
- [ ] Restore and entitlement reconciliation work across reinstall.
- [ ] Apple and Google sandbox devices tested separately.

Official references: https://docs.unity.com/iap/set-up-in-app-purchasing and https://docs.unity.com/en-us/iap/purchases .
