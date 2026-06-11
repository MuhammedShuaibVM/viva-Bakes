using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using viva_Bakes.Data;
using viva_Bakes.Services;

namespace viva_Bakes.Filters
{
    public class BranchRouteFilter : IAsyncActionFilter
    {
        private readonly IBranchContextAccessor _branchAccessor;
        private readonly BakeryDataService _dataService;

        public BranchRouteFilter(IBranchContextAccessor branchAccessor, BakeryDataService dataService)
        {
            _branchAccessor = branchAccessor;
            _dataService = dataService;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var controllerName = context.RouteData.Values["controller"]?.ToString();

            if (string.Equals(controllerName, "Branch", StringComparison.OrdinalIgnoreCase))
            {
                _branchAccessor.Current = null;
                await next();
                return;
            }

            var branchSlug = context.RouteData.Values["branch"]?.ToString();
            if (!BranchRegistry.TryGet(branchSlug, out var branch))
            {
                context.Result = new RedirectToActionResult("Index", "Branch", null);
                return;
            }

            _branchAccessor.Current = branch;
            context.HttpContext.Items["BranchSlug"] = branch.Slug;
            context.HttpContext.Items["BranchName"] = branch.DisplayName;

            if (context.Controller is Controller controller)
            {
                var about = _dataService.GetAboutDetails();
                controller.ViewBag.BranchSlug = branch.Slug;
                controller.ViewBag.BranchName = branch.DisplayName;
                controller.ViewBag.BranchLocation = branch.LocationLabel;
                controller.ViewBag.BranchAddress = string.IsNullOrWhiteSpace(about.Address)
                    ? branch.DefaultAddress
                    : about.Address;
                controller.ViewBag.BranchPhone = string.IsNullOrWhiteSpace(about.Phone)
                    ? branch.DefaultPhone
                    : about.Phone;
                controller.ViewBag.BranchHours = about.Hours;
                controller.ViewBag.BranchEmail = about.Email;
                controller.ViewBag.AboutDescription = about.Description;
                controller.ViewBag.AboutStory = about.Story;
                controller.ViewBag.StoreName = string.IsNullOrWhiteSpace(about.StoreName)
                    ? branch.DisplayName
                    : about.StoreName;
                controller.ViewBag.AllBranches = BranchRegistry.All;
            }

            await next();
        }
    }
}
