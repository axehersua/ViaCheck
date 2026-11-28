using SQLite;
using ViaCheck.Models;

namespace ViaCheck.Services;

// CONTRATO del acceso a datos (CRUD de escenarios)
public interface IDatabaseService
{
    Task<List<Escenario>> ObtenerTodosAsync();
    Task<Escenario?> ObtenerPorIdAsync(int id);
    Task<int> GuardarAsync(Escenario escenario);
    Task<int> EliminarAsync(Escenario escenario);
}

// Implementación con sqlite-net-pcl
public class DatabaseService : IDatabaseService
{
    private const string NombreArchivo = "viacheck.db3";
    private SQLiteAsyncConnection? _db;

    // Abre la conexión una sola vez y crea la tabla si no existe
    private async Task<SQLiteAsyncConnection> ConexionAsync()
    {
        if (_db is not null)
            return _db;

        string ruta = Path.Combine(FileSystem.AppDataDirectory, NombreArchivo);
        _db = new SQLiteAsyncConnection(ruta,
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

        await _db.CreateTableAsync<Escenario>();
        return _db;
    }

    // READ: todos los escenarios, del más reciente al más antiguo
    public async Task<List<Escenario>> ObtenerTodosAsync()
    {
        var db = await ConexionAsync();
        return await db.Table<Escenario>().OrderByDescending(e => e.FechaCreacion).ToListAsync();
    }

    // READ: un escenario por su Id
    public async Task<Escenario?> ObtenerPorIdAsync(int id)
    {
        var db = await ConexionAsync();
        return await db.Table<Escenario>().Where(e => e.Id == id).FirstOrDefaultAsync();
    }

    // CREATE / UPDATE
    public async Task<int> GuardarAsync(Escenario escenario)
    {
        var db = await ConexionAsync();
        return escenario.Id != 0
            ? await db.UpdateAsync(escenario)
            : await db.InsertAsync(escenario);
    }

    // DELETE
    public async Task<int> EliminarAsync(Escenario escenario)
    {
        var db = await ConexionAsync();
        return await db.DeleteAsync(escenario);
    }
}
