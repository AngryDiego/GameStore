using Microsoft.AspNetCore.Mvc;
using GameStore.Data;
using GameStore.ViewModels;

namespace GameStore.Controllers;

public class ComputerGameController : Controller
{
    
    // GET
    public IActionResult Index()
    {
        return View(DataStorage.Games);
    }
    
    // GET (id)
    public IActionResult Info(int id)
    {
        var game = DataStorage.Games.First(g => g.Id == id);
        var category = DataStorage.Categories.First(c => c.Id == game.CategoryId);

        var vm = new GameDetailViewModel()
        {
            CategoryName = category.Name, Game = game
        };

        return View(vm);
    }
}