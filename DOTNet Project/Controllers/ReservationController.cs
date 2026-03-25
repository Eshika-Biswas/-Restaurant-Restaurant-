using BLL.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace DOTNet_Project.Controllers
{
    public class ReservationController : ApiController
    {
        [HttpGet]
        [Route("api/reserve")]
        public IHttpActionResult Get()
        {
            return Ok(ReservationService.Get());
        }
        [HttpGet]
        [Route("api/reserve/{id}")]
        public IHttpActionResult Get(int id)
        {
            var data = ReservationService.Get(id);
            if (data == null) return NotFound();
            return Ok(data);
        }
        [HttpPost]
        [Route("api/reserve")]
        public IHttpActionResult Create(Reservation reserve)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = ReservationService.Create(reserve);
            if (result) return Ok("Reservation created successfully");
            return BadRequest("Reservation creation failed");
        }
        [HttpPut]
        [Route("api/reserve")]
        public IHttpActionResult Update(Reservation reserve)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = ReservationService.Update(reserve);
            if (result) return Ok("Reservation updated successfully");
            return BadRequest("Reservation update failed");
        }
        [HttpDelete]
        [Route("api/reserve/{id}")]
        public IHttpActionResult Delete(int id)
        {
            var result = ReservationService.Delete(id);
            if (result) return Ok("Reservation deleted successfully");
            return BadRequest("Reservation delete failed");
        }
    }

}
