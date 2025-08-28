using OnionNightDemo.Application.Features.CQRS.Queries.ProductQueries;
using OnionNightDemo.Application.Features.CQRS.Results.ProductResult;
using OnionNightDemo.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionNightDemo.Application.Features.CQRS.Handlers.ProductHandlers
{
    public class GetProductByIdQueryHandler
    {
        private readonly DemoContext _context;
        public GetProductByIdQueryHandler(DemoContext context)
        {
            _context = context;
        }
        public async Task<GetProductByIdQueryResult> Handle(GetProductByIdQuery query)
        {
            var x = await _context.Products.FindAsync(query.ProductId);
            return new GetProductByIdQueryResult
            {
                ProductId = x.ProductId,
                ProductName = x.ProductName,
                ProductPrice = x.ProductPrice,
                ProductStock = x.ProductStock
            };
        }
    }
}
