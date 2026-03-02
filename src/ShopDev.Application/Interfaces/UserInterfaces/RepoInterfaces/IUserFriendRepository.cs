namespace ShopDev.Application.Interfaces
{
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Domain.Entities;
    public interface IUserFriendRepository
    {
        Task<UserFriend> AddFriendRequestAsync(UserFriend userFriend, CancellationToken cancellationToken = default);
        Task<UserFriend> AcceptFriendRequestAsync(long id, CancellationToken cancellationToken = default);
        Task<bool> RemoveFriendAsync(long id, CancellationToken cancellationToken = default);
    }
}
