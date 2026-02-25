using Microsoft.AspNetCore.Mvc;
using Vitour.ViewModels;

namespace Vitour.ViewComponents
{
    public class ActivitiesViewComponent : ViewComponent
    {
        public Task<IViewComponentResult> InvokeAsync()
        {
            return Task.FromResult<IViewComponentResult>(View(new List<ActivitiesViewModel>()));
        }
    }
}
