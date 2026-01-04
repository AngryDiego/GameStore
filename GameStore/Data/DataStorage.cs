using GameStore.Models;
namespace GameStore.Data;

    public static class DataStorage
    {
        public static List<Category> Categories = new()
        {
            new() { Id = 1, Name = "Sandbox" },
            new() { Id = 2, Name = "Action" }
        };

        public static List<ComputerGame> Games = new()
        {
            new() { Id = 1, Title = "Minecraft", Price = 30, CategoryId = 1 },
            new() { Id = 2, Title = "GTA V", Price = 40, CategoryId = 2 }
        };

        public static List<Customer> Customers = new()
        {
            new() { Id = 1, Name = "Іван Петренко" }
        };

        public static List<Order> Orders = new();
    }
