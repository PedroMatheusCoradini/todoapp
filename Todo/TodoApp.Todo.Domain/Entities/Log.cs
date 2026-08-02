namespace TodoApp.Todo.Domain.Entities;

public class Log
{
    public int Id { get; private set; }
    public string ClassName { get; private set; }
    public string Description { get; private set; }
    public DateTime CreatedDate { get; private set; }
    public DateTime UpdatedDate { get; private set; }
    public DateTime DeletedDate { get; private set; }

    public Log(string className)
    {
        ClassName = className;
        CreatedDate = DateTime.UtcNow;
        UpdatedDate = DateTime.MinValue;
        DeletedDate = DateTime.MinValue;
    }

    private Log() { }

    public static Log Create(string className)
    {
        return new(className);
    }

    public void Update(string className, string description)
    {
        ClassName = className;
        Description = description;
        UpdatedDate = DateTime.UtcNow;
    }
    
    public void Delete() => DeletedDate = DateTime.UtcNow;
}