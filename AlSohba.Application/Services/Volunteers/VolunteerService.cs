using AlSohba.Application.Common;
using AlSohba.Application.DTOs.Volunteers;
using AlSohba.Application.Exceptions;
using AlSohba.Application.Interfaces;
using AlSohba.Domain.Entities;
using AutoMapper;

namespace AlSohba.Application.Services.Volunteers
{
    public class VolunteerService : IVolunteerService
    {
        private readonly IBaseRepository<Volunteer> _repo;
        private readonly IMapper _mapper;

        public VolunteerService(IBaseRepository<Volunteer> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<BaseResponse<List<VolunteerDto>>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            var dto = _mapper.Map<List<VolunteerDto>>(list);
            return BaseResponse<List<VolunteerDto>>.Ok(dto);
        }

        public async Task<BaseResponse<VolunteerDto>> GetByIdAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Volunteer not found");

            return BaseResponse<VolunteerDto>.Ok(_mapper.Map<VolunteerDto>(entity));
        }

        public async Task<BaseResponse<VolunteerDto>> CreateAsync(CreateVolunteerDto dto)
        {
            // هنا لاحقًا هنشغل FluentValidation
            var entity = _mapper.Map<Volunteer>(dto);

            await _repo.AddAsync(entity);

            return BaseResponse<VolunteerDto>.Ok(_mapper.Map<VolunteerDto>(entity), "Created");
        }

        public async Task<BaseResponse<VolunteerDto>> UpdateAsync(int id, UpdateVolunteerDto dto)
        {
            //if (id != dto.Id)
            //    throw new BadRequestException("Id mismatch");

            var entity = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Volunteer not found");

            _mapper.Map(dto, entity);

            await _repo.UpdateAsync(entity);

            return BaseResponse<VolunteerDto>.Ok(_mapper.Map<VolunteerDto>(entity), "Updated");
        }

        public async Task<BaseResponse<object>> DeleteAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Volunteer not found");

            await _repo.DeleteAsync(entity);

            return BaseResponse<object>.Ok(null!, "Deleted");
        }
    }
}
