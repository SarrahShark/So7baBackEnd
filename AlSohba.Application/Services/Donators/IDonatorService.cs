using AlSohba.Application.Common;
using AlSohba.Application.DTOs.Donators;

namespace AlSohba.Application.Services.Donators
{
    public interface IDonatorService
    {
        Task<BaseResponse<List<DonatorDto>>> GetAllAsync();
        Task<BaseResponse<DonatorDto>> GetByIdAsync(int id);

        Task<BaseResponse<DonatorDto>> CreateAsync(CreateDonatorDto dto);
        Task<BaseResponse<DonatorDto>> UpdateAsync(int id, UpdateDonatorDto dto);
        Task<BaseResponse<object>> DeleteAsync(int id);
    }
}
