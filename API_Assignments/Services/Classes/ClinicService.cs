using API_Assignments.DTOs.Clinics;
using API_Assignments.Entities;
using API_Assignments.Repositories.Interfaces;
using API_Assignments.Services.Interfaces;
using AutoMapper;

namespace API_Assignments.Services.Classes
{
    public class ClinicService(IGenericRepository<Clinic, int> clinicRepository,
                               IMapper mapper
        ) : IClinicService
    {
        public async Task<IEnumerable<ClinicDto>> GetAllClinicsAsync(CancellationToken ct = default)
        {
            var clinics = await clinicRepository.GetAllAsync(ct);
            return mapper.Map<IEnumerable<ClinicDto>>(clinics);
        }

        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await clinicRepository.GetByIdAsync(id, ct);
            return mapper.Map<ClinicDto?>(clinic);
        }

        public async Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
        {
            // TODO: Check the name
            var clinic = mapper.Map<Clinic>(dto);
            await clinicRepository.AddAsync(clinic);
            return mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
        {
            var clinic = await clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;

            //TODO: Check the name

            mapper.Map(dto, clinic);
            return await clinicRepository.UpdateAsync(clinic) > 0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;

            return await clinicRepository.DeleteAsync(clinic) > 0;
        }

        public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
        {
            var clinic = await clinicRepository.GetByIdAsync(id, ct);
            if (clinic is null) return false;

            clinic.IsActive = dto.IsActive;
            return await clinicRepository.UpdateAsync(clinic) > 0;
        }
    }
}
