namespace EnergyMonitor.Application.Exceptions;

/// <summary>
/// Exceção lançada quando dados de entrada não passam pelas regras de negócio/validação.
/// Renomeada para evitar conflito com FluentValidation.ValidationException.
/// </summary>
public class AppValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public AppValidationException(IDictionary<string, string[]> errors)
        : base("Um ou mais erros de validação ocorreram.")
    {
        Errors = errors;
    }

    public AppValidationException(string field, string error)
        : base("Um ou mais erros de validação ocorreram.")
    {
        Errors = new Dictionary<string, string[]> { { field, new[] { error } } };
    }
}
