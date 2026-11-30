using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Prothia.API.Analytics.Domain.Model.Aggregates;
using Prothia.API.Analytics.Domain.Model.Commands;
using Prothia.API.Analytics.Domain.Model.ValueObjects;
using Prothia.API.Billing.Domain.Model.Aggregates;
using Prothia.API.Billing.Domain.Model.Commands;
using Prothia.API.Billing.Domain.Model.ValueObjects;
using Prothia.API.Communication.Domain.Model.Aggregates;
using Prothia.API.Communication.Domain.Model.Commands;
using Prothia.API.Communication.Domain.Model.ValueObjects;
using Prothia.API.Iam.Application.Internal.OutboundServices;
using Prothia.API.Iam.Domain.Model.Aggregates;
using Prothia.API.Iam.Domain.Model.ValueObjects;
using Prothia.API.Monitoring.Domain.Model.Aggregates;
using Prothia.API.Monitoring.Domain.Model.Commands;
using Prothia.API.Monitoring.Domain.Model.ValueObjects;
using Prothia.API.Patients.Domain.Model.Aggregates;
using Prothia.API.Patients.Domain.Model.ValueObjects;
using Prothia.API.Prescriptions.Domain.Model.Aggregates;
using Prothia.API.Prescriptions.Domain.Model.Commands;
using Prothia.API.Prescriptions.Domain.Model.ValueObjects;
using Prothia.API.Workshop.Domain.Model.Aggregates;
using Prothia.API.Workshop.Domain.Model.Commands;
using Prothia.API.Workshop.Domain.Model.ValueObjects;

using AnalyticsPatientId = Prothia.API.Analytics.Domain.Model.ValueObjects.PatientId;
using CommunicationPatientId = Prothia.API.Communication.Domain.Model.ValueObjects.PatientId;
using MonitoringPatientId = Prothia.API.Monitoring.Domain.Model.ValueObjects.PatientId;
using PrescriptionPatientId = Prothia.API.Prescriptions.Domain.Model.ValueObjects.PatientId;

namespace Prothia.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

/// <summary>
///     Idempotently populates a cohesive 3-month clinical, workshop, billing, analytics, and IAM dataset
///     across all clinic patients so newly migrated and existing databases exhibit longitudinal activity.
/// </summary>
public static class ThreeMonthDemoSeeder
{
    private const string ClinicDisplayName = "Rehab Lima Sur";
    private const string ClinicReportName = "CENTRO DE REHABILITACIÓN FÍSICA LIMA SUR";
    private const string ClinicReportUnit = "Unidad de Biomecánica y Rehabilitación Protésica • RUC 20608945123";
    private const string TherapistDisplayName = "Lic. Diego Salazar";
    private const string TherapistFullTitle = "Lic. Diego Salazar Mendoza";
    private const string TherapistRoleTitle = "Tecnólogo Médico - Fisioterapeuta";
    private const string TherapistRegistryCode = "CTMP 14820";
    private const string TechnicianDisplayName = "Ing. Roberto Valdivia";
    private const string AlliedWorkshopName = "Ortopedia Avanzada S.A.C. (Ing. Roberto Valdivia)";
    private const string DefaultPatientPassword = "ProthiaPatient2026!";

    private sealed record BaselineProfile(int Adherence, int Symmetry, EPatientStatus Status);

    private sealed record PatientSnapshot(
        int Id,
        string FullName,
        string Dni,
        int Age,
        EAmputationLevel Amputation,
        EKLevel KLevel,
        string ProsthesisCode,
        int Adherence,
        int Symmetry,
        EPatientStatus Status);

    /// <summary>
    ///     Applies any missing 3-month demo population records for the primary clinic owner in an idempotent pass.
    /// </summary>
    public static void Seed(AppDbContext context, IHashingService hashingService, ILogger logger)
    {
        var demoClinician = context.Set<User>().FirstOrDefault(u => u.NormalizedUsername == "lic.salazar")
                            ?? context.Set<User>().FirstOrDefault(u => u.Role == ERole.ClinicalProfessional);
        if (demoClinician is null) return;

        var clinicianId = demoClinician.Id.Value;
        var anchorDate = new DateTimeOffset(DateTime.UtcNow.Date, TimeSpan.Zero);

        var snapshots = EnsurePatientBaselines(context, clinicianId);
        if (snapshots.Count == 0) return;

        EnsurePatientUserAccounts(context, hashingService, clinicianId, snapshots);
        EnsureThresholdProfiles(context, snapshots);
        EnsurePrescriptions(context, snapshots);
        EnsureThreeMonthGaitSessions(context, snapshots, anchorDate);
        EnsureThreeMonthClinicalAlerts(context, snapshots, anchorDate);
        EnsureWorkshopRecords(context, clinicianId, snapshots, anchorDate);
        EnsureCommunicationRecords(context, clinicianId, snapshots, anchorDate);
        EnsureThreeMonthReports(context, snapshots, anchorDate);
        EnsureThreeMonthInvoices(context, clinicianId, anchorDate);

        logger.LogInformation(
            "Verified 3-month longitudinal dataset for {PatientCount} patients under clinician {ClinicianId}.",
            snapshots.Count,
            clinicianId);
    }

