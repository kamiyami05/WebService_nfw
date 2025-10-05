using System.Collections.Generic;
using WebRestful_nfw.Models.modelviews;

namespace WebRestful_nfw.Models.repositories
{
    public interface IReviewRepository
    {
        List<ReviewView> GetByProductId(int productId);
        void Add(int userId, ReviewSubmitView model);

    }
}