using Profiles.Application.DTOs;
using Profiles.Application.Abstractions;
using Profiles.Domain.Models;

namespace Profiles.Application.Abstractions;

public interface IDoctorService
{
    Task<Result<DoctorProfile>> CreateDoctorAsync(CreateDoctorDto request);
    Task<Result<PagedResult<DoctorCardDto>>> GetFilteredDoctorsAsync(DoctorFilterDto filter);
    Task<Result<DoctorDetailsDto>> GetDoctorProfileByIdAsync(Guid id);
    Task<Result<DoctorAdminDto>> GetDoctorProfileForAdminAsync(Guid id);
    Task<Result<DoctorAdminDto>> GetOwnDoctorProfileAsync(string accountId, string? verifiedEmail);
    Task<Result> UpdateDoctorAsync(Guid id, UpdateDoctorDto request, string? accountId = null, string? verifiedEmail = null);
    Task<Result<PagedResult<DoctorTableRowDto>>> GetDoctorsForReceptionistAsync(DoctorFilterDto filter);
}