    private static List<PatientSnapshot> EnsurePatientBaselines(AppDbContext context, int clinicianId)
    {
        var patients = context.Set<Patient>()
            .Where(p => p.ClinicalProfessionalId == clinicianId)
            .OrderBy(p => p.Id)
            .ToList();

        if (patients.Count == 0) return [];

        BaselineProfile[] fallbackProfiles =
        [
            new(79, 86, EPatientStatus.Alert),
            new(87, 91, EPatientStatus.Stable),
            new(93, 94, EPatientStatus.Stable),
            new(84, 89, EPatientStatus.Stable),
            new(86, 90, EPatientStatus.Stable)
        ];

        var snapshots = new List<PatientSnapshot>(patients.Count);
        for (var i = 0; i < patients.Count; i++)
        {
            var p = patients[i];
            var adherence = p.Adherence;
            var symmetry = p.Symmetry;
            var status = p.Status;

            if (adherence == 0 && symmetry == 0)
            {
                var profile = fallbackProfiles[i % fallbackProfiles.Length];
                adherence = profile.Adherence;
                symmetry = profile.Symmetry;
                status = profile.Status;

                context.Database.ExecuteSqlRaw(
                    "UPDATE patients SET adherence = {0}, symmetry = {1}, status = {2} WHERE id = {3} AND adherence = 0 AND symmetry = 0",
                    adherence,
                    symmetry,
                    status.ToString(),
                    p.Id);
            }

            snapshots.Add(new PatientSnapshot(
                p.Id,
                p.FullName.Value,
                p.Dni.Value,
                p.Age,
                p.EAmputation,
                p.EkLevel,
                p.ProsthesisCode?.Value ?? $"PR-2026-TT-{100 + p.Id:D3}",
                adherence,
                symmetry,
                status));
        }

        return snapshots;
    }

    private static void EnsurePatientUserAccounts(
        AppDbContext context,
        IHashingService hashingService,
        int clinicianId,
        List<PatientSnapshot> snapshots)
    {
        var existingUsers = context.Set<User>().ToList();
        var linkedPatientIds = existingUsers
            .Where(u => u.PatientId.HasValue)
            .Select(u => u.PatientId!.Value)
            .ToHashSet();

        var usedUsernames = existingUsers
            .Select(u => u.NormalizedUsername)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var usedEmails = existingUsers
            .Select(u => u.Email)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var added = 0;
        foreach (var patient in snapshots)
        {
            if (linkedPatientIds.Contains(patient.Id)) continue;

            var baseHandle = BuildAsciiHandle(patient.FullName, $"paciente{patient.Id}");
            var username = baseHandle;
            var email = $"{baseHandle}@prothia.pe";

            var suffix = 2;
            while (usedUsernames.Contains(username) || usedEmails.Contains(email))
            {
                username = $"{baseHandle}{suffix}";
                email = $"{baseHandle}{suffix}@prothia.pe";
                suffix++;
            }

            usedUsernames.Add(username);
            usedEmails.Add(email);

            var user = new User(
                username,
                patient.FullName,
                email,
                hashingService.HashPassword(DefaultPatientPassword),
                ERole.Patient,
                patient.Id,
                clinicianId);

            context.Set<User>().Add(user);
            added++;
        }

        if (added > 0) context.SaveChanges();
    }

