using BLL.Models;
using BLL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AppLayerApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantController : ControllerBase
    {
        RrestaurantService service;
        public RestaurantController(RrestaurantService service)
        {
            this.service = service;
        }

        [HttpGet("all")]
        public IActionResult GetAll()
        {
            var data = service.Get();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var data = service.Get(id);
            return Ok(data);
        }

        [HttpPost("Create")]
        public IActionResult Create(RestaurantModel r)
        {
            var data = service.Create(r);
            return Ok(data);
        }

        [HttpPut("Update")]
        public IActionResult Update(RestaurantModel r)
        {
            var data = service.Update(r);
            return Ok(data);
        }

        [HttpDelete("delete")]
        public IActionResult Delete(int id)
        {
            var data = service.Delete(id);
            return Ok(data);
        }
    }
}
