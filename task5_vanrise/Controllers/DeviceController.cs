using System.Collections.Generic;
using System.Web.Http;
using task5_vanrise.Models;

namespace task5_vanrise.Controllers
{
    [RoutePrefix("api/devices")]
    public class DevicesController : ApiController
    {
        [HttpGet, Route("")]
        public IEnumerable<Device> GetAllDevices()
        {
            return DeviceRepositoryDb.GetAll(); // <-- now uses DB
        }

        [HttpGet, Route("filter")]
        public IEnumerable<Device> GetFilteredDevices(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return DeviceRepositoryDb.GetAll();
            return DeviceRepositoryDb.FilterByName(name);
        }

        [HttpPost, Route("add")]
        public IHttpActionResult AddDevice(Device newDevice)
        {
            if (newDevice == null || string.IsNullOrWhiteSpace(newDevice.Name))
                return BadRequest("Invalid device");
            return Ok(DeviceRepositoryDb.Add(newDevice.Name));
        }

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult UpdateDevice(int id, Device updatedDevice)
        {
            if (updatedDevice == null || string.IsNullOrWhiteSpace(updatedDevice.Name))
                return BadRequest("Invalid device");
            return Ok(DeviceRepositoryDb.Update(id, updatedDevice.Name));
        }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult DeleteDevice(int id)
        {
            return DeviceRepositoryDb.Delete(id) ? (IHttpActionResult)Ok()
                                                 : NotFound();
        }
    }
}
