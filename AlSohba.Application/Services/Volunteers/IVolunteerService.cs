using AlSohba.Application.Common;
using AlSohba.Application.DTOs.Volunteers;

namespace AlSohba.Application.Services.Volunteers
{
    public interface IVolunteerService
    {
        Task<BaseResponse<List<VolunteerDto>>> GetAllAsync();
        Task<BaseResponse<VolunteerDto>> GetByIdAsync(int id);

        Task<BaseResponse<VolunteerDto>> CreateAsync(CreateVolunteerDto dto);
        Task<BaseResponse<VolunteerDto>> UpdateAsync(int id, UpdateVolunteerDto dto);
        Task<BaseResponse<object>> DeleteAsync(int id);
    }
}
