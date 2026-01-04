using GameStore.Models;
namespace GameStore.ViewModels;

public class GameDetailViewModel
{
    public ComputerGame Game { get; set; } = null;
    public string CategoryName { get; set; } = string.Empty;

    
}