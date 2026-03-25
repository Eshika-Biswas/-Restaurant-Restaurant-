using BLL.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace DOTNet_Project.Controllers
{
    [RoutePrefix("api/user")]
    public class UserController : ApiController
    {
        [HttpGet]
        [Route("")]
        public HttpResponseMessage Get()
        {
            try
            {
                return Request.CreateResponse(HttpStatusCode.OK, User.Get());
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        [HttpGet]
        [Route("{id:int}")]
        public HttpResponseMessage Get(int id)
        {
            try
            {
                var user = UserService.Get(id);
                if (user == null)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "User not found");

                return Request.CreateResponse(HttpStatusCode.OK, user);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        [HttpPost]
        [Route("create")]
        public HttpResponseMessage Create([FromBody] UserService user)
        {
            try
            {
                if (User.Create(user))
                    return Request.CreateResponse(HttpStatusCode.OK, "User created successfully");

                return Request.CreateResponse(HttpStatusCode.BadRequest, "User creation failed");
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPut]
        [Route("update")]
        public HttpResponseMessage Update([FromBody] UserService user)
        {
            try
            {
                if (User.Update(user))
                    return Request.CreateResponse(HttpStatusCode.OK, "User updated successfully");

                return Request.CreateResponse(HttpStatusCode.BadRequest, "User update failed");
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        [HttpDelete]
        [Route("delete/{id:int}")]
        public HttpResponseMessage Delete(int id)
        {
            try
            {
                if (UserService.Delete(id))
                    return Request.CreateResponse(HttpStatusCode.OK, "User deleted successfully");

                return Request.CreateResponse(HttpStatusCode.NotFound, "User not found");
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }
    }
}