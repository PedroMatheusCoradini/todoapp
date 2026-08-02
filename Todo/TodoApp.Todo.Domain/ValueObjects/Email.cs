using System.Text.RegularExpressions;
using TodoApp.Todo.Domain.Common;

namespace TodoApp.Todo.Domain.ValueObjects;

public readonly partial record struct Email : IParsable<Email>
{
    public string Value { get; }

    private Email(string value) => Value = value;

    public static Result<Email> Create(string? email)
    {
        if (string.IsNullOrEmpty(email))
            return Result.Failure<Email>(Error.Validation("Email.Vazio", "O e-mail não pode ser vazio."));

        string emailNormalized = email.Trim().ToLowerInvariant().Normalize();

        if (emailNormalized.Length > 255)
            return Result.Failure<Email>(Error.Validation("Email.MuitoGrande", 
                "E-mail ultrapassa a quantidade de caracteres permitida"));
        
        if (!EmailRegexGenerated().IsMatch(emailNormalized))
            return Result.Failure<Email>(Error.Validation("Email.Invalido", "Formato de e-mail inválido"));

        return Result.Success(new Email(emailNormalized));
    }
    
    public static Email Parse(string s, IFormatProvider? provider = null)
        => Create(s)?.Value 
           ?? throw new FormatException("E-mail inválido.");

    public static bool TryParse(string? s, IFormatProvider? provider, out Email result)
    {
        var r = Create(s);
        result = r.IsSuccess ? r.Value : default;
        return r.IsSuccess;
    }

    public static implicit operator string(Email email) => email.Value;

    public override string ToString() => Value;

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase)]
    private static partial Regex EmailRegexGenerated();
}