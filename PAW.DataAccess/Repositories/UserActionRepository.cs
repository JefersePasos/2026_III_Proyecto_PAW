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

public interface IUserActionRepository : IRepositoryBase<UserAction>
{
    Task<bool> UpsertAsync(UserAction entity, bool isUpdating);
    Task<bool> CreateAsync(UserAction entity);
    Task<bool> DeleteAsync(UserAction entity);
    Task<IEnumerable<UserAction>> ReadAsync();
    Task<UserAction> FindAsync(int id);
    Task<bool> UpdateAsync(UserAction entity);
    Task<bool> UpdateManyAsync(IEnumerable<UserAction> entities);
    Task<bool> ExistsAsync(UserAction entity);
}

public class UserActionRepository(ProductDbContext context) : RepositoryBase<UserAction>(context), IUserActionRepository
{
    // La columna Id no es identity en la BD, asi que se calcula aqui al crear
    public override async Task<bool> CreateAsync(UserAction entity)
    {
        if (entity.Id == 0)
        {
            var maxId = await DbContext.UserActions.MaxAsync(x => (decimal?)x.Id) ?? 0;
            entity.Id = maxId + 1;
        }
        return await base.CreateAsync(entity);
    }
}