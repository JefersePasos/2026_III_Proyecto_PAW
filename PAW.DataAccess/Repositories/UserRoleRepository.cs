using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PAW.Models;
using PAW.DataAccess.MSSQL;
using PAW.Repositories;

namespace PAW.DataAccess.Repositories;

public interface IUserRoleRepository : IRepositoryBase<UserRole>
{
}

public class UserRoleRepository(ProductDbContext context) : RepositoryBase<UserRole>(context), IUserRoleRepository
{
    // La columna Id no es identity en la BD, asi que se calcula aqui al crear
    public override async Task<bool> CreateAsync(UserRole entity)
    {
        if (entity.Id == 0)
        {
            var maxId = await DbContext.UserRoles.MaxAsync(x => (decimal?)x.Id) ?? 0;
            entity.Id = maxId + 1;
        }
        return await base.CreateAsync(entity);
    }
}