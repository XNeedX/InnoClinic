namespace Profiles.Application.DTOs;

public record PatientCatalogItemDto(
    Guid Id,
    string FirstName,
    string LastName,
    string? MiddleName,
    string PhoneNumber
);
