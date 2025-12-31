using AlSohba.Application.Common;
using AlSohba.Application.DTOs.Projects;

namespace AlSohba.Application.Services.Projects
{
    public interface IProjectService
    {
        Task<BaseResponse<List<ProjectDto>>> GetAllAsync();
        Task<BaseResponse<ProjectDto>> GetByIdAsync(int id);

        Task<BaseResponse<ProjectDto>> CreateAsync(CreateProjectDto dto);
        Task<BaseResponse<ProjectDto>> UpdateAsync(int id, UpdateProjectDto dto);
        Task<BaseResponse<object>> DeleteAsync(int id);
    }
}
