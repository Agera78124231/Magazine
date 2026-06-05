using NUnit.Framework;
using Magazine.Core.Models;
using Magazine.WebApi.Services;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Linq;

namespace Magazine.Tests
{
    public class TestsProductService
    {
        private ProductService _service;
        private string _testFile = "test_products.json";

        [SetUp]
        public void Setup()
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new[] { new KeyValuePair<string, string>("DataBaseFilePath", _testFile) })
                .Build();
            _service = new ProductService(config);
        }

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(_testFile)) File.Delete(_testFile);
        }

        [Test]
        public void Add_ShouldIncreaseCountAndSaveToFile()
        {
            var product = new Product { Name = "Test", Price = 100 };
            var added = _service.Add(product);
            Assert.AreEqual(1, _service.GetAll().Count());
            Assert.IsTrue(File.Exists(_testFile));
        }

        [Test]
        public void Remove_ShouldDeleteProduct()
        {
            var product = _service.Add(new Product { Name = "ToDelete", Price = 50 });
            var deleted = _service.Remove(product.Id);
            Assert.IsNotNull(deleted);
            Assert.AreEqual(0, _service.GetAll().Count());
        }
    }
}