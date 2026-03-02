namespace ShopDev.Persistence.Repositories
{
    using System.Threading;
    using System.Threading.Tasks;
    using ShopDev.Application.Interfaces;
    using ShopDev.Domain.Entities;
    using Microsoft.EntityFrameworkCore;
    using ShopDev.Persistence;
    public class UserFriendRepository : IUserFriendRepository
    {
        private readonly AppDbContext _db;
        public UserFriendRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<UserFriend> AddFriendRequestAsync(UserFriend userFriend, CancellationToken cancellationToken = default)
        {
            UserFriend? existingRequest = await _db.UserFriends.FirstOrDefaultAsync(uf =>
                (uf.UserId == userFriend.UserId && uf.FriendId == userFriend.FriendId) ||
                (uf.UserId == userFriend.FriendId && uf.FriendId == userFriend.UserId),
                cancellationToken);
            if (existingRequest != null)
            {
                throw new InvalidOperationException("Friend request already exists between these users.");
            }
            await _db.UserFriends.AddAsync(userFriend, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            return userFriend;
        }
        public async Task<UserFriend> AcceptFriendRequestAsync(long id, CancellationToken cancellationToken = default)
        {
            var friendRequest = await _db.UserFriends.FirstOrDefaultAsync(uf => uf.Id == id, cancellationToken);
            if (friendRequest == null)
            {
                throw new InvalidOperationException("Friend request not found.");
            }
            friendRequest.Status = true;
            _db.UserFriends.Update(friendRequest);
            await _db.SaveChangesAsync(cancellationToken);
            return friendRequest;
        }
        public async Task<bool> RemoveFriendAsync(long id, CancellationToken cancellationToken = default)
        {
            var friend = await _db.UserFriends.FirstOrDefaultAsync(uf => uf.Id == id, cancellationToken);
            if (friend == null)
            {
                return false;
            }
            friend.Status = false;
            _db.UserFriends.Update(friend);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
