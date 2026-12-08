using Microsoft.AspNetCore.Mvc;
using PAW.DataAccess.Repositories;
using PAW.Models.DTO;

namespace PAW.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserActionController(IUserActionRepository repository) : ControllerBase
    {
        [HttpGet(Name = "GetUserActions")]
        public async Task<IEnumerable<UserActionDTO>> GetAll()
        {
            var items = await repository.ReadAsync() ?? [];
            return items.Select(UserActionDTO.ConvertFrom);
        }

        [HttpGet("{id:int}", Name = "GetUserActionById")]
        public async Task<ActionResult<UserActionDTO>> GetById(int id)
        {
            var item = await repository.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return UserActionDTO.ConvertFrom(item);
        }

        [HttpPost]
        public async Task<ActionResult<bool>> Create([FromBody] UserActionDTO dto)
        {
            var entity = UserActionDTO.ConvertTo(dto);
            var result = await repository.CreateAsync(entity);
            return Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<bool>> Update(int id, [FromBody] UserActionDTO dto)
        {
            var existing = await repository.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            var entity = UserActionDTO.ConvertTo(dto);
            entity.Id = id;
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
