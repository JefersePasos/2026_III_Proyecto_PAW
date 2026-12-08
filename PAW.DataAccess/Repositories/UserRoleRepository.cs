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
    Task<bool> UpsertAsync(UserRole entity, bool isUpdating);
    Task<bool> CreateAsync(UserRole entity);
    Task<bool> DeleteAsync(UserRole entity);
    Task<IEnumerable<UserRole>> ReadAsync();
    Task<UserRole> FindAsync(int id);
    Task<bool> UpdateAsync(UserRole entity);
    Task<bool> UpdateManyAsync(IEnumerable<UserRole> entities);
    Task<bool> ExistsAsync(UserRole entity);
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