using System;
using System.Collections.Generic;
using Magazine.Core.Models;

namespace Magazine.Core.Services
{
    public interface IProductService
    {
        Product Add(Product product);
        Product? Remove(Guid id);
        Product? Edit(Guid id, Product updatedProduct);
        Product? Search(Func<Product, bool> predicate);
        IEnumerable<Product> GetAll();
    }
}