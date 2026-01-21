using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Diagnostics.Metrics;

namespace hw1.asp.net.Pages
{
    public class Task5Model : PageModel
    {
        public List<Country> CountriesList { get; set; }
        public void OnGet()
        {
            CountriesList = new List<Country>
            {
                new Country
                {
                    Name = "Україна",
                    Description = "Країна з багатою історією та культурою"
                },
                new Country
                {
                    Name = "Італія",
                    Description = "Відома своєю кухнею, мистецтвом та історичними пам'ятками"
                },
                new Country
                {
                    Name = "Японія",
                    Description = "Країна високих технологій та традиційних культурних цінностей"
                }
            };
        }

    }
    public class Country
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }

}
