using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PAW.DataAccess.MSSQL;
using PAW.Repositories;
using PawTask = PAW.Models.Task;

namespace PAW.DataAccess.Repositories;

public interface IPawTaskRepository : IRepositoryBase<PawTask>
{
}

public class PawTaskRepository(ProductDbContext context) : RepositoryBase<PawTask>(context), IPawTaskRepository
{
}