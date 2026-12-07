namespace FiapCloudGames.Domain.Exceptions;

public sealed class ValidationException(string message) : Exception(message);
