using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using venmito.Constants;

namespace venmito.Attributes;

public class SessionAuthorizeAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var controller = context.RouteData.Values["controller"]?.ToString();
        var action = context.RouteData.Values["action"]?.ToString();

        if (string.Equals(controller, "Home", StringComparison.OrdinalIgnoreCase) &&
            (string.Equals(action, "Login", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(action, "Error", StringComparison.OrdinalIgnoreCase)))
        {
            base.OnActionExecuting(context);
            return;
        }

        var email = context.HttpContext.Session.GetString(SessionConstants.UserEmailKey);
        if (string.IsNullOrEmpty(email))
        {
            context.Result = new RedirectToActionResult("Login", "Home", null);
            return;
        }

        base.OnActionExecuting(context);
    }
}
