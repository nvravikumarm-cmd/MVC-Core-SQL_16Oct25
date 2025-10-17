using Employee.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Employee.Web.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        private readonly IHttpClientFactory _httpClientFactory;

        public EmployeeController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Register() => View();

       [HttpPost]
        public async Task<IActionResult> Register(EmployeeModel model)
        {
            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient("EmployeeAPI");
                var response = await client.PostAsJsonAsync("api/Employee/register", model);
                if (response.IsSuccessStatusCode)
                {
                    ViewBag.Message = "Registration successful!";
                    ModelState.Clear();
                    return View();
                }
                ViewBag.Error = "Registration failed!";
            }
            return View(model);
        }
    }
}
