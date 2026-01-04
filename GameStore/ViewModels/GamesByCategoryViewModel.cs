using GameStore.Models;
namespace GameStore.ViewModels;

public class GamesByCategoryViewModel
{
    public string CategoryName { get; set; } = string.Empty;
    public List<ComputerGame> Games { get; set; } = new();

}