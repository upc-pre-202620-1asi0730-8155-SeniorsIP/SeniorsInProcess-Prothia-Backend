using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Prothia.API.Shared.Resources;
using Prothia.API.Shared.Resources.Errors;

namespace Prothia.API.Shared.Interfaces.Rest.ProblemDetails;

/// <summary>
///     Builds localized RFC 9457 Problem Details (<c>application/problem+json</c>) responses for REST controllers.
/// </summary>
public class ProblemDetailsFactory
{
    private readonly Microsoft.AspNetCore.Mvc.Infrastructure.ProblemDetailsFactory _aspNetCoreProblemDetailsFactory;
    private readonly IStringLocalizer<CommonMessages> _commonLocalizer;
    private readonly IStringLocalizer<ErrorMessages> _errorLocalizer;

    public ProblemDetailsFactory(
        IStringLocalizer<ErrorMessages> errorLocalizer,
        IStringLocalizer<CommonMessages> commonLocalizer,
        Microsoft.AspNetCore.Mvc.Infrastructure.ProblemDetailsFactory aspNetCoreProblemDetailsFactory)
    {
        _errorLocalizer = errorLocalizer;
        _commonLocalizer = commonLocalizer;
        _aspNetCoreProblemDetailsFactory = aspNetCoreProblemDetailsFactory;
    }

    /// <summary>Creates a Problem Details response using a localized title derived from <paramref name="errorEnum" /> and a raw detail message.</summary>
    public IActionResult CreateProblemDetails(
        ControllerBase controller,
        int statusCode,
        Enum? errorEnum,
        string detailMessage)
    {
        var problemDetails = _aspNetCoreProblemDetailsFactory.CreateProblemDetails(
            controller.HttpContext,
            statusCode,
            errorEnum != null ? _errorLocalizer[$"{errorEnum}"] : _commonLocalizer["GenericError"],
            detail: detailMessage
        );

        if (problemDetails == null)
        {
            problemDetails = new Microsoft.AspNetCore.Mvc.ProblemDetails
            {
                Status = statusCode,
                Title = errorEnum != null ? _errorLocalizer[$"{errorEnum}"] : _commonLocalizer["GenericError"],
                Detail = detailMessage,
                Instance = controller.HttpContext.Request.Path
            };
        }
        else
        {
            problemDetails.Title =
                errorEnum != null ? _errorLocalizer[$"{errorEnum}"] : _commonLocalizer["GenericError"];
            problemDetails.Detail = detailMessage;
            problemDetails.Instance = controller.HttpContext.Request.Path;
        }

        // Enforce application/problem+json content type per RFC 9457.
        var result = controller.StatusCode(statusCode, problemDetails);
        result.ContentTypes.Clear();
        result.ContentTypes.Add(MediaTypeNames.Application.ProblemJson);
        return result;
    }

    /// <summary>Creates a Problem Details response with both title and formatted detail resolved from localization resource keys.</summary>
    public IActionResult CreateProblemDetails(
        ControllerBase controller,
        int statusCode,
        string titleKey,
        string detailKey,
        params object[] detailArgs)
    {
        var problemDetails = _aspNetCoreProblemDetailsFactory.CreateProblemDetails(
            controller.HttpContext,
            statusCode,
            _commonLocalizer[titleKey],
            detail: _errorLocalizer[detailKey, detailArgs],
            instance: controller.HttpContext.Request.Path
        );
        var result = controller.StatusCode(statusCode, problemDetails);
        result.ContentTypes.Clear();
        result.ContentTypes.Add(MediaTypeNames.Application.ProblemJson);
        return result;
    }

    /// <summary>Creates a Problem Details response with explicit (already-resolved) title and detail text.</summary>
    public IActionResult CreateStatusProblemDetails(
        ControllerBase controller,
        int statusCode,
        string title,
        string detailMessage)
    {
        var problemDetails = _aspNetCoreProblemDetailsFactory.CreateProblemDetails(
            controller.HttpContext,
            statusCode,
            title,
            detail: detailMessage,
            instance: controller.HttpContext.Request.Path
        );

        problemDetails.Title = title;
        problemDetails.Detail = detailMessage;
        problemDetails.Instance = controller.HttpContext.Request.Path;

        var result = controller.StatusCode(statusCode, problemDetails);
        result.ContentTypes.Clear();
        result.ContentTypes.Add(MediaTypeNames.Application.ProblemJson);
        return result;
    }
}
