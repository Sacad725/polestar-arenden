namespace PolestarArenden.Domain.Exceptions;

// Ärendet finns inte, eller användaren får inte veta att det finns (404).
public class NotFoundException(string message = "Ärendet finns inte") : Exception(message);

// Användaren har inte rätt att göra det här (403).
public class ForbiddenException(string message = "Du har inte behörighet") : Exception(message);

// Ärendet har fel status för det här (409).
public class ConflictException(string message) : Exception(message);

// Felaktiga uppgifter (400). Nyckeln är fältets namn.
public class ValidationException(string field, string message) : Exception(message)
{
    public string Field { get; } = field;
}
