using FluentValidation;
using Profiles.Application.DTOs;

namespace Profiles.Application.Validators;

public class UpdateDoctorValidator : AbstractValidator<UpdateDoctorDto>
{
    private static readonly TimeZoneInfo ClinicTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Moscow");

    private static DateTime ClinicToday => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, ClinicTimeZone).Date;

    public UpdateDoctorValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Please, enter the first name")
            .MaximumLength(100);
        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Please, enter the last name")
            .MaximumLength(100);
        RuleFor(x => x.MiddleName).MaximumLength(100);
        RuleFor(x => x.DateOfBirth)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Please, select the date")
            .Must(date => date.Date <= ClinicToday).WithMessage("Date of birth cannot be in the future.");
        RuleFor(x => x.Specialization)
            .NotEmpty().WithMessage("Please, choose the specialisation")
            .MaximumLength(100);
        RuleFor(x => x.OfficeAddress)
            .NotEmpty().WithMessage("Please, choose the office")
            .MaximumLength(250);
        RuleFor(x => x.CareerStartYear)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Please, select the year")
            .GreaterThan(0).WithMessage("Please, select a valid year")
            .Must(year => year <= ClinicToday.Year).WithMessage("Career start year cannot be in the future.");
        RuleFor(x => x.Status)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Please, choose the status")
            .Must(BeStatus).WithMessage("Invalid status.");
    }

    public bool BeStatus(string status)
    {
        var validStatuses = new[] { "At work", "On vacation", "Sick Day", "Sick Leave", "Self-isolation", "Leave without pay", "Inactive" };
        return validStatuses.Contains(status);
    }
}