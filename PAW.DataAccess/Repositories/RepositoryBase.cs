using Microsoft.EntityFrameworkCore;
using PAW.DataAccess.MSSQL;

namespace PAW.Repositories;

/// <summary>
/// Interface for basic repository operations.
/// </summary>
/// <typeparam name="T">The type of entity.</typeparam>
public interface IRepositoryBase<T>
{
    /// <summary>
    /// Method that updates the entity if exists otherwise inserts a new record
    /// </summary>
    /// <param name="entity">The entity to be deleted.</param>
    /// <param name="isUpdating">The indicator that tells if I need to update or create</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task<bool> UpsertAsync(T entity, bool isUpdating);

    /// <summary>
    /// Creates a new entity asynchronously.
    /// </summary>
    /// <param name="entity">The entity to be created.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a boolean indicating success.</returns>
    Task<bool> CreateAsync(T entity);

    /// <summary>
    /// Deletes an existing entity asynchronously.
    /// </summary>
    /// <param name="entity">The entity to be deleted.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a boolean indicating success.</returns>
    Task<bool> DeleteAsync(T entity);

    /// <summary>
    /// Reads all entities of type T asynchronously.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains a collection of entities.</returns>
    Task<IEnumerable<T>> ReadAsync();

    /// <summary>
    /// Finds an entity from the list of objects
    /// </summary>
    /// <param name="id">integer</param>
    /// <returns>Entity by id</returns>
    Task<T> FindAsync(int id);

    /// <summary>
    /// Updates an existing entity asynchronously.
    /// </summary>
    /// <param name="entity">The entity to be updated.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a boolean indicating success.</returns>
    Task<bool> UpdateAsync(T entity);

    /// <summary>
    /// Updates multiple entities asynchronously.
    /// </summary>
    /// <param name="entities">The collection of entities to be updated.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a boolean indicating success.</returns>
    Task<bool> UpdateManyAsync(IEnumerable<T> entities);

    /// <summary>
    /// Checks if an entity exists asynchronously.
    /// </summary>
    /// <param name="entity">The entity to check for existence.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a boolean indicating if the entity exists.</returns>
    Task<bool> ExistsAsync(T entity);
}

/// <summary>
/// Base class for repository operations.
/// </summary>
/// <typeparam name="T">Entity type.</typeparam>
public abstract class RepositoryBase<T> : IRepositoryBase<T> where T : class
{
    private readonly ProductDbContext _context;
    protected ProductDbContext DbContext => _context;
    protected DbSet<T> DbSet;

    /// <summary>
    /// Initializes a new instance of the <see cref="RepositoryBase{T}"/> class.
    /// </summary>
    /// <param name="context">The database context, provided by dependency injection.</param>
    protected RepositoryBase(ProductDbContext context)
    {
        _context = context;
        DbSet = _context.Set<T>();
    }

    public async Task<bool> UpsertAsync(T entity, bool isUpdating)
    {
        return isUpdating
            ? await UpdateAsync(entity)
            : await CreateAsync(entity);
    }

    /// <summary>
    /// Creates an entity of type T asynchronously.
    /// </summary>
    /// <param name="entity">The entity to be saved in the database.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a boolean indicating success.</returns>
    public virtual async Task<bool> CreateAsync(T entity)
    {
        try
        {
            await _context.AddAsync(entity);
            return await SaveAsync();
        }
        catch (Exception ex)
        {
            throw new PAWException(ex);
        }
    }

    /// <summary>
    /// Updates an existing entity of type T asynchronously.
    /// </summary>
    /// <param name="entity">The entity to be updated.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a boolean indicating success.</returns>
    public async Task<bool> UpdateAsync(T entity)
    {
        try
        {
            DetachOtherInstanceWithSameKey(entity);
            _context.Update(entity);
            return await SaveAsync();
        }
        catch (Exception ex)
        {
            throw new PAWException(ex);
        }
    }

    /// <summary>
    /// Si ya hay otra instancia con la misma llave en el seguimiento de EF (por ejemplo, una
    /// cargada con FindAsync), la suelta para poder actualizar con la instancia nueva.
    /// </summary>
    private void DetachOtherInstanceWithSameKey(T entity)
    {
        var keyProps = _context.Model.FindEntityType(typeof(T))!.FindPrimaryKey()!.Properties;
        var entry = _context.Entry(entity);
        var other = _context.ChangeTracker.Entries<T>().FirstOrDefault(e =>
            !ReferenceEquals(e.Entity, entity) &&
            keyProps.All(k => Equals(e.Property(k.Name).CurrentValue, entry.Property(k.Name).CurrentValue)));
        if (other != null)
        {
            other.State = EntityState.Detached;
        }
    }

    /// <summary>
    /// Updates multiple entities of type T asynchronously.
    /// </summary>
    /// <param name="entities">The collection of entities to be updated.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a boolean indicating success.</returns>
    public async Task<bool> UpdateManyAsync(IEnumerable<T> entities)
    {
        try
        {
            _context.UpdateRange(entities);
            return await SaveAsync();
        }
        catch (Exception ex)
        {
            throw new PAWException(ex);
        }
    }

    /// <summary>
    /// Deletes an entity of type T asynchronously.
    /// </summary>
    /// <param name="entity">The entity to be deleted.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a boolean indicating success.</returns>
    public async Task<bool> DeleteAsync(T entity)
    {
        try
        {
            _context.Remove(entity);
            return await SaveAsync();
        }
        catch (Exception ex)
        {
            throw new PAWException(ex);
        }
    }

    /// <summary>
    /// Reads all entities of type T asynchronously.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains a collection of entities.</returns>
    public async Task<IEnumerable<T>> ReadAsync()
    {
        try
        {
            return await _context.Set<T>().ToListAsync();
        }
        catch (Exception ex)
        {
            throw new PAWException(ex);
        }
    }

    /// <summary>
    /// Reads an entity of type T asynchronously.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains a collection of entities.</returns>
    public async Task<T> FindAsync(int id)
    {
        try
        {
            // La llave puede ser int, decimal, etc.: convertimos el id al tipo real de la llave
            var keyType = _context.Model.FindEntityType(typeof(T))!.FindPrimaryKey()!.Properties[0].ClrType;
            var key = Convert.ChangeType(id, Nullable.GetUnderlyingType(keyType) ?? keyType);
            return await _context.Set<T>().FindAsync(key);
        }
        catch (Exception ex)
        {
            throw new PAWException(ex);
        }
    }

    /// <summary>
    /// Checks if an entity of type T exists asynchronously.
    /// </summary>
    /// <param name="entity">The entity to check for existence.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a boolean indicating if the entity exists.</returns>
    public async Task<bool> ExistsAsync(T entity)
    {
        try
        {
            // Busca por llave primaria: no trae la tabla completa a memoria
            var keyProps = _context.Model.FindEntityType(typeof(T))!.FindPrimaryKey()!.Properties;
            var entry = _context.Entry(entity);
            var keyValues = keyProps.Select(k => entry.Property(k.Name).CurrentValue).ToArray();
            return await _context.Set<T>().FindAsync(keyValues) != null;
        }
        catch (Exception ex)
        {
            throw new PAWException(ex);
        }
    }

    /// <summary>
    /// Saves changes to the database asynchronously.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains a boolean indicating success.</returns>
    protected async Task<bool> SaveAsync()
    {
        var result = await _context.SaveChangesAsync();
        return result > 0;
    }

    public virtual async Task<object> GetData()
    {
        //llame suppliers y products
        await System.Threading.Tasks.Task.Run(() => { });
        return null;
    }
}
