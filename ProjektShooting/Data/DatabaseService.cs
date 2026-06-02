using SQLite;
using ProjektShooting.Models;

namespace ProjektShooting.Data
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _db;

        async Task Init()
        {
            if (_db != null)
                return;

            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "ShootingData.db");

            _db = new SQLiteAsyncConnection(databasePath);

            await _db.CreateTableAsync<Trening>();
        }

        public async Task<List<Trening>> PobierzTreningiAsync()
        {
            await Init();
            return await _db.Table<Trening>().ToListAsync();
        }

        public async Task<int> ZapiszTreningAsync(Trening trening)
        {
            await Init();
            if (trening.Id != 0)
            {
                return await _db.UpdateAsync(trening);
            }
            else
            {
                return await _db.InsertAsync(trening);
            }
        }
        public async Task<int> UsunTreningAsync(Trening trening)
        {
            await Init();
            return await _db.DeleteAsync(trening);
        }
        public async Task WyczyscBazeAsync()
        {
            await Init();
            await _db.DeleteAllAsync<Trening>();
        }
    }
}