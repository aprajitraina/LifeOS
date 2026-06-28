namespace Identity.Domain;

/// <summary>
/// Identity bounded context: users, credentials, sessions, and authorization invariants.
/// Keep aggregates free of infrastructure attributes so persistence stays in the infrastructure layer.
/// </summary>
public sealed class IdentityDomainAnchor
{
    private IdentityDomainAnchor()
    {
    }
}
