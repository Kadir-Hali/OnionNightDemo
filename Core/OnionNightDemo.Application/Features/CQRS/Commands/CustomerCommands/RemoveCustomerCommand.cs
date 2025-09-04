using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionNightDemo.Application.Features.CQRS.Commands.CustomerCommands
{
    public class RemoveCustomerCommand
    {
        public int CustomerId { get; set; }

        public RemoveCustomerCommand(int customerId)
        {
            CustomerId = customerId;
        }
    }
}
