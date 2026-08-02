namespace TodoApp.Todo.Domain.Entities;

public class Product
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public decimal Price { get; private set; }
    public string Description { get; private set; }

    public Product(string name, decimal price, string description)
    {
        Name = name;
        Price = price;
    }

    public Product() { }
}