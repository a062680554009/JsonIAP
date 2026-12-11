using NUnit.Framework;

namespace JsonIAP.Tests
{
    public class CatalogLoaderTests
    {
        private static string Wrap(string products, int version = 1) =>
            "{\"schemaVersion\":" + version + ",\"products\":[" + products + "]}";

        [Test]
        public void LoadsValidCatalogAndFindsProduct()
        {
            var json = Wrap("{\"id\":\"coins_100\",\"type\":\"consumable\"},{\"id\":\"unlock_all\",\"type\":\"nonConsumable\"},{\"id\":\"monthly\",\"type\":\"subscription\"}");
            Assert.That(CatalogLoader.TryLoad(json, out var catalog, out var errors), Is.True, string.Join("; ", errors));
            Assert.That(catalog.Products.Count, Is.EqualTo(3));
            Assert.That(catalog.TryGet("coins_100", out var product), Is.True);
            Assert.That(product.Type, Is.EqualTo(CatalogProductType.Consumable));
            Assert.That(catalog.TryGet("missing", out _), Is.False);
            Assert.That(catalog.TryGet(null, out _), Is.False);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("[]")]
        [TestCase("{}")]
        [TestCase("{")]
        public void RejectsMissingOrInvalidCatalog(string json)
        {
            Assert.That(CatalogLoader.TryLoad(json, out var catalog, out var errors), Is.False);
            Assert.That(catalog, Is.Null);
            Assert.That(errors, Is.Not.Empty);
        }

        [Test]
        public void RejectsDuplicateIds()
        {
            const string p = "{\"id\":\"coins\",\"type\":\"consumable\"}";
            Assert.That(CatalogLoader.TryLoad(Wrap(p + "," + p), out _, out var errors), Is.False);
            Assert.That(string.Join(" ", errors), Does.Contain("Duplicate"));
        }

        [TestCase("Uppercase", "consumable")]
        [TestCase("", "consumable")]
        [TestCase("coins", "unknown")]
        [TestCase("coins", "0")]
        [TestCase("coins", "")]
        public void RejectsInvalidProducts(string id, string type)
        {
            Assert.That(CatalogLoader.TryLoad(Wrap("{\"id\":\"" + id + "\",\"type\":\"" + type + "\"}"), out var catalog, out var errors), Is.False);
            Assert.That(catalog, Is.Null);
            Assert.That(errors, Is.Not.Empty);
        }

        [Test]
        public void RejectsUnsupportedSchemaVersion()
        {
            Assert.That(CatalogLoader.TryLoad(Wrap("{\"id\":\"coins\",\"type\":\"consumable\"}", 2), out _, out _), Is.False);
        }

        [Test]
        public void RejectsEmptyProducts()
        {
            Assert.That(CatalogLoader.TryLoad(Wrap(""), out _, out _), Is.False);
        }
    }
}
