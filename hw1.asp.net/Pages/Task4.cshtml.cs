using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace hw1.asp.net.Pages
{
    public class Task4Model : PageModel
    {
        public List<Restaurant> Restaurants { get; set; }
        public void OnGet()
        {
            Restaurants = new List<Restaurant>
            {
                new Restaurant
                {
                    Name = "Oasis",
                    Description = "Європейська кухня, затишна атмосфера"
                },
                new Restaurant
                {
                    Name = "Terra Mare",
                    Description = "Італійська кухня, піца та паста"
                },
                new Restaurant
                {
                    Name = "Mont Blanc",
                    Description = "Французька кухня, десерти"
                }
            };
        }
    }
    public class Restaurant
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
