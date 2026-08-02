using TodoApp.Todo.Domain.ValueObjects;

namespace TodoApp.Todo.Domain.Entities;

public class User
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public Email Email { get; private set; }
    public string Password { get; private set; }

    public User(string name, Email email, string password)
    {
        Name = name;
        Email = email;
        Password = password;
    }
}