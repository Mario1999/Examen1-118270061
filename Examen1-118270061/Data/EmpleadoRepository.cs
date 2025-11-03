using SQLite;
using Examen1_118270061.Models;

namespace Examen1_118270061.Data;

public class EmpleadoRepository
{
    private SQLiteAsyncConnection? _db;

    public async Task InitAsync()
    {
        if (_db != null) return;
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "empleados.db3");
        _db = new SQLiteAsyncConnection(dbPath);
        await _db.CreateTableAsync<Empleado>();
    }

    private SQLiteAsyncConnection GetDb()
    {
        if (_db == null) throw new InvalidOperationException("DB no inicializada");
        return _db;
    }

    public Task<List<Empleado>> GetAllAsync()
        => GetDb().Table<Empleado>().OrderBy(e => e.Nombre).ToListAsync();

    public Task<Empleado?> GetByIdAsync(string id)
    {
        return _db.Table<Empleado>().FirstOrDefaultAsync(e => e.Id == id);
    }


    public Task<int> InsertAsync(Empleado e) => GetDb().InsertAsync(e);
    public Task<int> UpdateAsync(Empleado e) => GetDb().UpdateAsync(e);
    public Task<int> DeleteByIdAsync(string id)
        => GetDb().ExecuteAsync("DELETE FROM Empleado WHERE Id = ?", id);


}
