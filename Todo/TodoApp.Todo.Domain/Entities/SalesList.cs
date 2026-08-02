using TodoApp.Todo.Domain.Common;

namespace TodoApp.Todo.Domain.Entities;

public class SalesList
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public ICollection<Product> Products { get; private set; }
    public Log Log { get; private set; }

    private SalesList(string name)
    {
        Name = name;
        Log = Log.Create("SalesList");
    }

    private SalesList() { }

    public Result AddProduct(Product product)
    {
        if (product.Equals(null))
            return Result.Failure(Error.Validation("SalesList.AddProduct","Erro ao tentar adicionar produto á lista do To-do"));
        
        Products.Add(product);
        return Result.Success();
    }
}