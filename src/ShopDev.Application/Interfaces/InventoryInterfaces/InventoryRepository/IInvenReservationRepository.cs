namespace ShopDev.Application.Interfaces
{
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using System;
    using ShopDev.Application.Models;   
    using ShopDev.Domain.Entities;
    public interface IInvenReservationRepository
    {
        Task<InvenReservation?> GetInvenReservationByIdAsync(long invenReservationId, CancellationToken cancellationToken = default);
        Task<InvenReservation?> CheckInvenReservationExist(long invenReservationId, CancellationToken cancellationToken = default);
        Task<InvenReservation?> GetInvenReservationByCartIdAsync(long cartId, CancellationToken cancellationToken = default);
        Task<PaginationResponse<InvenReservation>> GetInvenReservationsByInventoryIdAsync(
            long inventoryId,
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<PaginationResponse<InvenReservation>> GetAllInvenReservationAsync(
            SortByRequest sortBy,
            int page,
            int limit,
            CancellationToken cancellationToken = default);
        Task<InvenReservation> CreateInvenReservationAsync(InvenReservation invenReservation, CancellationToken cancellationToken = default);
        Task<InvenReservation> UpdateInvenReservationAsync(InvenReservation invenReservation, CancellationToken cancellationToken = default);
        Task<bool> DeleteInvenReservationAsync(long invenReservationId, CancellationToken cancellationToken = default);
    }
}
