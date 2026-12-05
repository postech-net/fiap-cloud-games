namespace FiapCloudGames.Domain.Exceptions;

public class NotFoundException(string entity) : Exception($"{entity} was not found.")
{
}
