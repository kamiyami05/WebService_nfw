using System.Collections.Generic;
using WebRestful_nfw.Models.modelviews;

namespace WebRestful_nfw.Models.repositories
{
    public interface IUserRepository
    {
        IEnumerable<UserView> GetAll();
        UserView GetById(int id);
        void Add(UserView model);
        void Update(UserView model);
        void Lock(int id);
    }
}