using System;
using System.Collections.Generic;
using System.Web.Http;
using task5_vanrise.Models;

namespace task5_vanrise.Controllers
{
    [RoutePrefix("api/clients")]
    public class ClientsController : ApiController
    {
        // === GET ALL ===
        [HttpGet, Route("clients")]
        public IEnumerable<Client> GetAllClients()
        {
            return ClientRepositoryDb.GetAll();
        }

      
        [HttpGet]
        [Route("filter")]   // GET /api/clients/filter?name=...&type=...
        public IEnumerable<Client> FilterClients(string name , int type)
        {
            Console.WriteLine($"API received - Name: '{name}', Type: {type}");

            var result = ClientRepositoryDb.FilterClients(name, type);

            // Print each type in the resulting list
            foreach (var client in result)
            {
                Console.WriteLine($"Client Id: {client.Id}, Name: {client.Name}, Type: {client.Type}");
            }

            return result;
            // name and type are optional
            //return ClientRepositoryDb.FilterClients(name, type);
        }


        // === ADD ===
        [HttpPost, Route("add")]
        public IHttpActionResult AddClient(Client newClient)
        {
            if (newClient == null ||
                string.IsNullOrWhiteSpace(newClient.Name))
            {
                return BadRequest("Invalid client data.");
            }

            // BirthDate can be null if Organization
            var added = ClientRepositoryDb.Add(
                newClient.Name,
                newClient.Type,
                newClient.BirthDate);

            return Ok(added);
        }

        // === UPDATE ===
        [HttpPut, Route("{id:int}")]
        public IHttpActionResult UpdateClient(int id, Client updatedClient)
        {
            if (updatedClient == null ||
                string.IsNullOrWhiteSpace(updatedClient.Name))
            {
                return BadRequest("Invalid client data.");
            }

            var result = ClientRepositoryDb.Update(
                id,
                updatedClient.Name,
                updatedClient.Type,
                updatedClient.BirthDate);

            return Ok(result);
        }

        // === DELETE ===
        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult DeleteClient(int id)
        {
            return ClientRepositoryDb.Delete(id)
                ? (IHttpActionResult)Ok()
                : NotFound();
        }
    }
}
