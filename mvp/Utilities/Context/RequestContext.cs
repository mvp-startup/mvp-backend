using System.Security.Claims;
using mvp.Utilities.Context;

namespace mvp.Utilities.Context;

public class RequestContext : IRequestContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDictionary<string, object> _properties;

    public RequestContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
        _properties = new Dictionary<string, object>();
        RequestTimestamp = DateTime.UtcNow;
    }

    public string? UserId => _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    
    public string? UserEmail => _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Email)?.Value;
    
    public string TraceId => _httpContextAccessor.HttpContext?.TraceIdentifier ?? string.Empty;
    
    public string IpAddress => _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? string.Empty;
    
    public string UserAgent => _httpContextAccessor.HttpContext?.Request?.Headers?.UserAgent.ToString() ?? string.Empty;
    
    public DateTime RequestTimestamp { get; }
    
    public IDictionary<string, object> Properties => _properties;

    public void SetProperty(string key, object value)
    {
        _properties[key] = value;
    }

    public T? GetProperty<T>(string key)
    {
        if (_properties.TryGetValue(key, out var value) && value is T typedValue)
        {
            return typedValue;
        }
        return default;
    }

    public bool HasClaim(string claimType)
    {
        return _httpContextAccessor.HttpContext?.User?.HasClaim(claimType, "") ?? false;
    }

    public string? GetClaimValue(string claimType)
    {
        return _httpContextAccessor.HttpContext?.User?.FindFirst(claimType)?.Value;
    }

    public IEnumerable<Claim> GetClaims()
    {
        return _httpContextAccessor.HttpContext?.User?.Claims ?? Enumerable.Empty<Claim>();
    }
}