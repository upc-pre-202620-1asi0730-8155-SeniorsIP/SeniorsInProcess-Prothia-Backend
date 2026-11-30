namespace Prothia.API.Billing.Interfaces.Rest.Resources;

/// <summary>
/// Represents a resource for clinic subscription information in the billing domain.
/// </summary>
/// <param name="Id"></param>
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

public record ClinicSubscriptionResource(
    int Id,
    string PlanName,
    string Status,
    string PlanType,
    decimal AnnualFee,
    decimal MonthlyEquivalent,
    string StartDate,
    string RenewalDate,
    int UsedQuota,
    int TotalQuota,
    PaymentMethodResource PaymentMethod);