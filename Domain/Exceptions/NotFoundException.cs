namespace FiapCloudGames.Domain.Exceptions;

public sealed class NotFoundException(string entity) : Exception($"{entity} não encontrado.");
