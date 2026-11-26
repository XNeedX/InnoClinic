using InnoClinic.Contracts.Enums;
using InnoClinic.Contracts.Events.Offices;
using InnoClinic.Contracts.Events.Profiles;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Profiles.Infrastructure.Consumers;

public sealed class OfficeStaffConsumer(ProfilesDbContext db) :
    IConsumer<IOfficeStatusUpdatedEvent>, IConsumer<IOfficeUpdatedEvent>
{
    public Task Consume(ConsumeContext<IOfficeStatusUpdatedEvent> context) =>
        UpdateStaffAsync(context, context.Message.Address, null, context.Message.Status);

    public Task Consume(ConsumeContext<IOfficeUpdatedEvent> context) =>
        UpdateStaffAsync(context, context.Message.Address, context.Message.PreviousAddress, context.Message.Status);

    private async Task UpdateStaffAsync(
        ConsumeContext context, string address, string? previousAddress, OfficeStatus status)
    {
        if (string.IsNullOrWhiteSpace(address))
            return;

        var oldAddress = string.IsNullOrWhiteSpace(previousAddress) ? address : previousAddress;
        var inactive = status == OfficeStatus.Inactive;
        if (!inactive && oldAddress == address)
            return;

        var cancellationToken = context.CancellationToken;
        var doctors = await db.Doctors
            .Where(doctor => doctor.OfficeAddress == oldAddress || doctor.OfficeAddress == address)
            .ToListAsync(cancellationToken);
        var receptionists = await db.Receptionists
            .Where(receptionist => receptionist.OfficeAddress == oldAddress || receptionist.OfficeAddress == address)
            .ToListAsync(cancellationToken);

        foreach (var doctor in doctors)
        {
            doctor.OfficeAddress = address;
            if (inactive)
                doctor.Status = "Inactive";
        }

        foreach (var receptionist in receptionists)
        {
            receptionist.OfficeAddress = address;
            if (inactive)
                receptionist.Status = "Inactive";
        }

        await db.SaveChangesAsync(cancellationToken);

        foreach (var doctor in doctors)
        {
            await context.Publish<IDoctorUpdatedEvent>(new
            {
                doctor.Id,
                doctor.FirstName,
                doctor.LastName,
                doctor.MiddleName,
                doctor.DateOfBirth,
                doctor.Specialization,
                doctor.CareerStartYear,
                doctor.OfficeAddress,
                doctor.Status
            }, cancellationToken);
        }
    }
}
