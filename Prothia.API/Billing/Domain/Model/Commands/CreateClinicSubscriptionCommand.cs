using Prothia.API.Billing.Domain.Model.ValueObjects;

namespace Prothia.API.Billing.Domain.Model.Commands;

/// <summary>
/// Represents a command to create a new clinic subscription, including details about the plan, status, fees, quotas, and payment method.
/// </summary>
/// <param name="PlanName"></param>
/// <param name="Status"></param>
/// <param name="PlanType"></param>
/// <param name="AnnualFee"></param>
/// <param name="MonthlyEquivalent"></param>
/// <param name="StartDate"></param>
/// <param name="RenewalDate"></param>
/// <param name="UsedQuota"></param>
/// <param name="TotalQuota"></param>
/// <param name="PaymentMethod"></param>
/// <param name="ClinicalProfessionalId"></param>

public record CreateClinicSubscriptionCommand(
    string PlanName,
    string Status,
    string PlanType,
    decimal AnnualFee,
    decimal MonthlyEquivalent,
    string StartDate,
    string RenewalDate,
    int UsedQuota,
    int TotalQuota,
    PaymentMethod PaymentMethod,
    int? ClinicalProfessionalId = null);