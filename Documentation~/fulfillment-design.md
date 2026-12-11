# Proposed production fulfillment boundary

This document is a design plan, not implemented transaction security.

A client-side Unity catalog is not a source of purchase authority. A production app needs store-specific verification and a trusted entitlement service. Never store Apple or Google service credentials in the game client.

Proposed flow:

1. Receive a pending order from the store SDK.
2. Send the required purchase evidence to a trusted backend over an authenticated encrypted connection. Do not log receipts or access tokens.
3. Verify evidence with the appropriate store APIs; check application identity, product identity, purchase state, environment and authenticated account binding.
4. Use a durable unique transaction key to atomically record successful fulfillment and grant the corresponding entitlement or consumable quantity. Handle retries without granting twice.
5. Confirm the pending order only after durable fulfillment has been acknowledged. Keep verification and fulfillment status separate from store confirmation status.
6. Reconcile subscription expiry, refunds, revocations and reinstalls from verified store state.

Before implementation, select the backend, account model and supported stores; document their exact verification contracts. Tests must include duplicate callbacks, concurrent requests, temporary backend failure, wrong product/account, cancelled or revoked purchases, and recovery after confirmation failure.

The current optional bridge does not implement these requirements. Never use the playground or a local mock to grant paid content.
