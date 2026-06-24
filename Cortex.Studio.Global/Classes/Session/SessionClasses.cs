namespace Cortex.Studio.Global.Classes.Session;
public class UserContext
{
    public string Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }

    // Controle de Acesso
    public List<string> Roles { get; set; } = new List<string>();
    public List<string> Permissions { get; set; } = new List<string>();

    // Validação rápida
    public bool HasPermission(string permissionCode) => Permissions.Contains(permissionCode);
}

public class DomainContext
{
    public string TenantId { get; set; }
    public string Dominio { get; set; }
    public string NomeEmpresa { get; set; }

    // URLs base que podem mudar dependendo se é Produção ou Desenvolvimento
    public string ApiBaseUrl { get; set; }
}

public class AuthToken
{
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
    public DateTime ExpiresAt { get; set; }

    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
}