using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartWings.Domain;

namespace SmartWings.Infrastructure.Contracts
{
    public interface INotificationContract
    {
        Task SaveNotificationAsync(Notification notification);
    }
}
