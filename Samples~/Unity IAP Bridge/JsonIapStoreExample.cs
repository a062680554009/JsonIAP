using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using JsonIAP;
using UnityEngine;
using UnityEngine.Purchasing;

namespace JsonIAP.Samples
{
    // Optional sample: install Unity IAP 5.4.x before importing.
    // One instance for the lifetime of the application, not per shop screen.
    public sealed class JsonIapStoreExample : MonoBehaviour
    {
        [SerializeField] private TextAsset catalogJson;
        private StoreController store;
        private ProductCatalog catalog;
        private readonly Dictionary<string, Product> available =
            new Dictionary<string, Product>(StringComparer.Ordinal);
        private bool connected;
        private bool started;
        private bool disposed;
        public bool Ready { get; private set; }

        public event Action<PendingOrder> PendingPurchase;
        public event Action<Orders> PurchasesFetched;
        public event Action<FailedOrder> PurchaseFailed;
        public event Action<Order> ConfirmationResult;
        public event Action<string> StoreError;
        public event Action<CatalogAvailability> AvailabilityChanged;

        // Call from a persistent bootstrap after wiring all fulfillment listeners.
        public async Task InitializeAsync()
        {
            if (disposed || started) throw new InvalidOperationException("Use a single fresh store instance.");
            if (catalogJson == null) throw new InvalidOperationException("Assign a catalog JSON asset.");
            if (PendingPurchase == null || PurchasesFetched == null)
                throw new InvalidOperationException("Register pending and restored purchase handlers before connecting.");
            if (!CatalogLoader.TryLoad(catalogJson.text, out catalog, out var errors))
                throw new InvalidOperationException(string.Join("; ", errors));

            started = true;
            store = UnityIAPServices.StoreController();
            store.OnStoreDisconnected += OnDisconnected;
            store.OnProductsFetched += OnProductsFetched;
            store.OnProductsFetchFailed += OnProductsFetchFailed;
            store.OnPurchasePending += OnPending;
            store.OnPurchaseFailed += OnFailed;
            store.OnPurchaseConfirmed += OnConfirmed;
            store.OnPurchasesFetched += OnFetched;
            store.OnPurchasesFetchFailed += OnPurchasesFetchFailed;
            try
            {
                connected = true;
                await store.Connect();
                if (disposed || !connected) return;
                var definitions = new List<ProductDefinition>();
                foreach (var p in catalog.Products)
                {
                    ProductType type;
                    switch (p.Type)
                    {
                        case CatalogProductType.Consumable: type = ProductType.Consumable; break;
                        case CatalogProductType.NonConsumable: type = ProductType.NonConsumable; break;
                        case CatalogProductType.Subscription: type = ProductType.Subscription; break;
                        default: throw new ArgumentOutOfRangeException();
                    }
                    definitions.Add(new ProductDefinition(p.Id, type));
                }
                store.FetchProducts(definitions);
            }
            catch
            {
                connected = false;
                Ready = false;
                throw;
            }
        }

        private void OnProductsFetched(List<Product> products)
        {
            if (disposed || !connected) return;
            Ready = false;
            available.Clear();
            var ids = new List<string>();
            foreach (var product in products)
            {
                if (product != null && product.availableToPurchase)
                {
                    ids.Add(product.definition.id);
                    if (catalog.TryGet(product.definition.id, out _))
                        available[product.definition.id] = product;
                }
            }
            AvailabilityChanged?.Invoke(CatalogAvailability.Compare(catalog, ids));
            store.FetchPurchases();
        }

        private void OnFetched(Orders orders)
        {
            if (disposed || !connected) return;
            // This event reports orders, not verified entitlements.
            PurchasesFetched?.Invoke(orders);
            Ready = true;
        }

        public bool TryGetAvailableProduct(string id, out Product product)
        {
            product = null;
            return Ready && id != null && available.TryGetValue(id, out product);
        }

        // Caller is responsible for UI, entitlement and in-flight purchase state.
        public bool TryPurchase(string id)
        {
            if (!TryGetAvailableProduct(id, out var product)) return false;
            store.PurchaseProduct(product);
            return true;
        }

        // Call only AFTER authenticating the order and durably, idempotently fulfilling it.
        // This sample does not verify receipts, grant entitlements or persist rewards.
        public void ConfirmAfterVerifiedFulfillment(PendingOrder order)
        {
            if (disposed || !connected || order == null)
                throw new InvalidOperationException("A connected store and a pending order are required.");
            store.ConfirmPurchase(order);
        }

        private void OnPending(PendingOrder order) => PendingPurchase?.Invoke(order);
        private void OnFailed(FailedOrder order) => PurchaseFailed?.Invoke(order);
        private void OnConfirmed(Order order) => ConfirmationResult?.Invoke(order);
        private void OnDisconnected(StoreConnectionFailureDescription failure)
        {
            connected = false;
            Ready = false;
            available.Clear();
            StoreError?.Invoke("Store disconnected.");
        }
        private void OnProductsFetchFailed(ProductFetchFailed failure)
        {
            Ready = false;
            available.Clear();
            StoreError?.Invoke("Product fetch failed.");
        }
        private void OnPurchasesFetchFailed(PurchasesFetchFailureDescription failure)
        {
            Ready = false;
            StoreError?.Invoke("Purchase history fetch failed.");
        }

        private void OnDestroy()
        {
            disposed = true;
            Ready = false;
            connected = false;
            available.Clear();
            if (store == null) return;
            store.OnStoreDisconnected -= OnDisconnected;
            store.OnProductsFetched -= OnProductsFetched;
            store.OnProductsFetchFailed -= OnProductsFetchFailed;
            store.OnPurchasePending -= OnPending;
            store.OnPurchaseFailed -= OnFailed;
            store.OnPurchaseConfirmed -= OnConfirmed;
            store.OnPurchasesFetched -= OnFetched;
            store.OnPurchasesFetchFailed -= OnPurchasesFetchFailed;
        }
    }
}
