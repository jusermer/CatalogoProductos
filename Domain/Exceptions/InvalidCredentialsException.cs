namespace Domain.Exceptions;

/// <summary>
/// Excepción que se lanza cuando las credenciales de autenticación son inválidas.
/// </summary>
public class InvalidCredentialsException : DomainException
{
    public InvalidCredentialsException()
        : base("Las credenciales proporcionadas son inválidas.")
    {
    }

    public InvalidCredentialsException(string message)
        : base(message)
    {
    }

    public InvalidCredentialsException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
