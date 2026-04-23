namespace Chiwawa.Api.Exceptions;

public sealed class EntityNotFoundException(string message) : Exception(message);