    private static void EnsureThresholdProfiles(AppDbContext context, List<PatientSnapshot> snapshots)
    {
        var existingPatientIds = context.Set<ThresholdProfile>()
            .Select(t => t.PatientId)
            .ToList()
            .Select(id => id.Value)
            .ToHashSet();

        var added = 0;
        foreach (var patient in snapshots)
        {
            if (existingPatientIds.Contains(patient.Id)) continue;

            var (pelvicTilt, asymmetry, cadence, impactPeak) = patient.KLevel switch
            {
                EKLevel.K4 => (14, 15, 98, 1.5),
                EKLevel.K3 => (16, 15, 92, 1.3),
                _ => (12, 14, 78, 1.2)
            };

            context.Set<ThresholdProfile>().Add(new ThresholdProfile(
                new CreateThresholdProfileCommand(
                    new MonitoringPatientId(patient.Id),
                    pelvicTilt,
                    asymmetry,
                    cadence,
                    impactPeak)));
            added++;
        }

        if (added > 0) context.SaveChanges();
    }

    private static void EnsurePrescriptions(AppDbContext context, List<PatientSnapshot> snapshots)
    {
        var exercises = context.Set<Exercise>()
            .OrderBy(e => e.Id)
            .ToList();
        if (exercises.Count == 0) return;

        var existingPatientIds = context.Set<Prescription>()
            .Select(p => p.PatientId)
            .ToList()
            .Select(id => id.Value)
            .ToHashSet();

        var added = 0;
        foreach (var patient in snapshots)
        {
            if (existingPatientIds.Contains(patient.Id)) continue;

            var (phaseNumber, phaseName, weeks, freq) = patient.KLevel switch
            {
                EKLevel.K4 => (3, "Potencia y Retorno", 8, 5),
                EKLevel.K3 => (2, "Ajuste", 6, 5),
                _ => (1, "Adaptación Inicial", 8, 4)
            };

            var items = exercises
                .Take(Math.Min(3, exercises.Count))
                .Select((ex, idx) => new PrescribedExerciseItem(
                    ex.Id.Value,
                    ex.Name.Value,
                    3,
                    10 + idx * 2,
                    45 + idx * 15))
                .ToList();

            context.Set<Prescription>().Add(new Prescription(
                new CreatePrescriptionCommand(
                    new PrescriptionPatientId(patient.Id),
                    phaseNumber,
                    new PhaseName(phaseName),
                    weeks,
                    freq,
                    items)));
            added++;
        }

        if (added > 0) context.SaveChanges();
    }

    private static void EnsureThreeMonthGaitSessions(
        AppDbContext context,
        List<PatientSnapshot> snapshots,
        DateTimeOffset anchorDate)
    {
        var existingSessions = context.Set<GaitSession>()
            .Select(s => new { s.PatientId, s.RecordedAt })
            .ToList();

        var countByPatient = existingSessions
            .GroupBy(s => s.PatientId.Value)
            .ToDictionary(g => g.Key, g => g.Count());

        var existingDateKeys = existingSessions
            .Select(s => (s.PatientId.Value, s.RecordedAt.Date))
            .ToHashSet();

        // 12 weekly checkpoints spanning 3 full months (~90 days ending yesterday).
        int[] dayOffsets = [-86, -79, -71, -63, -55, -47, -39, -32, -24, -17, -9, -2];

        var added = 0;
        foreach (var patient in snapshots)
        {
            if (countByPatient.GetValueOrDefault(patient.Id) >= 10) continue;

            var baseCadence = patient.KLevel switch
            {
                EKLevel.K4 => 92,
                EKLevel.K3 => 86,
                _ => 76
            };

            for (var step = 0; step < dayOffsets.Length; step++)
            {
                var recordedAt = anchorDate.AddDays(dayOffsets[step]).AddHours(9 + (patient.Id + step) % 8);
                if (existingDateKeys.Contains((patient.Id, recordedAt.Date))) continue;

                // Simulate realistic 3-month progression from initial adaptation toward current symmetry.
                var progressRatio = (double)step / (dayOffsets.Length - 1);
                var startSymmetry = Math.Max(68, patient.Symmetry - 12);
                var symmetry = Math.Clamp(
                    (int)Math.Round(startSymmetry + (patient.Symmetry - startSymmetry) * progressRatio),
                    65,
                    99);

                var cadence = baseCadence + step;
                var duration = 18 + (step % 4) * 4 + (patient.KLevel == EKLevel.K4 ? 4 : 0);
                var steps = duration * cadence;
                var alertsCount = symmetry < 84 ? 2 : (symmetry < 89 ? 1 : 0);
                var impactNewtons = Math.Max(560, 820 - step * 16 - (patient.Status == EPatientStatus.Stable ? 30 : 0));

                context.Set<GaitSession>().Add(new GaitSession(
                    new RecordGaitSessionCommand(
                        new MonitoringPatientId(patient.Id),
                        recordedAt,
                        duration,
                        steps,
                        cadence,
                        symmetry,
                        alertsCount,
                        impactNewtons)));
                existingDateKeys.Add((patient.Id, recordedAt.Date));
                added++;
            }
        }

        if (added > 0) context.SaveChanges();
    }

