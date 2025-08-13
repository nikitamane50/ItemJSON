using ItemJson.Repositories;
using ItemJson.Services;
using Microsoft.AspNetCore.Mvc;

namespace ItemJson.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ItemController : ControllerBase
    {
        private readonly ItemRepository _repo;
        private readonly JsonService _jsonService;

        public ItemController(ItemRepository repo, JsonService jsonService)
        {
            _repo = repo;
            _jsonService = jsonService;
        }

        [HttpPost("uploadJson")]
        public IActionResult UploadJson(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File is empty");

            var tempPath = Path.GetTempFileName();
            using (var stream = new FileStream(tempPath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            var items = _jsonService.ReadItemsFromJsonFile(tempPath);
            if (items.Count == 0)
                return BadRequest("Invalid or empty JSON file");

            _repo.InsertItems(items);

            return Ok(new { message = $"{items.Count} items uploaded successfully" });
        }

        [HttpGet]
        public IActionResult GetAllItems()
        {
            var items = _repo.GetAllItems();
            return Ok(items);
        }
    }
}
