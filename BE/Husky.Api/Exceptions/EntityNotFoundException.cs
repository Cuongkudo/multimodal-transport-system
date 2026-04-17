namespace Husky.Api.Exceptions;

public sealed class EntityNotFoundException(string message) : Exception(message);