    private static void EnsureThreeMonthClinicalAlerts(
        AppDbContext context,
        List<PatientSnapshot> snapshots,
        DateTimeOffset anchorDate)
    {
        var existingAlerts = context.Set<Alert>()
            .Select(a => new { a.PatientId, a.OccurredAt })
            .ToList();

        var countByPatient = existingAlerts
            .GroupBy(a => a.PatientId.Value)
            .ToDictionary(g => g.Key, g => g.Count());

        var existingKeys = existingAlerts
            .Select(a => (a.PatientId.Value, a.OccurredAt.Date))
            .ToHashSet();

        (string Deviation, string Recorded, string Threshold, EAlertSeverity Severity)[] catalog =
        [
            ("Inclinación Pélvica Lateral", "+15°", ">12°", EAlertSeverity.Warning),
            ("Asimetría Bilateral Brusca", "19%", ">15%", EAlertSeverity.Warning),
            ("Pico de Carga en Talón", "1,080 N", ">950 N", EAlertSeverity.Critical),
            ("Cadencia Irregular en Subida", "74 ppm", ">80 ppm", EAlertSeverity.Warning)
        ];

        var added = 0;
        foreach (var patient in snapshots)
        {
            if (countByPatient.GetValueOrDefault(patient.Id) >= 2) continue;

            // Month 1 resolved alert
            var m1At = anchorDate.AddDays(-74 + patient.Id % 5).AddHours(10);
            if (!existingKeys.Contains((patient.Id, m1At.Date)))
            {
                var item = catalog[patient.Id % catalog.Length];
                var alert = new Alert(
                    new CreateAlertCommand(
                        new MonitoringPatientId(patient.Id),
                        new DeviationType(item.Deviation),
                        new ReadingText(item.Recorded),
                        new ReadingText(item.Threshold),
                        item.Severity,
                        m1At),
                    patient.FullName);
                alert.Resolve(m1At.AddHours(6));
                context.Set<Alert>().Add(alert);
                existingKeys.Add((patient.Id, m1At.Date));
                added++;
            }

            // Month 2 resolved alert
            var m2At = anchorDate.AddDays(-38 + patient.Id % 4).AddHours(16);
            if (!existingKeys.Contains((patient.Id, m2At.Date)))
            {
                var item = catalog[(patient.Id + 1) % catalog.Length];
                var alert = new Alert(
                    new CreateAlertCommand(
                        new MonitoringPatientId(patient.Id),
                        new DeviationType(item.Deviation),
                        new ReadingText(item.Recorded),
                        new ReadingText(item.Threshold),
                        EAlertSeverity.Warning,
                        m2At),
                    patient.FullName);
                alert.Resolve(m2At.AddHours(12));
                context.Set<Alert>().Add(alert);
                existingKeys.Add((patient.Id, m2At.Date));
                added++;
            }

            // Month 3 active pending alert for non-stable patients lacking a recent alert
            if (patient.Status != EPatientStatus.Stable)
            {
                var m3At = anchorDate.AddDays(-3 - patient.Id % 3).AddHours(11);
                if (!existingKeys.Contains((patient.Id, m3At.Date)))
                {
                    var severity = patient.Status == EPatientStatus.Critical
                        ? EAlertSeverity.Critical
                        : EAlertSeverity.Warning;
                    var item = catalog[(patient.Id + 2) % catalog.Length];
                    context.Set<Alert>().Add(new Alert(
                        new CreateAlertCommand(
                            new MonitoringPatientId(patient.Id),
                            new DeviationType(item.Deviation),
                            new ReadingText(item.Recorded),
                            new ReadingText(item.Threshold),
                            severity,
                            m3At),
                        patient.FullName));
                    existingKeys.Add((patient.Id, m3At.Date));
                    added++;
                }
            }
        }

        if (added > 0) context.SaveChanges();
    }

