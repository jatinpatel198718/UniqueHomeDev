using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UniqueHomes.Application.DTO;
using UniqueHomes.Application.Service;
using UniqueHomes.Domain.Entities;

namespace UniqueHomes.API.Controllers
{
    
    [ApiController]
        [Route("api/[controller]")]
        public class UsersController : ControllerBase
        {
            private readonly IUsersService _service;

            public UsersController(IUsersService service)
            {
                _service = service;
            }
        [Authorize]
        [HttpGet]
            public async Task<IActionResult> Get()
            {
                return Ok(await _service.GetAllAsync());
            }
        [Authorize(Roles = "admin")]
        [HttpGet("{id}")]
            public async Task<IActionResult> Get(int id)
            {
                return Ok(await _service.GetByIdAsync(id));
            }

            [HttpPost]
            public async Task<IActionResult> Post(Users user)
            {
                var result =
                    await _service.AddAsync(user);

                return Ok(result);
            }

            [HttpPut("{id}")]
            public async Task<IActionResult> Put(
                int id,
                Users user)
            {
            user.UpdatedBy = id;
            user.UpdatedOn = DateTime.Now;

            await _service.UpdateAsync(user);

                return NoContent();
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                await _service.DeleteAsync(id);

                return NoContent();
            }
        }
    }

