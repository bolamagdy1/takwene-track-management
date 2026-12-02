namespace Takwene.Domain.Exceptions;

/// <summary>A business rule was violated. Mapped to HTTP 409/422 by the API.</summary>
public class DomainException(string message) : Exception(message);

public class InvalidStatusTransitionException(string from, string to)
    : DomainException($"Cannot change track status from '{from.ToLowerInvariant()}' to '{to.ToLowerInvariant()}'.")
{
    public string From { get; } = from;
    public string To { get; } = to;
}

public class NotFoundException(string entity, object key)
    : Exception($"{entity} with id '{key}' was not found.");

public class ConflictException(string message) : Exception(message);
