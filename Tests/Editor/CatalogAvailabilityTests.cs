using System;
using NUnit.Framework;

namespace JsonIAP.Tests
{
    public class CatalogAvailabilityTests
    {
        private static ProductCatalog Catalog()
        {
            Assert.That(CatalogLoader.TryLoad("{\"schemaVersion\":1,\"products\":[{\"id\":\"coins\",\"type\":\"consumable\"},{\"id\":\"unlock\",\"type\":\"nonConsumable\"}]}", out var catalog, out _), Is.True);
            return catalog;
        }

        [Test]
        public void ReportsMissingAvailableAndUnexpectedIds()
        {
            var result = CatalogAvailability.Compare(Catalog(), new[] { "coins", "coins", "other", "z", "a", null, "" });
            Assert.That(result.Available, Is.EqualTo(new[] { "coins" }));
            Assert.That(result.Missing, Is.EqualTo(new[] { "unlock" }));
            Assert.That(result.Unexpected, Is.EqualTo(new[] { "a", "other", "z" }));
        }

        [Test]
        public void EmptyStoreCatalogReportsEverythingMissing()
        {
            var result = CatalogAvailability.Compare(Catalog(), Array.Empty<string>());
            Assert.That(result.Available, Is.Empty);
            Assert.That(result.Missing, Is.EqualTo(new[] { "coins", "unlock" }));
        }

        [Test]
        public void IdentifiersAreCaseSensitive()
        {
            var result = CatalogAvailability.Compare(Catalog(), new[] { "COINS" });
            Assert.That(result.Available, Is.Empty);
            Assert.That(result.Unexpected, Is.EqualTo(new[] { "COINS" }));
        }

        [Test]
        public void RejectsNullArguments()
        {
            Assert.Throws<ArgumentNullException>(() => CatalogAvailability.Compare(null, Array.Empty<string>()));
            Assert.Throws<ArgumentNullException>(() => CatalogAvailability.Compare(Catalog(), null));
        }
    }
}
