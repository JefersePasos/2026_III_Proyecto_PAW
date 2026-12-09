using Microsoft.AspNetCore.Mvc;
using PAW.DataAccess.Repositories;
using PAW.Models.DTO;

namespace PAW.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class InventoryController(IInventoryRepository repository) : ControllerBase
    {
        [HttpGet(Name = "GetInventories")]
        public async Task<IEnumerable<InventoryDTO>> GetAll()
        {
            var items = await repository.ReadAsync() ?? [];
            return items.Select(InventoryDTO.ConvertFrom);
        }

        [HttpGet("{id:int}", Name = "GetInventoryById")]
        public async Task<ActionResult<InventoryDTO>> GetById(int id)
        {
            var item = await repository.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return InventoryDTO.ConvertFrom(item);
        }

        [HttpPost]
        public async Task<ActionResult<bool>> Create([FromBody] InventoryDTO dto)
        {
            var entity = InventoryDTO.ConvertTo(dto);
            entity.DateAdded = DateTime.Now;
            entity.LastUpdated = DateTime.Now;
            var result = await repository.CreateAsync(entity);
            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<bool>> Update(int id, [FromBody] InventoryDTO dto)
        {
            var existing = await repository.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            var entity = InventoryDTO.ConvertTo(dto);
            entity.InventoryId = id;
            entity.LastUpdated = DateTime.Now;
            var result = await repository.UpdateAsync(entity);
            return Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var existing = await repository.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            var result = await repository.DeleteAsync(existing);
            return Ok(result);
        }
    }
}
