using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PAW.Models;
using PAW.DataAccess.MSSQL;
using PAW.Repositories;

namespace PAW.DataAccess.Repositories;

public interface ISupplierRepository : IRepositoryBase<Supplier>
{
}

public class SupplierRepository(ProductDbContext context) : RepositoryBase<Supplier>(context), ISupplierRepository
{
}