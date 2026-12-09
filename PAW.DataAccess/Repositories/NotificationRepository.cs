using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PAW.Models;
using PAW.DataAccess.MSSQL;
using PAW.Repositories;

namespace PAW.DataAccess.Repositories;

public interface INotificationRepository : IRepositoryBase<Notification>
{
}

public class NotificationRepository(ProductDbContext context) : RepositoryBase<Notification>(context), INotificationRepository
{
}