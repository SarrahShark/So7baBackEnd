using AlSohba.Application.Common;
using AlSohba.Application.DTOs.Volunteers;
using AlSohba.Application.Services.Volunteers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlSohba.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class VolunteersController : ControllerBase
    {
        private readonly IVolunteerService _service;

        public VolunteersController(IVolunteerService service)
        {
            _service = service;
        }

        [HttpGet]
        public Task<BaseResponse<List<VolunteerDto>>> GetAll()
            => _service.GetAllAsync();

        [HttpGet("{id}")]
        public Task<BaseResponse<VolunteerDto>> GetById(int id)
            => _service.GetByIdAsync(id);

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public Task<BaseResponse<VolunteerDto>> Create(CreateVolunteerDto dto)
            => _service.CreateAsync(dto);

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public Task<BaseResponse<VolunteerDto>> Update(int id, UpdateVolunteerDto dto)
            => _service.UpdateAsync(id, dto);

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public Task<BaseResponse<object>> Delete(int id)
            => _service.DeleteAsync(id);
    }
}
