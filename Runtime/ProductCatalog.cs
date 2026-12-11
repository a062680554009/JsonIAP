using System;
using System.Collections.Generic;
using UnityEngine;

namespace JsonIAP
{
    public enum CatalogProductType { Consumable, NonConsumable, Subscription }

    public sealed class CatalogProduct
    {
        public string Id { get; }
        public CatalogProductType Type { get; }
        internal CatalogProduct(string id, CatalogProductType type)
        {
            Id = id;
            Type = type;
        }
    }

    public sealed class ProductCatalog
    {
        private readonly Dictionary<string, CatalogProduct> byId;
        public IReadOnlyList<CatalogProduct> Products { get; }

        internal ProductCatalog(List<CatalogProduct> products)
        {
            Products = products.AsReadOnly();
            byId = new Dictionary<string, CatalogProduct>(StringComparer.Ordinal);
            foreach (var product in products) byId.Add(product.Id, product);
        }

        public bool TryGet(string id, out CatalogProduct product)
        {
            product = null;
            return id != null && byId.TryGetValue(id, out product);
        }
    }

    public static class CatalogLoader
    {
        [Serializable] private sealed class CatalogData
        {
            public int schemaVersion;
            public ProductData[] products;
        }

        [Serializable] private sealed class ProductData
        {
            public string id;
            public string type;
        }

        // Catalog validation only; never use this as proof of a purchase.
        public static bool TryLoad(string json, out ProductCatalog catalog,
            out IReadOnlyList<string> errors)
        {
            catalog = null;
            var issues = new List<string>();
            errors = issues.AsReadOnly();

            if (string.IsNullOrWhiteSpace(json) || !json.TrimStart().StartsWith("{", StringComparison.Ordinal))
            {
                issues.Add("Expected a JSON object.");
                return false;
            }

            CatalogData data;
            try { data = JsonUtility.FromJson<CatalogData>(json); }
            catch (ArgumentException)
            {
                issues.Add("Could not parse catalog JSON.");
                return false;
            }

            if (data == null)
            {
                issues.Add("Catalog is missing.");
                return false;
            }

            if (data.schemaVersion != 1) issues.Add("schemaVersion must be 1.");
            if (data.products == null || data.products.Length == 0)
            {
                issues.Add("At least one product is required.");
                return false;
            }

            var ids = new HashSet<string>(StringComparer.Ordinal);
            var products = new List<CatalogProduct>();
            for (int i = 0; i < data.products.Length; i++)
            {
                var p = data.products[i];
                string label = "products[" + i + "]: ";
                if (p == null)
                {
                    issues.Add(label + "Product is missing.");
                    continue;
                }

                bool valid = true;
                if (!IsValidId(p.id))
                {
                    issues.Add(label + "ID must contain 1-100 lowercase letters, digits, dots or underscores and begin with a letter or digit.");
                    valid = false;
                }
                else if (!ids.Add(p.id))
                {
                    issues.Add(label + "Duplicate product ID: " + p.id);
                    valid = false;
                }

                CatalogProductType type;
                switch (p.type)
                {
                    case "consumable": type = CatalogProductType.Consumable; break;
                    case "nonConsumable": type = CatalogProductType.NonConsumable; break;
                    case "subscription": type = CatalogProductType.Subscription; break;
                    default:
                        issues.Add(label + "Unknown product type.");
                        valid = false;
                        type = default;
                        break;
                }

                if (valid) products.Add(new CatalogProduct(p.id, type));
            }

            if (issues.Count != 0) return false;
            catalog = new ProductCatalog(products);
            return true;
        }

        private static bool IsValidId(string id)
        {
            if (string.IsNullOrEmpty(id) || id.Length > 100 || !IsAlphaNumeric(id[0])) return false;
            foreach (char c in id)
                if (!IsAlphaNumeric(c) && c != '.' && c != '_') return false;
            return true;
        }

        private static bool IsAlphaNumeric(char c) =>
            (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9');
    }
}
