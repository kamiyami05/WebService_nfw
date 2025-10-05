using System;
using System.Linq;
using System.Collections.Generic;
using WebRestful_nfw.Models.entities;
using WebRestful_nfw.Models.modelviews;
using System.Data.Entity;
using System.Transactions;

namespace WebRestful_nfw.Models.repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly outerity_shopEntities _context = new outerity_shopEntities();

        public IEnumerable<ProductView> GetAll()
        {
            var productsFromDb = _context.products
                .Include(p => p.category)
                .Include(p => p.product_variants.Select(v => v.product_images))
                .AsNoTracking()
                .ToList();

            return productsFromDb.Select(p =>
            {
                var firstVariantWithImage = p.product_variants.FirstOrDefault(v => v.product_images.Any());
                var mainImageUrl = firstVariantWithImage?.product_images.FirstOrDefault(i => i.is_main == true)?.url ?? firstVariantWithImage?.product_images.FirstOrDefault()?.url;

                return new ProductView
                {
                    Id = p.id,
                    Name = p.name,
                    CategoryId = p.category_id,
                    CategoryName = p.category?.name,
                    MainImageUrl = mainImageUrl,
                    TotalStock = (int)(p.product_variants.Any() ? p.product_variants.Sum(v => v.stock) : 0),
                    Variants = p.product_variants.Select(v => new VariantView { Price = v.price }).ToList()
                };
            }).ToList();
        }

        public ProductView GetById(int id)
        {
            var p = _context.products
                .Include(x => x.category)
                .Include(x => x.product_variants.Select(v => v.product_images))
                .AsNoTracking()
                .FirstOrDefault(x => x.id == id);

            if (p == null) return null;

            var firstVariantWithImage = p.product_variants.FirstOrDefault(v => v.product_images.Any());
            var mainImageUrl = firstVariantWithImage?.product_images.FirstOrDefault(i => i.is_main == true)?.url ?? firstVariantWithImage?.product_images.FirstOrDefault()?.url;

            return new ProductView
            {
                Id = p.id,
                Name = p.name,
                Description = p.description,
                CategoryId = p.category_id,
                CategoryName = p.category?.name,
                MainImageUrl = mainImageUrl,
                TotalSoldCount = p.product_variants.Sum(v => (int?)v.sold_count) ?? 0,
                Variants = p.product_variants.Select(v => new VariantView
                {
                    Id = v.id,
                    Price = v.price,
                    Size = v.size,
                    Color = v.color,
                    Stock = (int)v.stock,
                    ImageUrl = v.product_images.FirstOrDefault()?.url
                }).ToList()
            };
        }
        public void Add(ProductView model)
        {
            using (var scope = new TransactionScope())
            {
                var productEntity = new product
                {
                    name = model.Name,
                    description = model.Description,
                    category_id = model.CategoryId,
                    created_at = DateTime.Now
                };
                _context.products.Add(productEntity);
                _context.SaveChanges();

                if (model.Variants != null)
                {
                    foreach (var variantView in model.Variants)
                    {
                        var variantEntity = new product_variants
                        {
                            product_id = productEntity.id,
                            price = variantView.Price,
                            size = variantView.Size,
                            color = variantView.Color,
                            stock = variantView.Stock,
                            sold_count = 0
                        };
                        _context.product_variants.Add(variantEntity);
                        _context.SaveChanges();

                        if (!string.IsNullOrEmpty(variantView.ImageUrl))
                        {
                            var imageEntity = new product_images
                            {
                                variant_id = variantEntity.id,
                                url = variantView.ImageUrl,
                                is_main = model.Variants.IndexOf(variantView) == 0
                            };
                            _context.product_images.Add(imageEntity);
                        }
                    }
                }
                _context.SaveChanges();
                scope.Complete();
            }
        }
        public void Update(ProductView model)
        {
            using (var scope = new TransactionScope())
            {
                var productInDb = _context.products.Include(p => p.product_variants.Select(v => v.product_images))
                                        .FirstOrDefault(p => p.id == model.Id);
                if (productInDb == null) return;
                productInDb.name = model.Name;
                productInDb.description = model.Description;
                productInDb.category_id = model.CategoryId;
                foreach (var variant in productInDb.product_variants.ToList())
                {
                    foreach (var image in variant.product_images.ToList())
                    {
                        _context.product_images.Remove(image);
                    }
                    _context.product_variants.Remove(variant);
                }
                _context.SaveChanges();

                if (model.Variants != null)
                {
                    foreach (var variantView in model.Variants)
                    {
                        var variantEntity = new product_variants
                        {
                            product_id = productInDb.id,
                            price = variantView.Price,
                            size = variantView.Size,
                            color = variantView.Color,
                            stock = variantView.Stock
                        };
                        _context.product_variants.Add(variantEntity);
                        _context.SaveChanges();

                        if (!string.IsNullOrEmpty(variantView.ImageUrl))
                        {
                            var imageEntity = new product_images
                            {
                                variant_id = variantEntity.id,
                                url = variantView.ImageUrl,
                                is_main = model.Variants.IndexOf(variantView) == 0
                            };
                            _context.product_images.Add(imageEntity);
                        }
                    }
                }

                _context.SaveChanges();
                scope.Complete();
            }
        }

        public void Delete(int id)
        {
            var product = _context.products.Find(id);
            if (product != null)
            {
                _context.products.Remove(product);
                _context.SaveChanges();
            }
        }
        public IEnumerable<ProductView> GetRelatedProducts(int categoryId, int currentProductId)
        {
            var relatedProductsFromDb = _context.products
                .Where(p => p.category_id == categoryId && p.id != currentProductId)
                .Include(p => p.product_variants.Select(v => v.product_images))
                .AsNoTracking()
                .Take(20)
                .ToList();
            var randomProducts = relatedProductsFromDb
                .OrderBy(p => Guid.NewGuid())
                .Take(5);
            return randomProducts.Select(p =>
            {
                var firstVariantWithImage = p.product_variants.FirstOrDefault(v => v.product_images.Any());
                var mainImageUrl = firstVariantWithImage?.product_images.FirstOrDefault(i => i.is_main == true)?.url
                                   ?? firstVariantWithImage?.product_images.FirstOrDefault()?.url;

                return new ProductView
                {
                    Id = p.id,
                    Name = p.name,
                    MainImageUrl = mainImageUrl,
                    Variants = p.product_variants.Select(v => new VariantView { Price = v.price }).ToList()
                };
            }).ToList();
        }
    }
}