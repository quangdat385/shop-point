namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Linq;
    public class ToAddressResponseMapper
    {
        public static AddressResponse ToAddressResponse(Address address)
        {
    
            return new AddressResponse
            {
                Id =  address.Id,
                UserId =  address.UserId,
                Street =  address.Street,
                Ward =  address.Ward,
                District =  address.District != null ? address.District : null,
                City =  address.City,
                Country =  address.Country,
                PostalCode =  address.PostalCode,
                CreatedAt = address.CreatedAt!= default ? address.CreatedAt : null,
                UpdatedAt = address.UpdatedAt!= default ? address.UpdatedAt : null,
            };
        }
        public static List<AddressResponse> ToListAddressResponse(List<Address> addresses)
        {
            var addressResponses = new List<AddressResponse>();
            foreach (var address in addresses)
            {
                addressResponses.Add(ToAddressResponse(address));
            }
            return addressResponses;
        }
    }
}
