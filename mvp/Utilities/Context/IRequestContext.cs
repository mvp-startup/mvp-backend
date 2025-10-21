using System.Security.Claims;

namespace mvp.Utilities.Context;

public interface IRequestContext
{
    string? UserId { get; }
    string? UserEmail { get; }
    string TraceId { get; }
    string IpAddress { get; }
    string UserAgent { get; }
    DateTime RequestTimestamp { get; }
    IDictionary<string, object> Properties { get; }
    
    void SetProperty(string key, object value);
    T? GetProperty<T>(string key);
    bool HasClaim(string claimType);
    string? GetClaimValue(string claimType);
    IEnumerable<Claim> GetClaims();
}