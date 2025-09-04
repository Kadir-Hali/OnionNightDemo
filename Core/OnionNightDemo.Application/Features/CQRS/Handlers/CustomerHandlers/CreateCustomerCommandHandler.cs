using OnionNightDemo.Application.Features.CQRS.Commands.CustomerCommands;
using OnionNightDemo.Domain.Entities;
using OnionNightDemo.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionNightDemo.Application.Features.CQRS.Handlers.CustomerHandlers
{
    public class CreateCustomerCommandHandler
    {
        private readonly DemoContext _context;

        public CreateCustomerCommandHandler(DemoContext context)
        {
            _context = context;
        }

        public async Task Handle(CreateCustomerCommand command)
            {
            await _context.Customers.AddAsync(new Customer
            {
                CustomerName = command.CustomerName,
                CustomerSurname = command.CustomerSurname,
                CustomerCity = command.CustomerCity
            });
            await _context.SaveChangesAsync();
        }
    }
}
