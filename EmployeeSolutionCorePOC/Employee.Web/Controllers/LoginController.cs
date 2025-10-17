using Employee.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Newtonsoft.Json;


public class LoginController : Controller
    {
    private readonly IHttpClientFactory _httpClientFactory;

    public LoginController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var client = _httpClientFactory.CreateClient("EmployeeAPI");
        //var client = _httpClientFactory.CreateClient();
        //client.BaseAddress = new Uri("https://your-api-url.com/");
        var loginPayload = new
        {
            Email = model.Email,
            Password = model.Password,
            Captcha = model.CaptchaCode
        };

        HttpResponseMessage loginResponse = await client.PostAsJsonAsync("/api/Employee/login", loginPayload);

        if (loginResponse.IsSuccessStatusCode)
        {
            var loginJson = await loginResponse.Content.ReadAsStringAsync();
            var emp = JsonConvert.DeserializeObject<EmployeeModel>(loginJson);

            if (emp != null)
            {
                // Store user info in claims or TempData (not Session in .NET Core)
                TempData["Role"] = emp.Role;
                TempData["Email"] = emp.Email;

                if (emp.Role == "Admin")
                {
                    HttpResponseMessage empResponse = await client.GetAsync("/api/employees");
                    if (empResponse.IsSuccessStatusCode)
                    {
                        var empJson = await empResponse.Content.ReadAsStringAsync();
                        var employees = JsonConvert.DeserializeObject<List<EmployeeModel>>(empJson);
                        return View("Welcome", employees);
                    }
                    else
                    {
                        ViewBag.Error = "Could not load employees.";
                        return View(model);
                    }
                }
                else
                {
                    List<EmployeeModel> employees = new List<EmployeeModel>();
                    employees.Add(emp);
                    return View("Welcome", employees);
                    
                }
            }
            else
            {
                ViewBag.Error = "Login failed!";
                return View(model);
            }
        }
        else
        {
            ViewBag.Error = "Login failed!";
            return View(model);
        }
    }
}
