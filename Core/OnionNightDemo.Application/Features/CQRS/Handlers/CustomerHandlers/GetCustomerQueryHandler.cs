using Microsoft.EntityFrameworkCore;
using OnionNightDemo.Application.Features.CQRS.Results.CustomerResult;
using OnionNightDemo.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionNightDemo.Application.Features.CQRS.Handlers.CustomerHandlers
{
    public class GetCustomerQueryHandler
    {
        private readonly DemoContext _context;

        public GetCustomerQueryHandler(DemoContext context)
        {
            _context = context;
        }

        public async Task<List<GetCustomerQueryResult>> Handle()
        {
            var values = await _context.Customers.ToListAsync();
            return values.Select(x => new GetCustomerQueryResult
            {
                CustomerId = x.CustomerId,
                CustomerName = x.CustomerName,
                CustomerSurname = x.CustomerSurname,
                CustomerCity = x.CustomerCity
            }).ToList();
        }
    }
}
