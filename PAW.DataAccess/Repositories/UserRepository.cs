using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PAW.Models;
using PAW.DataAccess.MSSQL;
using PAW.Repositories;

namespace PAW.DataAccess.Repositories;

public interface IUserRepository : IRepositoryBase<User>
{
}

public class UserRepository(ProductDbContext context) : RepositoryBase<User>(context), IUserRepository
{
}