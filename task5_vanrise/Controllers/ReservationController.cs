using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using task5_vanrise.Models;

namespace task5_vanrise.Controllers
{
    [RoutePrefix("api/phonenumberreservations")]
    public class ReservationsController : ApiController
    {
        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            using (var repo = new PhoneNumberReservationRepository())
                return Ok(repo.GetAll());
        }

        [HttpGet, Route("active/{clientId:int}")]
        public IHttpActionResult GetActive(int clientId)
        {
            using (var repo = new PhoneNumberReservationRepository())
                return Ok(repo.GetActive(clientId));
        }

        [HttpPost, Route("reserve")]
        public IHttpActionResult Add([FromBody] PhoneNumberReservation res)
        {
            using (var repo = new PhoneNumberReservationRepository())
            {
                repo.Add(res);
                return Ok();
            }
        }

        [HttpPut, Route("unreserve/{id:int}")]
        public IHttpActionResult Unreserve(int id)
        {
            using (var repo = new PhoneNumberReservationRepository())
            {
                repo.Unreserve(id);
                return Ok();
            }
        }
    }
}