using System;
using System.Web.Http;
using WebRestful_nfw.Models.modelviews;
using WebRestful_nfw.Models.repositories;

namespace WebRestful_nfw.Areas.Api.Controllers
{
    [RoutePrefix("api/users")]
    public class UsersController : ApiController
    {
        private readonly IUserRepository _userRepo = new UserRepository();

        [Route("")]
        public IHttpActionResult GetUsers()
        {
            return Ok(_userRepo.GetAll());
        }

        [Route("{id:int}")]
        [HttpDelete]
        public IHttpActionResult DeleteUser(int id)
        {
            try
            {
                _userRepo.Lock(id); 
                return Ok();
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
        [Route("{id:int}")]
        [HttpPut]
        public IHttpActionResult UpdateUser(int id, UserView model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                model.Id = id;
                _userRepo.Update(model);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}