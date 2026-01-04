namespace GameStore.Models;

public class ComputerGame
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int CategoryId { get; set; }
}