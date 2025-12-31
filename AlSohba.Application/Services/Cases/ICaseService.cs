using AlSohba.Application.Common;
using AlSohba.Application.DTOs.Cases;

namespace AlSohba.Application.Services.Cases
{
    public interface ICaseService
    {
        Task<BaseResponse<List<CaseDto>>> GetAllAsync();
        Task<BaseResponse<CaseDto>> GetByIdAsync(int id);

        Task<BaseResponse<CaseDto>> CreateAsync(CreateCaseDto dto);
        Task<BaseResponse<CaseDto>> UpdateAsync(int id, UpdateCaseDto dto);
        Task<BaseResponse<object>> DeleteAsync(int id);

        Task<BaseResponse<CaseDto>> AddDonatorAsync(int caseId, int donatorId);
        Task<BaseResponse<CaseDto>> RemoveDonatorAsync(int caseId, int donatorId);
    }
}
