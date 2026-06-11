using viva_Bakes.Data;

namespace viva_Bakes.Routing
{
    public class BranchRouteConstraint : IRouteConstraint
    {
        public bool Match(HttpContext? httpContext, IRouter? route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection)
        {
            if (values.TryGetValue(routeKey, out var value) && value is string slug)
            {
                return BranchRegistry.Exists(slug);
            }

            return false;
        }
    }
}
