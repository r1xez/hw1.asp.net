using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace hw1.asp.net.Pages
{
    public class Task1Model : PageModel
    {
        public int DayOfYear { get; set; }

        public void OnGet()
        {
            DayOfYear = DateTime.Now.DayOfYear;
        }
    }
}
