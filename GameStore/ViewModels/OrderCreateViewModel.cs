using GameStore.Models;
namespace GameStore.ViewModels;

public class OrderCreateViewModel
{
     public List<Customer> CustomersList { get; set; }
     public List<ComputerGame> ComputerGameList { get; set; }

     public int SelectedCustomerId { get; set; }
     public int SelectedGameId { get; set; }
}