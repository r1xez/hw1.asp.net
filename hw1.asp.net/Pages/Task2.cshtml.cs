using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace hw1.asp.net.Pages
{
    public class Task2Model : PageModel
    {
        public char RandomLetter { get; set; }
        public void OnGet()
        {
            Random random = new Random();
            RandomLetter = (char)random.Next('A', 'Z' + 1);
        }
    }
}
