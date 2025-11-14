using CrudApi.Interfaces;
using CrudApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace CrudApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        
        private readonly IItemRepository _repository;

        public ItemsController(IItemRepository repository)
        {
            _repository = repository;
        }

      
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Item>>> GetItems() =>
            Ok(await _repository.GetAllAsync());

       
        [HttpGet("{id}")]
        public async Task<ActionResult<Item>> GetItem(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        
        [HttpPost]
        public async Task<ActionResult<Item>> PostItem(Item item)
        {
            var newItem = await _repository.AddAsync(item);
            
            return CreatedAtAction(nameof(GetItem), new { id = newItem.Id }, newItem);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutItem(int id, Item item)
        {
            if (id != item.Id) return BadRequest();

           
            try
            {
                await _repository.UpdateAsync(item);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (await _repository.GetByIdAsync(id) == null) return NotFound();
                throw;
            }
            return NoContent();
        }

       
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            if (await _repository.DeleteAsync(id)) return NoContent();
            return NotFound();
        }
    }
}
