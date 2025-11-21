using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using task5_vanrise.Models;

namespace task5_vanrise.Controllers
{
    [RoutePrefix("api/phone")]
    public class PhoneController : ApiController
    {
        [HttpGet, Route("")]
        public IHttpActionResult Get()
        {
            var phones = PhoneRepositoryDb.GetAll();
            return Ok(phones);
        }

        public IHttpActionResult Get(int id)
        {
            var phone = PhoneRepositoryDb.GetById(id);
            if (phone == null)
            {
                return NotFound();
            }
            return Ok(phone);
        }
        [HttpPost, Route("add")]
        public IHttpActionResult Post([FromBody] Phone phone)
        {
            if (phone == null || string.IsNullOrWhiteSpace(phone.Number))
            {
                return BadRequest("Invalid phone data provided.");
            }

            try
            {
                var newPhone = PhoneRepositoryDb.Add(phone.Number, phone.DeviceId);
                return Created(Request.RequestUri + "/" + newPhone.Id, newPhone);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return InternalServerError();
            }
        }
        [HttpPut, Route("edit/{id:int}")]
        public IHttpActionResult Put(int id, [FromBody] Phone phone)
        {
            if (phone == null || string.IsNullOrWhiteSpace(phone.Number))
            {
                return BadRequest("Invalid phone data provided.");
            }

            try
            {
                var updatedPhone = PhoneRepositoryDb.Update(id, phone.Number, phone.DeviceId);
                if (updatedPhone == null)
                {
                    return NotFound();
                }
                return Ok(updatedPhone);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return InternalServerError();
            }
        }
        [HttpDelete, Route("delete/{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                bool deleted = PhoneRepositoryDb.Delete(id);
                if (!deleted)
                {
                    return NotFound();
                }
                return StatusCode(HttpStatusCode.OK);
            }
            catch (Exception)
            {
                return InternalServerError();
            }
        }
    }
}