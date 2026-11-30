using System.ComponentModel.DataAnnotations;

namespace Prothia.API.Billing.Interfaces.Rest.Resources;

/// <summary>
/// Represents a resource for payment method information in the billing domain.
/// </summary>
/// <param name="Brand"></param>
/// <param name="CardTitle"></param>
/// <param name="Expiry"></param>
/// <param name="AutoRenew"></param>

public record PaymentMethodResource(
    [Required(ErrorMessage = "RequiredPaymentMethodBrand")]
    string Brand,
    [Required(ErrorMessage = "RequiredPaymentMethodCardTitle")]
    string CardTitle,
    [Required(ErrorMessage = "RequiredPaymentMethodExpiry")]
    string Expiry,
    bool AutoRenew = true);