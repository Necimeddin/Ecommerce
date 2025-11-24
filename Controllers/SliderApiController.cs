using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Yeni_Porto_Demo.Models;
using Yeni_Porto_Demo.Services;

namespace Yeni_Porto_Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SliderApiController : Controller
    {
        private readonly SliderService _service;

        public SliderApiController(SliderService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _service.GetByIdAsync(id);
            if (data == null) return NotFound();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] Slider slider)
        {
            var created = await _service.CreateAsync(slider);
            return Ok(created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] Slider slider)
        {
            var updated = await _service.UpdateAsync(id, slider);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result) return NotFound();
            return Ok();
        }
    }
}