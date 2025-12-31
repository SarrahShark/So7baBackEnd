using AlSohba.Application.Common;
using AlSohba.Application.DTOs.Projects;
using AlSohba.Application.Services.Projects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlSohba.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly IProjectService _service;

        public ProjectsController(IProjectService service)
        {
            _service = service;
        }

        [HttpGet]
        public Task<BaseResponse<List<ProjectDto>>> GetAll()
            => _service.GetAllAsync();

        [HttpGet("{id}")]
        public Task<BaseResponse<ProjectDto>> GetById(int id)
            => _service.GetByIdAsync(id);

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public Task<BaseResponse<ProjectDto>> Create(CreateProjectDto dto)
            => _service.CreateAsync(dto);

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public Task<BaseResponse<ProjectDto>> Update(int id, UpdateProjectDto dto)
            => _service.UpdateAsync(id, dto);

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public Task<BaseResponse<object>> Delete(int id)
            => _service.DeleteAsync(id);
    }
}
