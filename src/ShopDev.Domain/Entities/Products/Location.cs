namespace ShopDev.Domain.Entities
{
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System;
    using System.ComponentModel;
    using Microsoft.EntityFrameworkCore;
    public class Location
    {
        public long Id { get; set; }
        [MaxLength(200)]
        [Required]
        public string Name { get; set; } = string.Empty;
        [MaxLength(200)]
        public string? Slug
        {
            get; set;
        }
        [Required]
        public string Country
        {
            get; set;
        } = string.Empty;

        public string? State
        {
            get; set;
        }

        public string? City
        {
            get; set;
        }

        public string? Address
        {
            get; set;
        }
        [Precision(18, 4)]
        public decimal? Lat
        {
            get; set;
        }
        [Precision(18, 4)]
        public decimal? Lng
        {
            get; set;
        }

        public bool IsActive
        {
            get; set;
        } = true;

        public List<ProductLocation> ProductLocations { get; set; } = new();

        public DateTime CreatedAt
        {
            get; set;
        }

        public DateTime UpdatedAt
        {   
            get; set;
        }
    }
}
