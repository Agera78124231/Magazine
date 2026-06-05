using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Magazine.Core.Models;
using Magazine.Core.Services;
using Microsoft.Extensions.Configuration;

namespace Magazine.WebApi.Services
{
    public class ProductService : IProductService
    {
        private List<Product> _products;
        private readonly string _filePath;
        private readonly object _lockObj = new object();

        public ProductService(IConfiguration config)
        {
            _filePath = config["DataBaseFilePath"] ?? "products.json";
            InitFromFile();
        }

        private void InitFromFile()
        {
            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                _products = JsonSerializer.Deserialize<List<Product>>(json) ?? new List<Product>();
            }
            else
            {
                _products = new List<Product>();
            }
        }

        private void WriteToFile()
        {
            lock (_lockObj)
            {
                var json = JsonSerializer.Serialize(_products);
                File.WriteAllText(_filePath, json);
            }
        }

        public Product Add(Product product)
        {
            lock (_lockObj)
            {
                product.Id = Guid.NewGuid();
                _products.Add(product);
                WriteToFile();
                return product;
            }
        }

        public Product? Remove(Guid id)
        {
            lock (_lockObj)
            {
                var product = _products.FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    _products.Remove(product);
                    WriteToFile();
                }
                return product;
            }
        }

        public Product? Edit(Guid id, Product updatedProduct)
        {
            lock (_lockObj)
            {
                var existing = _products.FirstOrDefault(p => p.Id == id);
                if (existing == null) return null;
                existing.Name = updatedProduct.Name;
                existing.Definition = updatedProduct.Definition;
                existing.Price = updatedProduct.Price;
                existing.Image = updatedProduct.Image;
                existing.Category = updatedProduct.Category;
                WriteToFile();
                return existing;
            }
        }

        public Product? Search(Func<Product, bool> predicate)
        {
            return _products.FirstOrDefault(predicate);
        }

        public IEnumerable<Product> GetAll()
        {
            return _products.ToList();
        }
    }
}