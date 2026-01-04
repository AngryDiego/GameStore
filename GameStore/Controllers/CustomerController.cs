using Microsoft.AspNetCore.Mvc;

namespace GameStore.Controllers;

public class CustomerController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
    
    
}