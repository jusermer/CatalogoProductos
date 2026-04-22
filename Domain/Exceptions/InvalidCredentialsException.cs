namespace Domain.Exceptions;

/// <summary>
/// Excepción lanzada cuando las credenciales de autenticación son inválidas.
/// </summary>
public class InvalidCredentialsException : DomainException
{
    public InvalidCredentialsException() 
        : base("Email o contraseña incorrectos")
    {
    }

    public InvalidCredentialsException(string message) 
        : base(message)
    {
    }
}
