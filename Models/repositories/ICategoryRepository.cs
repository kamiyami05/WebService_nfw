using System.Collections.Generic;
using WebRestful_nfw.Models.entities;

namespace WebRestful_nfw.Models.repositories
{
    public interface ICategoryRepository
    {
        IEnumerable<category> GetAll();
        IEnumerable<category> SearchByName(string name);
        category GetById(int id);
        bool Exists(string name);
        category Add(category category);
        void Update(category category);
        void Delete(int id);
    }
}