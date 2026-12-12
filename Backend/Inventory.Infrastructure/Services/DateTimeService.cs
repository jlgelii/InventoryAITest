using Inventory.Application.Configurations.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Services
{
    public class DateTimeService : IDateTimeService

    {
        public DateTime Now => DateTime.Now;
    }
}
