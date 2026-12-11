using System;
using System.Collections.Generic;

namespace JsonIAP
{
    public sealed class CatalogAvailability
    {
        public IReadOnlyList<string> Available { get; }
        public IReadOnlyList<string> Missing { get; }
        public IReadOnlyList<string> Unexpected { get; }
        private CatalogAvailability(List<string> available, List<string> missing, List<string> unexpected)
        {
            Available = available.AsReadOnly();
            Missing = missing.AsReadOnly();
            Unexpected = unexpected.AsReadOnly();
        }

        // Store availability is not proof of purchase or ownership.
        public static CatalogAvailability Compare(ProductCatalog catalog, IEnumerable<string> storeIds)
        {
            if (catalog == null) throw new ArgumentNullException(nameof(catalog));
            if (storeIds == null) throw new ArgumentNullException(nameof(storeIds));
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var id in storeIds)
                if (!string.IsNullOrWhiteSpace(id)) ids.Add(id);

            var available = new List<string>();
            var missing = new List<string>();
            var unexpected = new List<string>();
            foreach (var product in catalog.Products)
            {
                if (ids.Contains(product.Id)) available.Add(product.Id);
                else missing.Add(product.Id);
            }
            foreach (var id in ids)
                if (!catalog.TryGet(id, out _)) unexpected.Add(id);
            unexpected.Sort(StringComparer.Ordinal);
            return new CatalogAvailability(available, missing, unexpected);
        }
    }
}
