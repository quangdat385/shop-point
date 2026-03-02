namespace ShopDev.Application.Mapper
{
    using ShopDev.Application.Models;
    using ShopDev.Domain.Entities;
    using System.Collections.Generic;
    using System.Linq;
    public class ToCustomerResponseMapper
    {
        public static CustomerResponse ToCustomerResponse(Customer customer)
        {
    
            return new CustomerResponse
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                Address = customer.Address,
                FullName = customer.FullName,
                UserId = customer.UserId,
                CreatedAt = customer.CreatedAt!= default ? customer.CreatedAt : null,
                UpdatedAt = customer.UpdatedAt!= default ? customer.UpdatedAt : null,
            };
        }
        public static List<CustomerResponse> ToListCustomerResponse(List<Customer> customers)
        {
            var customerResponses = new List<CustomerResponse>();
            foreach (var customer in customers)
            {
                customerResponses.Add(ToCustomerResponse(customer));
            }
            return customerResponses;
        }
    }
}
