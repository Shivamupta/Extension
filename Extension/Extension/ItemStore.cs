namespace CrudApp.Extensions;

public class Item
{
    public int Id { get; set; }
    public string Name { get; set; }
}

public static class ItemStore
{
    public static List<Item> Items { get; set; } = new List<Item>
    {
        new Item { Id = 1, Name = "Apple" },
        new Item { Id = 2, Name = "Banana" },
        new Item { Id = 3, Name = "Orange" },
        new Item { Id = 4, Name = "Mango" },
        new Item { Id = 5, Name = "Grapes" }
    };
}
