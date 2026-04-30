using Microsoft.AspNetCore.Mvc;
using TaskApp.Service;
using TaskApp.Model;

namespace GroceryTrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GroceryController : ControllerBase
    {
        private readonly IGroceryService _service;

        public GroceryController(IGroceryService service)
        {
            _service = service;
        }


        


        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var result = await _service.GetByUser(userId);
            return Ok(result);
        }


        [HttpGet("user/{userId}/date/{date}")]
        public async Task<IActionResult> GetByDate(int userId, DateTime date)
        {
            var result = await _service.GetByDate(userId, date);
            return Ok(result);
        }
    }
}