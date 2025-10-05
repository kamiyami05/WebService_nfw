using System;
using System.Web.Http;
using WebRestful_nfw.Models.modelviews;
using WebRestful_nfw.Models.repositories;

namespace WebRestful_nfw.Areas.Api.Controllers
{
    [RoutePrefix("api")]
    public class ProductsController : ApiController
    {
        private readonly IProductRepository _repo = new ProductRepository();

        // GET: /api/products
        [Route("products")]
        [HttpGet]
        public IHttpActionResult GetAll()
        {
            try
            {
                var products = _repo.GetAll();
                return Ok(products);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // GET: /api/products/5
        [Route("products/{id:int}")]
        [HttpGet]
        public IHttpActionResult GetById(int id)
        {
            try
            {
                var product = _repo.GetById(id);
                if (product == null)
                {
                    return NotFound();
                }
                return Ok(product);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // POST: /api/products
        [Route("products")]
        [HttpPost]
        public IHttpActionResult Create(ProductView model)
        {
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(ModelState);
            }

            try
            {
                _repo.Add(model);
                return Ok();
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // PUT: /api/products/5
        [Route("products/{id:int}")]
        [HttpPut]
        public IHttpActionResult Update(int id, ProductView model)
        {
            if (!ModelState.IsValid || model == null)
            {
                return BadRequest(ModelState);
            }

            try
            {
                model.Id = id;
                _repo.Update(model);
                return Ok();
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        // DELETE: /api/products/5
        [Route("products/{id:int}")]
        [HttpDelete]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                _repo.Delete(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}
