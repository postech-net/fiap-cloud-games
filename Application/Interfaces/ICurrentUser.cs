namespace FiapCloudGames.Application.Interfaces;

public interface ICurrentUser
{
    long? UserId { get; }
    bool IsAuthenticated { get; }
}
