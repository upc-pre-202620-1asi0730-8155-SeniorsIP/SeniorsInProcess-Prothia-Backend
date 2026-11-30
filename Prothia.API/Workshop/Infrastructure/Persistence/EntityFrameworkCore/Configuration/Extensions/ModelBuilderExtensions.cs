using Microsoft.EntityFrameworkCore;
using Prothia.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.ValueConverters;
using Prothia.API.Workshop.Domain.Model.Aggregates;
using Prothia.API.Workshop.Domain.Model.ValueObjects;

namespace Prothia.API.Workshop.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>
/// Provides extension methods for <see cref="ModelBuilder"/> to configure Entity Framework Core mappings for the workshop bounded context.
/// </summary>

public static class ModelBuilderExtensions
{
    public static void ApplyWorkshopConfiguration(this ModelBuilder builder)
    {
        // Prostheses
        builder.Entity<Prosthesis>().HasKey(p => p.Id);
        builder.Entity<Prosthesis>().Property(p => p.Id)
            .HasConversion(new StronglyTypedIdConverter<ProsthesisId, int>(id => id.Value, value => new ProsthesisId(value)))
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder.Entity<Prosthesis>()
            .Property(p => p.SerialNumber)
            .HasConversion(valueObject => valueObject.Value, value => new SerialNumber(value))
            .HasMaxLength(SerialNumber.MaxLength)
            .IsRequired();
        builder.Entity<Prosthesis>().HasIndex(p => p.SerialNumber).IsUnique();
        builder.Entity<Prosthesis>().Property(p => p.Type).HasMaxLength(Prosthesis.TypeMaxLength).IsRequired();
        builder.Entity<Prosthesis>().Property(p => p.PatientName).HasMaxLength(Prosthesis.PatientNameMaxLength).IsRequired();
        builder.Entity<Prosthesis>().Property(p => p.ClinicName).HasMaxLength(Prosthesis.ClinicNameMaxLength).IsRequired();
        builder.Entity<Prosthesis>().Property(p => p.AccumulatedCycles).IsRequired();
        builder.Entity<Prosthesis>().Property(p => p.CycleLimit).IsRequired();
        builder.Entity<Prosthesis>().Property(p => p.LastService).HasMaxLength(Prosthesis.LastServiceMaxLength).IsRequired();
        builder.Entity<Prosthesis>().Property(p => p.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Entity<Prosthesis>().Property(p => p.BatteryLevel).IsRequired();
        builder.Entity<Prosthesis>().Property(p => p.SensorStatus).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Entity<Prosthesis>().Property(p => p.KLevel).HasConversion<string>().HasMaxLength(10).IsRequired();
        builder.Entity<Prosthesis>().Property(p => p.SocketType).HasMaxLength(Prosthesis.ComponentTypeMaxLength).IsRequired();
        builder.Entity<Prosthesis>().Property(p => p.KneeType).HasMaxLength(Prosthesis.ComponentTypeMaxLength).IsRequired();
        builder.Entity<Prosthesis>().Property(p => p.FootType).HasMaxLength(Prosthesis.ComponentTypeMaxLength).IsRequired();
        builder.Entity<Prosthesis>().Property(p => p.ClinicalProfessionalId).IsRequired(false);
        builder.Entity<Prosthesis>().HasIndex(p => p.ClinicalProfessionalId);

        // MechanicalAlerts
        builder.Entity<MechanicalAlerts>().HasKey(a => a.Id);
        builder.Entity<MechanicalAlerts>().Property(a => a.Id)
            .HasConversion(new StronglyTypedIdConverter<MechanicalAlertId, int>(id => id.Value, value => new MechanicalAlertId(value)))
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder.Entity<MechanicalAlerts>().Property(a => a.ProsthesisId).IsRequired();
        builder.Entity<MechanicalAlerts>()
            .Property(a => a.SerialNumber)
            .HasConversion(valueObject => valueObject.Value, value => new SerialNumber(value))
            .HasMaxLength(SerialNumber.MaxLength)
            .IsRequired();
        builder.Entity<MechanicalAlerts>().Property(a => a.Cycles).IsRequired();
        builder.Entity<MechanicalAlerts>().Property(a => a.CycleLimit).IsRequired();
        builder.Entity<MechanicalAlerts>().Property(a => a.PatientName).HasMaxLength(MechanicalAlerts.PatientNameMaxLength).IsRequired();
        builder.Entity<MechanicalAlerts>().Property(a => a.KLevel).HasConversion<string>().HasMaxLength(10).IsRequired();
        builder.Entity<MechanicalAlerts>().Property(a => a.Component).HasMaxLength(MechanicalAlerts.ComponentMaxLength).IsRequired();
        builder.Entity<MechanicalAlerts>().Property(a => a.Description).HasMaxLength(MechanicalAlerts.DescriptionMaxLength).IsRequired();
        builder.Entity<MechanicalAlerts>().Property(a => a.Severity).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Entity<MechanicalAlerts>().Property(a => a.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Entity<MechanicalAlerts>().Property(a => a.OccurredAt).HasMaxLength(MechanicalAlerts.OccurredAtMaxLength).IsRequired();
        builder.Entity<MechanicalAlerts>().Property(a => a.ClinicalProfessionalId).IsRequired(false);
        builder.Entity<MechanicalAlerts>().HasIndex(a => new { a.ProsthesisId, a.Status });
        builder.Entity<MechanicalAlerts>().HasIndex(a => a.ClinicalProfessionalId);

        // MaintenanceSchedules
        builder.Entity<MaintenanceSchedule>().HasKey(m => m.Id);
        builder.Entity<MaintenanceSchedule>().Property(m => m.Id)
            .HasConversion(new StronglyTypedIdConverter<MaintenanceScheduleId, int>(id => id.Value, value => new MaintenanceScheduleId(value)))
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder.Entity<MaintenanceSchedule>()
            .Property(m => m.SerialNumber)
            .HasConversion(valueObject => valueObject.Value, value => new SerialNumber(value))
            .HasMaxLength(SerialNumber.MaxLength)
            .IsRequired();
        builder.Entity<MaintenanceSchedule>().Property(m => m.PatientName).HasMaxLength(MaintenanceSchedule.PatientNameMaxLength).IsRequired();
        builder.Entity<MaintenanceSchedule>().Property(m => m.ScheduledDate).HasMaxLength(MaintenanceSchedule.ScheduledDateMaxLength).IsRequired();
        builder.Entity<MaintenanceSchedule>().Property(m => m.InterventionType).HasMaxLength(MaintenanceSchedule.InterventionTypeMaxLength).IsRequired();
        builder.Entity<MaintenanceSchedule>().Property(m => m.TechnicianName).HasMaxLength(MaintenanceSchedule.TechnicianNameMaxLength).IsRequired();
        builder.Entity<MaintenanceSchedule>().Property(m => m.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Entity<MaintenanceSchedule>().Property(m => m.Notes).HasMaxLength(MaintenanceSchedule.NotesMaxLength).IsRequired();
        builder.Entity<MaintenanceSchedule>().Property(m => m.ClinicalProfessionalId).IsRequired(false);
        builder.Entity<MaintenanceSchedule>().HasIndex(m => m.ClinicalProfessionalId);
    }
}