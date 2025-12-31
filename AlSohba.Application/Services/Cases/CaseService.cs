using AlSohba.Application.Common;
using AlSohba.Application.DTOs.Cases;
using AlSohba.Application.Exceptions;
using AlSohba.Application.Interfaces;
using AlSohba.Domain.Entities;
using AutoMapper;

namespace AlSohba.Application.Services.Cases
{
    public class CaseService : ICaseService
    {
        private readonly IBaseRepository<Case> _caseRepo;
        private readonly IBaseRepository<Project> _projectRepo;
        private readonly IBaseRepository<Donator> _donatorRepo;
        private readonly IBaseRepository<CaseDonator> _caseDonatorRepo;
        private readonly IMapper _mapper;

        public CaseService(
            IBaseRepository<Case> caseRepo,
            IBaseRepository<Project> projectRepo,
            IBaseRepository<Donator> donatorRepo,
            IBaseRepository<CaseDonator> caseDonatorRepo,
            IMapper mapper)
        {
            _caseRepo = caseRepo;
            _projectRepo = projectRepo;
            _donatorRepo = donatorRepo;
            _caseDonatorRepo = caseDonatorRepo;
            _mapper = mapper;
        }

        public async Task<BaseResponse<List<CaseDto>>> GetAllAsync()
        {
            var list = await _caseRepo.GetAllWithIncludesAsync(c => c.CaseDonators);
            return BaseResponse<List<CaseDto>>.Ok(_mapper.Map<List<CaseDto>>(list));
        }

        public async Task<BaseResponse<CaseDto>> GetByIdAsync(int id)
        {
            var entity = await _caseRepo.GetByIdWithIncludesAsync(id, c => c.CaseDonators)
                ?? throw new NotFoundException("Case not found");

            return BaseResponse<CaseDto>.Ok(_mapper.Map<CaseDto>(entity));
        }

        public async Task<BaseResponse<CaseDto>> CreateAsync(CreateCaseDto dto)
        {
            // Code must be unique
            if (await _caseRepo.AnyAsync(c => c.Code == dto.Code))
                throw new BadRequestException("Case code already exists");

            // Validate Project if provided
            if (dto.ProjectId.HasValue)
            {
                var project = await _projectRepo.GetByIdAsync(dto.ProjectId.Value);
                if (project == null) throw new NotFoundException("Project not found");
            }

            var entity = _mapper.Map<Case>(dto);
            await _caseRepo.AddAsync(entity);

            // Link donators (many-to-many)
            var ids = (dto.DonatorIds ?? new List<int>()).Distinct().ToList();
            if (ids.Count > 0)
            {
                // Validate all DonatorIds exist
                var validCount = await _donatorRepo.CountAsync(d => ids.Contains(d.Id));
                if (validCount != ids.Count)
                    throw new BadRequestException("One or more DonatorIds are invalid");

                foreach (var did in ids)
                {
                    await _caseDonatorRepo.AddAsync(new CaseDonator
                    {
                        CaseId = entity.Id,
                        DonatorId = did
                    });
                }
            }

            var saved = await _caseRepo.GetByIdWithIncludesAsync(entity.Id, c => c.CaseDonators)
                ?? throw new NotFoundException("Case not found");

            return BaseResponse<CaseDto>.Ok(_mapper.Map<CaseDto>(saved), "Created");
        }

        public async Task<BaseResponse<CaseDto>> UpdateAsync(int id, UpdateCaseDto dto)
        {
            var entity = await _caseRepo.GetByIdWithIncludesAsync(id, c => c.CaseDonators)
                ?? throw new NotFoundException("Case not found");

            // Code unique if changed
            if (!string.Equals(entity.Code, dto.Code, StringComparison.OrdinalIgnoreCase))
            {
                if (await _caseRepo.AnyAsync(c => c.Code == dto.Code))
                    throw new BadRequestException("Case code already exists");
            }

            // Validate Project if provided
            if (dto.ProjectId.HasValue)
            {
                var project = await _projectRepo.GetByIdAsync(dto.ProjectId.Value);
                if (project == null) throw new NotFoundException("Project not found");
            }

            _mapper.Map(dto, entity);
            await _caseRepo.UpdateAsync(entity);

            // Replace donator links
            var newIds = (dto.DonatorIds ?? new List<int>()).Distinct().ToList();

            if (newIds.Count > 0)
            {
                var validCount = await _donatorRepo.CountAsync(d => newIds.Contains(d.Id));
                if (validCount != newIds.Count)
                    throw new BadRequestException("One or more DonatorIds are invalid");
            }

            // delete old links
            var oldLinks = await _caseDonatorRepo.GetAllAsync(x => x.CaseId == id);
            foreach (var link in oldLinks)
                await _caseDonatorRepo.DeleteAsync(link);

            // add new links
            foreach (var did in newIds)
            {
                await _caseDonatorRepo.AddAsync(new CaseDonator
                {
                    CaseId = id,
                    DonatorId = did
                });
            }

            var updated = await _caseRepo.GetByIdWithIncludesAsync(id, c => c.CaseDonators)
                ?? throw new NotFoundException("Case not found");

            return BaseResponse<CaseDto>.Ok(_mapper.Map<CaseDto>(updated), "Updated");
        }

        public async Task<BaseResponse<object>> DeleteAsync(int id)
        {
            var entity = await _caseRepo.GetByIdAsync(id)
                ?? throw new NotFoundException("Case not found");

            // delete links first
            var links = await _caseDonatorRepo.GetAllAsync(x => x.CaseId == id);
            foreach (var link in links)
                await _caseDonatorRepo.DeleteAsync(link);

            await _caseRepo.DeleteAsync(entity);

            return BaseResponse<object>.Ok(null!, "Deleted");
        }

        public async Task<BaseResponse<CaseDto>> AddDonatorAsync(int caseId, int donatorId)
        {
            var c = await _caseRepo.GetByIdWithIncludesAsync(caseId, x => x.CaseDonators)
                ?? throw new NotFoundException("Case not found");

            var d = await _donatorRepo.GetByIdAsync(donatorId);
            if (d == null) throw new NotFoundException("Donator not found");

            if (await _caseDonatorRepo.AnyAsync(x => x.CaseId == caseId && x.DonatorId == donatorId))
                throw new BadRequestException("Donator already linked to this case");

            await _caseDonatorRepo.AddAsync(new CaseDonator { CaseId = caseId, DonatorId = donatorId });

            var updated = await _caseRepo.GetByIdWithIncludesAsync(caseId, x => x.CaseDonators)
                ?? throw new NotFoundException("Case not found");

            return BaseResponse<CaseDto>.Ok(_mapper.Map<CaseDto>(updated), "Linked");
        }

        public async Task<BaseResponse<CaseDto>> RemoveDonatorAsync(int caseId, int donatorId)
        {
            var c = await _caseRepo.GetByIdWithIncludesAsync(caseId, x => x.CaseDonators)
                ?? throw new NotFoundException("Case not found");

            var linkList = await _caseDonatorRepo.GetAllAsync(x => x.CaseId == caseId && x.DonatorId == donatorId);
            var link = linkList.FirstOrDefault() ?? throw new NotFoundException("Link not found");

            await _caseDonatorRepo.DeleteAsync(link);

            var updated = await _caseRepo.GetByIdWithIncludesAsync(caseId, x => x.CaseDonators)
                ?? throw new NotFoundException("Case not found");

            return BaseResponse<CaseDto>.Ok(_mapper.Map<CaseDto>(updated), "Unlinked");
        }
    }
}
