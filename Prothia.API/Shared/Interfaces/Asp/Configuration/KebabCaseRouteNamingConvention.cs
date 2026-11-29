using Prothia.API.Shared.Interfaces.Asp.Configuration.Extensions;
using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace Prothia.API.Shared.Interfaces.Asp.Configuration;

/// <summary>
///     MVC controller convention that replaces the <c>[controller]</c> route token with the kebab-case controller name.
/// </summary>
public class KebabCaseRouteNamingConvention : IControllerModelConvention
{
    /// <summary>Rewrites attribute route templates on the controller and all of its actions to kebab-case.</summary>
    public void Apply(ControllerModel controller)
    {
        foreach (var selector in controller.Selectors)
            selector.AttributeRouteModel = ReplaceControllerTemplate(selector, controller.ControllerName);
        foreach (var selector in controller.Actions.SelectMany(a => a.Selectors))
            selector.AttributeRouteModel = ReplaceControllerTemplate(selector, controller.ControllerName);
        
    }

    private static AttributeRouteModel? ReplaceControllerTemplate(SelectorModel selector, string name)
    {
        return selector.AttributeRouteModel != null
            ? new AttributeRouteModel
            {
                Template = selector.AttributeRouteModel.Template?.Replace("[controller]", name.ToKebabCase())
            }
            : null;
    }
}