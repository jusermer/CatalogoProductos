
namespace Domain.Entities;
/// <summary>
/// Representa un usuario en el sistema de autenticación.
/// </summary>
public class User
{
    public int Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;

    // Constructor privado para Entity Framework
    private User() { }

    /// <summary>
    /// Crea un nuevo usuario con validación de datos.
    /// El Id será asignado automáticamente por la base de datos (autoincremental).
    /// </summary>
    /// <param name="email">Correo electrónico único del usuario.</param>
    /// <param name="passwordHash">Hash de la contraseña (debe estar previamente hasheada).</param>
    public User(
        string email,
        string passwordHash)
    {
        SetEmail(email);
        SetPasswordHash(passwordHash);
    }

    /// <summary>
    /// Constructor para reconstruir una entidad existente desde la base de datos.
    /// Utilizado internamente por Entity Framework o repositorios.
    /// </summary>
    /// <param name="id">Identificador único del usuario (generado por la BD).</param>
    /// <param name="email">Correo electrónico único del usuario.</param>
    /// <param name="passwordHash">Hash de la contraseña.</param>
    public User(
        int id,
        string email,
        string passwordHash)
    {
        Id = id;
        SetEmail(email);
        SetPasswordHash(passwordHash);
    }
    /// <summary>
    /// Establece el email del usuario con validación.
    /// </summary>
    /// <exception cref="ArgumentException">Se lanza si el email es inválido o vacío.</exception>
    public void SetEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email no puede estar vacio");

        if (!email.Contains("@"))
            throw new ArgumentException("Email no es valido");

        Email = email.ToLower().Trim();
    }
    /// <summary>
    /// Establece el hash de la contraseña del usuario.
    /// </summary>
    /// <exception cref="ArgumentException">Se lanza si el hash es vacío.</exception>
    public void SetPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash no puede estar vacio");

        PasswordHash = passwordHash;
    }
}

