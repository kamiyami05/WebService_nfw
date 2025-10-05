using System.Collections.Generic;
using System.Data;
using System.Linq;
using WebRestful_nfw.Models.entities;
using EntityState = System.Data.Entity.EntityState;

namespace WebRestful_nfw.Models.repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly outerity_shopEntities _context;

        public CategoryRepository()
        {
            _context = new outerity_shopEntities();
        }

        public IEnumerable<category> GetAll()
        {
            return _context.categories.ToList();
        }

        public category GetById(int id)
        {
            return _context.categories.Find(id);
        }

        public category Add(category category)
        {
            var addedCategory = _context.categories.Add(category);
            _context.SaveChanges();
            return addedCategory;
        }

        public void Update(category category)
        {
            _context.Entry(category).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var category = _context.categories.Find(id);
            if (category != null)
            {
                _context.categories.Remove(category);
                _context.SaveChanges();
            }
        }
        public IEnumerable<category> SearchByName(string name)
        {
            return _context.categories.Where(c => c.name.Contains(name)).ToList();
        }

        public bool Exists(string name)
        {
            return _context.categories.Any(c => c.name == name);
        }
    }
}