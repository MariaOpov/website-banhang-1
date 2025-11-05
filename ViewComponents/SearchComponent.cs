using Microsoft.AspNetCore.Mvc;

namespace _FHS_Library_Management.ViewComponents
{
    [ViewComponent(Name = "Search")]
    public class SearchComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View(); 
        }
    }
}