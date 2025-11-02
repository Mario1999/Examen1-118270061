using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;
using Examen1_118270061.Models;

namespace Examen1_118270061.Data
{
    public class EmpleadoRepository
    {
        private readonly SQLiteAsyncConnection _db;

        public EmpleadoRepository(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);
        }

        public async Task InitAsync()
        {
            await _db.CreateTableAsync<Empleado>();
        }

        public Task<List<Empleado>> GetAllAsync()
        {
            return _db.Table<Empleado>()
                      .OrderByDescending(e => e.Fecha_Ingreso)
                      .ToListAsync();
        }

        public async Task<Empleado?> GetByIdAsync(int id)
        {
            return await _db.Table<Empleado>().FirstOrDefaultAsync(e => e.Id == id);
        }

        public Task<int> InsertAsync(Empleado empleado) => _db.InsertAsync(empleado);
        public Task<int> UpdateAsync(Empleado empleado) => _db.UpdateAsync(empleado);
        public Task<int> DeleteAsync(Empleado empleado) => _db.DeleteAsync(empleado);
    }
}
