namespace TodoApp.Todo.Domain.Common.Enums;

public enum ErrorType
{
    Success = 1,
    Failure = 2,
    NotFound = 3,
    Validation = 4,
    Conflict = 5,
    Unauthorized = 6,
    TooLong = 7,
    Empty,
    InvalidFormat,
}