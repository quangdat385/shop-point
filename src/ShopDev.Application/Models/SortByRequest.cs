namespace ShopDev.Application.Models
{
    /// <summary>
    /// Represents a request to sort items by a specific field and order.
    /// </summary>
    public class SortByRequest
    {
        /// <summary>
        /// Gets or sets the field by which to sort.
        /// </summary>
        public string? Field { get; set; } =null;
        /// <summary>
        /// Gets or sets the order of sorting: "asc" for ascending, "desc" for descending.
        /// </summary>
        public string? Order { get; set; } = "asc";
    }
}
