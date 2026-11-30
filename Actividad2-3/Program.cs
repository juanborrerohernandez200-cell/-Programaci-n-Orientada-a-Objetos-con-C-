var u = new Usuario { Email = "a@b.co" };
Console.WriteLine($"{u.Email} {u.Rol}");

class Usuario
{
    public required string Email { get; init; }
    public string Rol { get; init; } = "invitado";
}