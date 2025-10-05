using System.Linq;
using System.Web.Http;
using WebRestful_nfw.Models.modelviews;
using WebRestful_nfw.Models.repositories;
using WebRestful_nfw.Models.entities;
namespace WebRestful_nfw.Areas.Api.Controllers
{
    [RoutePrefix("api")]
    public class CategoriesController : ApiController
    {
        private readonly ICategoryRepository _repo  = new CategoryRepository();


        [Route("categories")]
        [HttpGet]
        public IHttpActionResult GetAll([FromUri] string search = null)
        {
            if (!string.IsNullOrEmpty(search))
            {
                var searched = _repo.SearchByName(search)
                                    .Select(c => new CategoryView { Id = c.id, Name = c.name });
                return Ok(searched);
            }
            var categories = _repo.GetAll()
                .Select(c => new CategoryView { Id = c.id, Name = c.name });
            return Ok(categories);
        }
        // GET: api/categories
        [Route("categories/{id:int}")]
        [HttpGet]
        public IHttpActionResult GetById(int id)
        {
            var c = _repo.GetById(id);
            if (c == null)
                return NotFound();
            var categoryView = new CategoryView { Id = c.id, Name = c.name };
            return Ok(categoryView);
        }
        // POST: api/categories
        [Route("categories")]
        [HttpPost]
        public IHttpActionResult Add([FromBody] CategoryView cate)
        {
            if (!ModelState.IsValid || cate == null)
                return BadRequest(ModelState);
            if (_repo.Exists(cate.Name))
                return Conflict();
            var entity = new category { name = cate.Name };
            var newCategory = _repo.Add(entity);
            cate.Id = newCategory.id;
            return CreatedAtRoute("DefaultApi", new { id = cate.Id }, cate); 
        }

        [Route("categories/{id:int}")]
        [HttpPut]
        public IHttpActionResult Update(int id, [FromBody] CategoryView cate)
        {
            if (!ModelState.IsValid || cate == null)
                return BadRequest(ModelState);
            var entity = _repo.GetById(id);
            if (entity == null)
                return NotFound();
            entity.name = cate.Name;
            _repo.Update(entity);
            return Ok();
        }
        [Route("categories/{id:int}")]
        [HttpDelete]
        public IHttpActionResult Delete(int id)
        {
            var entity = _repo.GetById(id);
            if (entity == null)
                return NotFound();
            _repo.Delete(id);
            return Ok();
        }
    }
}