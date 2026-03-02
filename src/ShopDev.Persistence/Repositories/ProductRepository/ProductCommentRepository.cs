namespace ShopDev.Persistence.Repositories
{
    using ShopDev.Application.Interfaces;
    using ShopDev.Domain.Entities;
    using ShopDev.Persistence;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Linq;
    using ShopDev.Application.Models;
    using Amazon.Runtime;
    public class ProductCommentRepository : IProductCommentRepository
    {
        private readonly AppDbContext _db;
        public ProductCommentRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<ProductComment?> GetProductCommentByIdAsync(long id, bool isDeleted, CancellationToken cancellationToken = default)
        {
            return await _db.ProductComments
                .FirstOrDefaultAsync(c => c.Id == id && c.IsDeleted == isDeleted, cancellationToken);
        }
        public async Task<PaginationResponse<ProductComment>> GetCommentsByProductIdAsync(
            long productId,
            bool isDeleted,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var query = _db.ProductComments.AsQueryable();
            query = query.Where(c => c.ProductId == productId && c.ParentCommentId == null && c.IsDeleted == isDeleted);
            if (sortBy != null)
            {
                IOrderedQueryable<ProductComment>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);

                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.Id) : query.OrderByDescending(c => c.Id))
                            : (ascending ? ordered.ThenBy(c => c.Id) : ordered.ThenByDescending(c => c.Id));
                        break;
                    case "Left":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.Left) : query.OrderByDescending(c => c.Left))
                            : (ascending ? ordered.ThenBy(c => c.Left) : ordered.ThenByDescending(c => c.Left));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.CreatedAt) : query.OrderByDescending(c => c.CreatedAt))
                            : (ascending ? ordered.ThenBy(c => c.CreatedAt) : ordered.ThenByDescending(c => c.CreatedAt));
                        break;
                    default:
                        break;
                }
                if (ordered != null)
                {
                    query = ordered;
                }
            }
            else
            {
                query = query.OrderBy(c => c.Left);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);
            return new PaginationResponse<ProductComment>
            {
                Items = items,
                TotalItems = totalItems,
                TotalPages = totalPages,
                CurrentPage = page,
                PageSize = limit
            };
        }
        public async Task<PaginationResponse<ProductComment>> GetProductCommentsByParentIdAsync(
            long ParentCommentId,
            long productId,
            bool isDeleted,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var parentComment = await _db.ProductComments
                .FirstOrDefaultAsync(c => c.Id == ParentCommentId && c.IsDeleted == isDeleted, cancellationToken);
            if (parentComment == null)
            {
                throw new KeyNotFoundException($"Parent comment with ID {ParentCommentId} not found.");
            }
            var query = _db.ProductComments.AsQueryable();
            query = query.Where(c => c.ProductId == productId &&
                c.Left > parentComment.Left &&
                c.Right <= parentComment.Right &&
                c.IsDeleted == isDeleted);
            if (sortBy != null)
            {
                IOrderedQueryable<ProductComment>? ordered = null;
                var ascending = string.Equals(sortBy.Order, "asc", System.StringComparison.OrdinalIgnoreCase);
                switch (sortBy.Field)
                {
                    case "Id":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.Id) : query.OrderByDescending(c => c.Id))
                            : (ascending ? ordered.ThenBy(c => c.Id) : ordered.ThenByDescending(c => c.Id));
                        break;
                    case "Left":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.Left) : query.OrderByDescending(c => c.Left))
                            : (ascending ? ordered.ThenBy(c => c.Left) : ordered.ThenByDescending(c => c.Left));
                        break;
                    case "CreatedAt":
                        ordered = ordered == null
                            ? (ascending ? query.OrderBy(c => c.CreatedAt) : query.OrderByDescending(c => c.CreatedAt))
                            : (ascending ? ordered.ThenBy(c => c.CreatedAt) : ordered.ThenByDescending(c => c.CreatedAt));
                        break;
                    default:
                        break;
                }
                if (ordered != null)
                {
                    query = ordered;
                }
            }
            else
            {
                query = query.OrderBy(c => c.Left);
            }
            var totalItems = await query.CountAsync(cancellationToken);
            var items = await query
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync(cancellationToken);
            var totalPages = (int)System.Math.Ceiling((double)totalItems / limit);
            return new PaginationResponse<ProductComment>
            {
                Items = items,
                TotalItems = totalItems,
                TotalPages = totalPages,
                CurrentPage = page,
                PageSize = limit
            };
        }
        public async Task<ProductComment> AddProductCommentAsync(ProductComment comment, CancellationToken cancellationToken = default)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                if (comment.ParentCommentId.HasValue)
                {
                    var parentComment = await _db.ProductComments
                        .FirstOrDefaultAsync(c => c.Id == comment.ParentCommentId.Value, cancellationToken);
                    if (parentComment == null)
                    {
                        throw new KeyNotFoundException($"Parent comment with ID {comment.ParentCommentId.Value} not found.");
                    }
                    var rightBoundary = parentComment.Right;
                    await _db.Database.ExecuteSqlRawAsync(
                        "UPDATE ProductComments SET Right = Right + 2 WHERE Right >= {0}", rightBoundary, cancellationToken);
                    await _db.Database.ExecuteSqlRawAsync(
                        "UPDATE ProductComments SET Left = Left + 2 WHERE Left > {0}", rightBoundary, cancellationToken);
                    comment.Left = rightBoundary;
                    comment.Right = rightBoundary + 1;
                }
                else
                {
                    var maxRight = await _db.ProductComments.MaxAsync(c => (int?)c.Right, cancellationToken) ?? 0;
                    comment.Left = maxRight + 1;
                    comment.Right = maxRight + 2;
                }
                _db.ProductComments.Add(comment);
                await _db.SaveChangesAsync(cancellationToken);
                await tx.CommitAsync(cancellationToken);
                return comment;
            }
            catch
            {
                await tx.RollbackAsync(cancellationToken);
                throw;
            }
        }
        public async Task<ProductComment> UpdateProductCommentAsync(ProductComment comment, CancellationToken cancellationToken = default)
        {
            _db.ProductComments.Update(comment);
            await _db.SaveChangesAsync(cancellationToken);
            return comment;
        }
        public async Task<bool> SoftDeleteProductCommentAsync(
            long CommentId,
            ProductComment comment,
            CancellationToken cancellationToken = default)
        {
            var product = await _db.SdProducts
                 .FirstOrDefaultAsync(product => product.Id == comment.ProductId, cancellationToken);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID {comment.ProductId} not found.");
            }
            var existingComment = await _db.ProductComments
                .FirstOrDefaultAsync(c => c.Id == CommentId && c.IsDeleted == false, cancellationToken);
            if (existingComment == null)
            {
                throw new KeyNotFoundException($"Comment with ID {CommentId} not found or already");
            }
            var leftBoundary = existingComment.Left;
            var rightBoundary = existingComment.Right;
            var width = rightBoundary - leftBoundary;
            await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                await _db.ProductComments
                    .Where(c => c.Left >= leftBoundary && c.Right <= rightBoundary)
                    .ForEachAsync(c => c.IsDeleted = false, cancellationToken);
                await _db.SaveChangesAsync(cancellationToken);
                await tx.CommitAsync(cancellationToken);
                return true;
            }
            catch
            {
                await tx.RollbackAsync(cancellationToken);
                return false;
            }
        }
        public async Task<bool> DeleteProductCommentAsync(
            long CommentId,
            ProductComment comment,
            CancellationToken cancellationToken = default)
        {
            var product = await _db.SdProducts
                 .FirstOrDefaultAsync(product => product.Id == comment.ProductId, cancellationToken);
            if (product == null)
            {
                throw new KeyNotFoundException($"Product with ID {comment.ProductId} not found.");
            }
            var existingComment = await _db.ProductComments
                .FirstOrDefaultAsync(c => c.Id == CommentId && c.IsDeleted == true, cancellationToken);
            if (existingComment == null)
            {
                throw new KeyNotFoundException($"Comment with ID {CommentId} not found or already");
            }
            var leftBoundary = existingComment.Left;
            var rightBoundary = existingComment.Right;
            var width = rightBoundary - leftBoundary;
            await using var tx = await _db.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                await _db.ProductComments
                    .Where(c => c.Left >= leftBoundary && c.Right <= rightBoundary)
                    .ForEachAsync(c => _db.ProductComments.Remove(c), cancellationToken);
                await _db.SaveChangesAsync(cancellationToken);
                await tx.CommitAsync(cancellationToken);
                return true;
            }
            catch
            {
                await tx.RollbackAsync(cancellationToken);
                return false;
            }
        }
    }
}