    private static void EnsureWorkshopRecords(
        AppDbContext context,
        int clinicianId,
        List<PatientSnapshot> snapshots,
        DateTimeOffset anchorDate)
    {
        var existingProstheses = context.Set<Prosthesis>().ToList();
        var existingSerials = existingProstheses
            .Select(p => p.SerialNumber.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var newProstheses = new List<Prosthesis>();
        foreach (var patient in snapshots)
        {
            if (string.IsNullOrWhiteSpace(patient.ProsthesisCode)) continue;
            var normalizedSerial = patient.ProsthesisCode.Trim().ToUpperInvariant();
            if (existingSerials.Contains(normalizedSerial)) continue;

            var isBilateral = patient.Amputation is EAmputationLevel.TranstibialBilateral or EAmputationLevel.TransfemoralBilateral;
            var isTransfemoral = patient.Amputation is EAmputationLevel.TransfemoralLeft
                                 or EAmputationLevel.TransfemoralRight
                                 or EAmputationLevel.TransfemoralBilateral;

            var type = isTransfemoral
                ? "Transfemoral Hidráulica"
                : (isBilateral ? "Transtibial Bilateral Carbono" : "Transtibial Carbono");
            var knee = isTransfemoral ? "Rodilla Monocéntrica Hidráulica 3R80" : "N/A (Transtibial)";
            var kLevel = Enum.TryParse<WorkshopKLevel>(patient.KLevel.ToString(), out var parsedK)
                ? parsedK
                : WorkshopKLevel.K2;
            var cycles = 185000 + patient.Id * 38000;
            var status = patient.Status == EPatientStatus.Alert ? ProsthesisStatus.Warning : ProsthesisStatus.Optimal;
            var lastServiceDate = anchorDate.AddDays(-35 + patient.Id % 10).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

            var prosthesis = new Prosthesis(
                new CreateProsthesisCommand(
                    new SerialNumber(normalizedSerial),
                    type,
                    patient.FullName,
                    ClinicDisplayName,
                    cycles,
                    800000,
                    $"{lastServiceDate} (Calibración)",
                    status,
                    82 + (patient.Id * 3) % 17,
                    SensorStatus.Online,
                    kLevel,
                    "Fibra de Carbono Termoformada con liner de silicona",
                    knee,
                    "Pie Dinámico de Carbono",
                    clinicianId));

            context.Set<Prosthesis>().Add(prosthesis);
            newProstheses.Add(prosthesis);
            existingSerials.Add(normalizedSerial);
        }

        if (newProstheses.Count > 0) context.SaveChanges();

        var existingMaintenances = context.Set<MaintenanceSchedule>()
            .Select(m => new { m.SerialNumber, m.ScheduledDate })
            .ToList()
            .Select(m => (m.SerialNumber.Value, m.ScheduledDate))
            .ToHashSet();

        var addedMaintenances = 0;
        var activeProstheses = context.Set<Prosthesis>()
            .Where(p => p.ClinicalProfessionalId == clinicianId && p.Status != ProsthesisStatus.Storage)
            .OrderBy(p => p.Id)
            .ToList();

        foreach (var prosthesis in activeProstheses)
        {
            if (string.IsNullOrWhiteSpace(prosthesis.PatientName) ||
                prosthesis.PatientName.Equals("wdwdwd", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var completedDate = anchorDate.AddDays(-58 + prosthesis.Id.Value % 12)
                .ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            if (!existingMaintenances.Contains((prosthesis.SerialNumber.Value, completedDate)))
            {
                var done = new MaintenanceSchedule(
                    new CreateMaintenanceScheduleCommand(
                        prosthesis.SerialNumber,
                        prosthesis.PatientName,
                        completedDate,
                        "Calibración telemétrica IMU y torque de adaptadores",
                        TechnicianDisplayName,
                        MaintenanceStatus.Completed,
                        "Control trimestral completado sin holguras mecánicas.",
                        clinicianId));
                context.Set<MaintenanceSchedule>().Add(done);
                existingMaintenances.Add((prosthesis.SerialNumber.Value, completedDate));
                addedMaintenances++;
            }

            var upcomingDate = anchorDate.AddDays(12 + prosthesis.Id.Value % 15)
                .ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            if (!existingMaintenances.Contains((prosthesis.SerialNumber.Value, upcomingDate)))
            {
                context.Set<MaintenanceSchedule>().Add(new MaintenanceSchedule(
                    new CreateMaintenanceScheduleCommand(
                        prosthesis.SerialNumber,
                        prosthesis.PatientName,
                        upcomingDate,
                        "Inspección preventiva de encaje y celda de carga",
                        TechnicianDisplayName,
                        MaintenanceStatus.Scheduled,
                        "Seguimiento trimestral programado.",
                        clinicianId)));
                existingMaintenances.Add((prosthesis.SerialNumber.Value, upcomingDate));
                addedMaintenances++;
            }
        }

        if (addedMaintenances > 0) context.SaveChanges();

        var existingAlertComponents = context.Set<MechanicalAlerts>()
            .Select(a => new { a.SerialNumber, a.Component })
            .ToList()
            .Select(a => (a.SerialNumber.Value, a.Component))
            .ToHashSet();

        var addedMechAlerts = 0;
        foreach (var prosthesis in newProstheses.Take(3))
        {
            const string component = "Sensor IMU y válvula de suspensión";
            if (existingAlertComponents.Contains((prosthesis.SerialNumber.Value, component))) continue;

            var mechAlert = new MechanicalAlerts(
                new CreateMechanicalAlertCommand(
                    prosthesis.Id.Value,
                    prosthesis.SerialNumber,
                    prosthesis.AccumulatedCycles,
                    prosthesis.CycleLimit,
                    prosthesis.PatientName,
                    prosthesis.KLevel,
                    component,
                    "Desviación menor detectada durante el control del segundo mes; calibración aplicada en taller.",
                    MechanicalAlertSeverity.Warning,
                    anchorDate.AddDays(-36).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture),
                    clinicianId));
            mechAlert.Resolve();
            context.Set<MechanicalAlerts>().Add(mechAlert);
            existingAlertComponents.Add((prosthesis.SerialNumber.Value, component));
            addedMechAlerts++;
        }

        if (addedMechAlerts > 0) context.SaveChanges();
    }

    private static void EnsureCommunicationRecords(
        AppDbContext context,
        int clinicianId,
        List<PatientSnapshot> snapshots,
        DateTimeOffset anchorDate)
    {
        var msgCountsByPatient = context.Set<ClinicalMessage>()
            .Where(m => m.PatientId.HasValue)
            .Select(m => m.PatientId!.Value)
            .ToList()
            .GroupBy(id => id)
            .ToDictionary(g => g.Key, g => g.Count());

        var addedMessages = 0;
        foreach (var patient in snapshots)
        {
            if (msgCountsByPatient.GetValueOrDefault(patient.Id) >= 2) continue;

            var firstName = patient.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? patient.FullName;
            var m1Ts = anchorDate.AddDays(-78).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            var m2Ts = anchorDate.AddDays(-42).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            var m3Ts = anchorDate.AddDays(-4).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

            context.Set<ClinicalMessage>().AddRange(
                new ClinicalMessage(new CreateClinicalMessageCommand(
                    MessageSender.User,
                    patient.FullName,
                    "Paciente",
                    new MessageText($"Hola {TherapistDisplayName}, iniciando mi plan trimestral con la prótesis {patient.ProsthesisCode}. La marcha matutina se siente estable."),
                    m1Ts,
                    false,
                    MessageDeliveryStatus.Delivered,
                    patient.Id,
                    clinicianId)),
                new ClinicalMessage(new CreateClinicalMessageCommand(
                    MessageSender.Therapist,
                    TherapistDisplayName,
                    "Fisioterapeuta",
                    new MessageText($"Excelente {firstName}. Revisé tu progreso del segundo mes y ajustamos tu rutina para reforzar simetría de apoyo y control de cadera."),
                    m2Ts,
                    false,
                    MessageDeliveryStatus.Read,
                    patient.Id,
                    clinicianId)),
                new ClinicalMessage(new CreateClinicalMessageCommand(
                    MessageSender.System,
                    "Sistema Prothia",
                    "Sistema",
                    new MessageText($"Resumen trimestral registrado: adherencia {patient.Adherence}% y simetría bilateral {patient.Symmetry}%."),
                    m3Ts,
                    true,
                    MessageDeliveryStatus.Delivered,
                    patient.Id,
                    clinicianId)));
            addedMessages += 3;
        }

        if (addedMessages > 0) context.SaveChanges();

        var transmissionPatientIds = context.Set<ClinicalTransmission>()
            .Select(t => t.PatientId)
            .ToList()
            .Select(id => id.Value)
            .ToHashSet();

        var addedTransmissions = 0;
        foreach (var patient in snapshots)
        {
            if (transmissionPatientIds.Contains(patient.Id)) continue;

            var txDate = anchorDate.AddDays(-20 + patient.Id % 14).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            context.Set<ClinicalTransmission>().Add(new ClinicalTransmission(
                new CreateClinicalTransmissionCommand(
                    new CommunicationPatientId(patient.Id),
                    patient.Dni,
                    new WorkshopName(AlliedWorkshopName),
                    ["symmetry", "impact_alerts", "clinical_notes"],
                    $"Control trimestral de {patient.FullName} ({patient.KLevel}, prótesis {patient.ProsthesisCode}): simetría promedio de {patient.Symmetry}% y adherencia {patient.Adherence}%.",
                    "Expediente biomecánico trimestral compartido con taller ortopédico.",
                    txDate),
                patient.FullName));
            addedTransmissions++;
        }

        if (addedTransmissions > 0) context.SaveChanges();
    }

    private static void EnsureThreeMonthReports(
        AppDbContext context,
        List<PatientSnapshot> snapshots,
        DateTimeOffset anchorDate)
    {
        var existingReports = context.Set<ClinicalReport>()
            .Select(r => new { r.ReportCode, r.PatientId })
            .ToList();

        var existingCodes = existingReports
            .Select(r => r.ReportCode.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var m2IssueDate = anchorDate.AddDays(-35).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        var m2Period = $"Mes 2 ({anchorDate.AddDays(-65).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)} - {m2IssueDate})";
        var periodStart = anchorDate.AddMonths(-3).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        var periodEnd = anchorDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        var evaluationPeriod = $"Último Trimestre ({periodStart} - {periodEnd})";
        var issueDate = anchorDate.AddDays(-1).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

        var addedM2 = 0;
        foreach (var patient in snapshots)
        {
            // Seed an earlier Month-2 report before Q3 so OrderByDescending(Id) keeps Q3 as primary while preserving history.
            var m2Code = $"EXP-CLIN-2026-M2-{patient.Id:D3}";
            if (existingCodes.Contains(m2Code)) continue;

            var m2Adherence = Math.Max(65, patient.Adherence - 7);
            var m2Symmetry = Math.Max(74, patient.Symmetry - 5);
            context.Set<ClinicalReport>().Add(BuildReport(
                patient,
                m2Code,
                m2IssueDate,
                m2Period,
                m2Adherence,
                m2Symmetry,
                isWarning: true,
                summary: $"Control intermedio del Mes 2 para {patient.FullName}: progresión de adherencia ({m2Adherence}%) y ajuste de simetría bilateral ({m2Symmetry}%).",
                recommendation: "Continuar transición progresiva de carga y monitoreo semanal de cadencia."));
            existingCodes.Add(m2Code);
            addedM2++;
        }

        if (addedM2 > 0) context.SaveChanges();

        var addedQ3 = 0;
        foreach (var patient in snapshots)
        {
            var q3Code = $"EXP-CLIN-2026-Q3-{patient.Id:D3}";
            if (existingCodes.Contains(q3Code)) continue;

            var isAlertOrCritical = patient.Status != EPatientStatus.Stable;
            context.Set<ClinicalReport>().Add(BuildReport(
                patient,
                q3Code,
                issueDate,
                evaluationPeriod,
                patient.Adherence,
                patient.Symmetry,
                isWarning: isAlertOrCritical,
                summary: $"Evaluación consolidada de 3 meses para {patient.FullName}. Completó sesiones domiciliarias con {patient.Adherence}% de adherencia y alcanzó {patient.Symmetry}% de simetría bilateral con prótesis {patient.ProsthesisCode}.",
                recommendation: isAlertOrCritical
                    ? "Reforzar fase de estabilidad lateral y coordinar calibración preventiva de encaje con el taller ortopédico."
                    : "Mantener programa domiciliario progresivo y programar control biomecánico preventivo a los 60 días."));
            existingCodes.Add(q3Code);
            addedQ3++;
        }

        if (addedQ3 > 0) context.SaveChanges();
    }

    private static ClinicalReport BuildReport(
        PatientSnapshot patient,
        string reportCode,
        string issueDate,
        string evaluationPeriod,
        int adherence,
        int symmetry,
        bool isWarning,
        string summary,
        string recommendation)
    {
        var diagnosis = FormatDiagnosis(patient.Amputation, patient.KLevel);
        var cadence = patient.KLevel switch
        {
            EKLevel.K4 => 104,
            EKLevel.K3 => 96,
            _ => 86
        };

        return new ClinicalReport(
            new GenerateClinicalReportCommand(
                new ReportCode(reportCode),
                issueDate,
                ClinicReportName,
                ClinicReportUnit,
                new AnalyticsPatientId(patient.Id),
                patient.FullName,
                patient.Dni,
                patient.Age,
                diagnosis,
                patient.ProsthesisCode,
                evaluationPeriod,
                summary,
                recommendation,
                TherapistFullTitle,
                TherapistRoleTitle,
                new TherapistRegistry(TherapistRegistryCode),
                [
                    new ReportIndicatorItem("Cadencia Media de Paso", $"{cadence} pasos/min", "90 - 105 pasos/min",
                        cadence >= 90 ? "Normal / Fluido" : "En progresión",
                        cadence >= 90 ? IndicatorStatus.Normal : IndicatorStatus.Warning),
                    new ReportIndicatorItem("Simetría Bilateral de Carga", $"{symmetry}.0%", "> 90.0%",
                        symmetry >= 90 ? "Excelente equilibrio" : "Requiere ajuste progresivo",
                        symmetry >= 90 ? IndicatorStatus.Normal : IndicatorStatus.Warning),
                    new ReportIndicatorItem("Ángulo de Flexión de Rodilla", $"{52 + (patient.Id % 8)}°", "55° - 65°",
                        "Rango funcional controlado", IndicatorStatus.Normal),
                    new ReportIndicatorItem("Inclinación Lateral de Tronco",
                        isWarning ? "14° (Máx. en fatiga)" : "10°",
                        "< 12°",
                        isWarning ? "En observación" : "Estable / Controlado",
                        isWarning ? IndicatorStatus.Warning : IndicatorStatus.Normal)
                ]),
            patient.FullName);
    }

    private static void EnsureThreeMonthInvoices(
        AppDbContext context,
        int clinicianId,
        DateTimeOffset anchorDate)
    {
        var existingNumbers = context.Set<ElectronicInvoice>()
            .Select(i => i.InvoiceNumber)
            .ToList()
            .Select(n => n.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        (string Number, int DaysAgo, string Concept, decimal Amount)[] monthlyInvoices =
        [
            ("F001-000851", 75, "Módulo de Telemetría Activa IMU - Mes 1 (Hasta 50 Pacientes)", 119.00m),
            ("F001-000863", 45, "Módulo de Telemetría Activa IMU - Mes 2 (Hasta 50 Pacientes)", 119.00m),
            ("F001-000879", 15, "Módulo de Telemetría Activa IMU - Mes 3 (Hasta 50 Pacientes)", 119.00m)
        ];

        var added = 0;
        foreach (var inv in monthlyInvoices)
        {
            if (existingNumbers.Contains(inv.Number)) continue;

            context.Set<ElectronicInvoice>().Add(new ElectronicInvoice(
                new CreateElectronicInvoiceCommand(
                    new InvoiceNumber(inv.Number),
                    anchorDate.AddDays(-inv.DaysAgo).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                    inv.Concept,
                    inv.Amount,
                    "$",
                    InvoiceStatus.Paid,
                    "Pagado",
                    $"/invoices/{inv.Number}.pdf",
                    clinicianId)));
            existingNumbers.Add(inv.Number);
            added++;
        }

        if (added > 0) context.SaveChanges();
    }

    private static string FormatDiagnosis(EAmputationLevel amputation, EKLevel kLevel)
    {
        var label = amputation switch
        {
            EAmputationLevel.TranstibialRight => "Transtibial Derecho",
            EAmputationLevel.TranstibialLeft => "Transtibial Izquierdo",
            EAmputationLevel.TranstibialBilateral => "Transtibial Bilateral",
            EAmputationLevel.TransfemoralRight => "Transfemoral Derecho",
            EAmputationLevel.TransfemoralLeft => "Transfemoral Izquierdo",
            EAmputationLevel.TransfemoralBilateral => "Transfemoral Bilateral",
            _ => "Amputación Miembro Inferior"
        };
        return $"{label} ({kLevel})";
    }

    private static string BuildAsciiHandle(string fullName, string fallback)
    {
        var normalized = fullName.Normalize(NormalizationForm.FormD);
        var asciiBuilder = new StringBuilder(normalized.Length);
        foreach (var c in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                asciiBuilder.Append(c);
        }

        var parts = Regex.Split(asciiBuilder.ToString().ToLowerInvariant(), @"[^a-z0-9]+")
            .Where(s => s.Length > 0)
            .ToArray();

        if (parts.Length >= 2)
            return TrimHandle($"{parts[0]}.{parts[1]}", fallback);

        return parts.Length == 1
            ? TrimHandle(parts[0], fallback)
            : fallback;
    }

    private static string TrimHandle(string candidate, string fallback)
    {
        if (candidate.Length < 3) return fallback;
        return candidate.Length > 48 ? candidate[..48] : candidate;
    }
}
