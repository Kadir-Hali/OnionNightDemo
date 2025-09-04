using OnionNightDemo.Application.Features.CQRS.Commands.CustomerCommands;
using OnionNightDemo.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionNightDemo.Application.Features.CQRS.Handlers.CustomerHandlers
{
    public class UpdateCustomerCommandHandler
    {
        private readonly DemoContext _context;

        public UpdateCustomerCommandHandler(DemoContext context)
        {
            _context = context;
        }

        public async Task Handle(UpdateCustomerCommand command)
        {
            var value = await _context.Customers.FindAsync(command.CustomerId);
            value.CustomerName = command.CustomerName;
            value.CustomerSurname = command.CustomerSurname;
            value.CustomerCity = command.CustomerCity;
            await _context.SaveChangesAsync();
        }
    }
}
