using OnionNightDemo.Application.Features.CQRS.Commands.CustomerCommands;
using OnionNightDemo.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionNightDemo.Application.Features.CQRS.Handlers.CustomerHandlers
{
    public class RemoveCustomerCommandHandler
    {
        private readonly DemoContext _context;
        public RemoveCustomerCommandHandler(DemoContext context)
        {
            _context = context;
        }
        public async Task Handle(RemoveCustomerCommand command)
        {
            var value = await _context.Customers.FindAsync(command.CustomerId);
            _context.Customers.Remove(value);
            await _context.SaveChangesAsync();
        }
    }
}
