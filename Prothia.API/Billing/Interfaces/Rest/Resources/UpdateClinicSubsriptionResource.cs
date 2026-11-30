using System.ComponentModel.DataAnnotations;

namespace Prothia.API.Billing.Interfaces.Rest.Resources;

/// <summary>
/// Represents a resource for updating clinic subscription information in the billing domain.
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

public record UpdateClinicSubscriptionResource(
    [Required(ErrorMessage = "RequiredSubscriptionPlanName")]
    string PlanName,
    [Required(ErrorMessage = "RequiredSubscriptionStatus")]
    string Status,
    [Required(ErrorMessage = "RequiredSubscriptionPlanType")]
    string PlanType,
    [Range(0, double.MaxValue, ErrorMessage = "InvalidSubscriptionAnnualFee")]
    decimal AnnualFee,
    [Range(0, double.MaxValue, ErrorMessage = "InvalidSubscriptionMonthlyEquivalent")]
    decimal MonthlyEquivalent,
    [Required(ErrorMessage = "RequiredSubscriptionStartDate")]
    string StartDate,
    [Required(ErrorMessage = "RequiredSubscriptionRenewalDate")]
    string RenewalDate,
    [Range(0, int.MaxValue, ErrorMessage = "InvalidSubscriptionUsedQuota")]
    int UsedQuota,
    [Range(1, int.MaxValue, ErrorMessage = "InvalidSubscriptionTotalQuota")]
    int TotalQuota,
    [Required(ErrorMessage = "RequiredSubscriptionPaymentMethod")]
    PaymentMethodResource PaymentMethod);