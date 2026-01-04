namespace GameStore.Models;

public class Order
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public int ComputerGameId { get; set; }

    public DateTime OrderDate { get; set; }
}