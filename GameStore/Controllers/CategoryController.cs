using Microsoft.AspNetCore.Mvc;
using GameStore.Data;
using GameStore.ViewModels;

namespace GameStore.Controllers;

public class CategoryController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View(DataStorage.Categories);
    }
    
    // 
    public IActionResult Info(int id)
    {
        var category = DataStorage.Categories.First(c => c.Id == id);

        var vm = new GamesByCategoryViewModel()
        {
            CategoryName = category.Name,
            Games = DataStorage.Games
                .Where(g => g.CategoryId == id)
                .ToList()
        };
        return View(vm);

    }
}