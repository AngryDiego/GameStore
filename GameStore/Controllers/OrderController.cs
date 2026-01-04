using Microsoft.AspNetCore.Mvc;
using GameStore.Models;
using GameStore.Data;
using GameStore.ViewModels;

namespace GameStore.Controllers;

public class OrderController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View(DataStorage.Orders);
    }
    
    // GET
    public IActionResult Create()
    {
        return View(new OrderCreateViewModel
        {
            CustomersList = DataStorage.Customers, ComputerGameList = DataStorage.Games
        });
    }
    
    //POST
    [HttpPost]
    public IActionResult Create(OrderCreateViewModel vm)
    {
        DataStorage.Orders.Add(new Order
        {
            Id = DataStorage.Orders.Count + 1,
            CustomerId = vm.SelectedCustomerId,
            ComputerGameId = vm.SelectedGameId,
            OrderDate = DateTime.Now
        });

        return RedirectToAction("Index");
    }
}