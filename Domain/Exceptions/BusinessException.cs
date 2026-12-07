namespace FiapCloudGames.Domain.Exceptions;

public sealed class BusinessException(string message) : Exception(message);
