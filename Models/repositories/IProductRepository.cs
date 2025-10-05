using System.Collections.Generic;
using WebRestful_nfw.Models.modelviews;

namespace WebRestful_nfw.Models.repositories
{
    public interface IProductRepository
    {
        IEnumerable<ProductView> GetAll();
        ProductView GetById(int id);
        void Add(ProductView model);
        void Update(ProductView model);
        void Delete(int id);        
        IEnumerable<ProductView> GetRelatedProducts(int categoryId, int currentProductId);
    }
}