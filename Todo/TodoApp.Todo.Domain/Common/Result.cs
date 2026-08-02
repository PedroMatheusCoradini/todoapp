using TodoApp.Todo.Domain.Common;

namespace TodoApp.Todo.Domain.Common;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }
    
    // Construtor para validar as propriedades IsSuccess e o IsFailure
    protected Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != Error.None)
            throw new InvalidOperationException("Um resultado de sucesso não pode ter erro.");

        if (!isSuccess && error == Error.None)
            throw new InvalidOperationException("Um resultado de falhar precisa de um erro");

        IsSuccess = isSuccess;
        Error = error;
    }
    
    //Dois métodos (Success e Failure) com 1 sobrecarga de cada
    // Primeiro, o conceito geral
    // Essas são 4 fábricas estáticas (static factory methods) — formas prontas de criar um Result, sem precisar chamar new Result(...) diretamente toda vez.
    // É o mesmo padrão que você já usa no Email.Create().
    
    // Succes simples. Resultado = cadastrar usuario funcionou então retorne succeso.
    public static Result Success() => new(true, Error.None);
    public static Result Failure(Error error) => new(false, error);

    public static Result<TValue> Success<TValue>(TValue value) => new(value, true, Error.None);
    public static Result<TValue> Failure<TValue>(Error error) => new(default, false, error);
}

public sealed class Result<TValue> : Result
{
    private readonly TValue _value;
    
    internal Result(TValue value, bool isSuccess, Error error) 
        : base(isSuccess, error)
    {
        _value = value;
    }

    public TValue Value => IsSuccess ? _value! : throw new InvalidOperationException("Não é possível acessar o Value de um resultado com falha!");
    public static implicit operator Result<TValue>(TValue value) => Success(value);
}