namespace FiapCloudGames.Domain.Exceptions;

public sealed class ConflictException(string message) : Exception(message);
