using OnionNightDemo.Application.Features.CQRS.Queries.CustomerQueries;
using OnionNightDemo.Application.Features.CQRS.Results.CustomerResult;
using OnionNightDemo.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionNightDemo.Application.Features.CQRS.Handlers.CustomerHandlers
{
    public class GetCustomerByIdQueryHandler
    {
        private readonly DemoContext _context;

        public GetCustomerByIdQueryHandler(DemoContext context)
        {
            _context = context;
        }

        public async Task<GetCustomerByIdQueryResult> Handle(GetCustomerByIdQuery query)
        {
            var value = await _context.Customers.FindAsync(query.CustomerId);
            return new GetCustomerByIdQueryResult
            {
                CustomerId = value.CustomerId,
                CustomerName = value.CustomerName,
                CustomerSurname = value.CustomerSurname,
                CustomerCity = value.CustomerCity
            };
        }
    }
}
