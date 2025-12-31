using AlSohba.Application.Common;
using AlSohba.Application.DTOs.Projects;
using AlSohba.Application.Exceptions;
using AlSohba.Application.Interfaces;
using AlSohba.Domain.Entities;
using AutoMapper;

namespace AlSohba.Application.Services.Projects
{
    public class ProjectService : IProjectService
    {
        private readonly IBaseRepository<Project> _repo;
        private readonly IMapper _mapper;

        public ProjectService(IBaseRepository<Project> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<BaseResponse<List<ProjectDto>>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return BaseResponse<List<ProjectDto>>.Ok(_mapper.Map<List<ProjectDto>>(list));
        }

        public async Task<BaseResponse<ProjectDto>> GetByIdAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Project not found");

            return BaseResponse<ProjectDto>.Ok(_mapper.Map<ProjectDto>(entity));
        }

        public async Task<BaseResponse<ProjectDto>> CreateAsync(CreateProjectDto dto)
        {
            var entity = _mapper.Map<Project>(dto);

            await _repo.AddAsync(entity);

            return BaseResponse<ProjectDto>.Ok(_mapper.Map<ProjectDto>(entity), "Created");
        }

        public async Task<BaseResponse<ProjectDto>> UpdateAsync(int id, UpdateProjectDto dto)
        {
            var entity = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Project not found");

            _mapper.Map(dto, entity);

            await _repo.UpdateAsync(entity);

            return BaseResponse<ProjectDto>.Ok(_mapper.Map<ProjectDto>(entity), "Updated");
        }

        public async Task<BaseResponse<object>> DeleteAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Project not found");

            await _repo.DeleteAsync(entity);

            return BaseResponse<object>.Ok(null!, "Deleted");
        }
    }
}
