using AlSohba.Application.Common;
using AlSohba.Application.DTOs.Cases;
using AlSohba.Application.Services.Cases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlSohba.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CasesController : ControllerBase
    {
        private readonly ICaseService _service;

        public CasesController(ICaseService service)
        {
            _service = service;
        }

        [HttpGet]
        public Task<BaseResponse<List<CaseDto>>> GetAll()
            => _service.GetAllAsync();

        [HttpGet("{id}")]
        public Task<BaseResponse<CaseDto>> GetById(int id)
            => _service.GetByIdAsync(id);

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public Task<BaseResponse<CaseDto>> Create(CreateCaseDto dto)
            => _service.CreateAsync(dto);

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public Task<BaseResponse<CaseDto>> Update(int id, UpdateCaseDto dto)
            => _service.UpdateAsync(id, dto);

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public Task<BaseResponse<object>> Delete(int id)
            => _service.DeleteAsync(id);

        // روابط الدونيتورز
        [Authorize(Roles = "Admin")]
        [HttpPost("{caseId}/donators/{donatorId}")]
        public Task<BaseResponse<CaseDto>> AddDonator(int caseId, int donatorId)
            => _service.AddDonatorAsync(caseId, donatorId);

        [Authorize(Roles = "Admin")]
        [HttpDelete("{caseId}/donators/{donatorId}")]
        public Task<BaseResponse<CaseDto>> RemoveDonator(int caseId, int donatorId)
            => _service.RemoveDonatorAsync(caseId, donatorId);
    }
}
