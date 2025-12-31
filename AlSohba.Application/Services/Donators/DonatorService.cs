using AlSohba.Application.Common;
using AlSohba.Application.DTOs.Donators;
using AlSohba.Application.Exceptions;
using AlSohba.Application.Interfaces;
using AlSohba.Domain.Entities;
using AutoMapper;

namespace AlSohba.Application.Services.Donators
{
    public class DonatorService : IDonatorService
    {
        private readonly IBaseRepository<Donator> _repo;
        private readonly IMapper _mapper;

        public DonatorService(IBaseRepository<Donator> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<BaseResponse<List<DonatorDto>>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return BaseResponse<List<DonatorDto>>.Ok(_mapper.Map<List<DonatorDto>>(list));
        }

        public async Task<BaseResponse<DonatorDto>> GetByIdAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Donator not found");

            return BaseResponse<DonatorDto>.Ok(_mapper.Map<DonatorDto>(entity));
        }

        public async Task<BaseResponse<DonatorDto>> CreateAsync(CreateDonatorDto dto)
        {
            var entity = _mapper.Map<Donator>(dto);

            await _repo.AddAsync(entity);

            return BaseResponse<DonatorDto>.Ok(_mapper.Map<DonatorDto>(entity), "Created");
        }

        public async Task<BaseResponse<DonatorDto>> UpdateAsync(int id, UpdateDonatorDto dto)
        {
            var entity = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Donator not found");

            _mapper.Map(dto, entity);

            await _repo.UpdateAsync(entity);

            return BaseResponse<DonatorDto>.Ok(_mapper.Map<DonatorDto>(entity), "Updated");
        }

        public async Task<BaseResponse<object>> DeleteAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id)
                ?? throw new NotFoundException("Donator not found");

            await _repo.DeleteAsync(entity);

            return BaseResponse<object>.Ok(null!, "Deleted");
        }
    }
}
