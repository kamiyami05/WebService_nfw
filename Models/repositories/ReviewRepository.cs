using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using WebRestful_nfw.Models.entities;
using WebRestful_nfw.Models.modelviews;

namespace WebRestful_nfw.Models.repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly outerity_shopEntities _context = new outerity_shopEntities();

        public List<ReviewView> GetByProductId(int productId)
        {
            return _context.reviews
                .Where(r => r.product_id == productId)
                .Include(r => r.user)
                .OrderByDescending(r => r.created_at)
                .ToList()
                .Select(r => new ReviewView
                {
                    UserName = r.user != null ? r.user.name : "Người dùng",
                    Rating = r.rating,
                    Comment = r.comment,
                    CreatedAt = r.created_at.HasValue
                        ? r.created_at.Value.ToString("dd/MM/yyyy")
                        : "",
                })
                .ToList();
        }

        public void Add(int userId, ReviewSubmitView model)
        {
            using (var dbTransaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var newReview = new review
                    {
                        product_id = model.ProductId,
                        user_id = userId,
                        rating = model.Rating,
                        comment = model.Comment,
                        created_at = DateTime.Now
                    };

                    _context.reviews.Add(newReview);
                    _context.SaveChanges();

                    if (model.ImageUrls != null && model.ImageUrls.Any())
                    {
                        foreach (var imageUrl in model.ImageUrls)
                        {
                            var reviewImage = new review_images
                            {
                                review_id = newReview.id,
                                url = imageUrl
                            };
                            _context.review_images.Add(reviewImage);
                        }
                        _context.SaveChanges();
                    }

                    dbTransaction.Commit();
                }
                catch (Exception ex)
                {
                    dbTransaction.Rollback();
                    System.Diagnostics.Trace.WriteLine("Add review error: " + ex.Message + " | Stack: " + ex.StackTrace);
                    throw;
                }
            }
        }
    }
}