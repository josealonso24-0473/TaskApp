using SQLite;
using TaskApp.Models;

namespace TaskApp.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;
        private readonly string _dbPath;

        public DatabaseService()
        {
            _dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "tasks.db3"
            );
        }

        private async Task InitAsync()
        {
            if (_database is not null) return;

            _database = new SQLiteAsyncConnection(_dbPath,
                SQLiteOpenFlags.ReadWrite |
                SQLiteOpenFlags.Create |
                SQLiteOpenFlags.SharedCache);

            await _database.CreateTableAsync<TaskItem>();
        }

        // ── CREATE ──────────────────────────────────────────
        public async Task<int> AddTaskAsync(TaskItem task)
        {
            await InitAsync();
            task.CreatedAt = DateTime.Now;
            return await _database!.InsertAsync(task);
        }

        // ── READ ─────────────────────────────────────────────
        public async Task<List<TaskItem>> GetAllTasksAsync()
        {
            await InitAsync();
            return await _database!.Table<TaskItem>()
                                   .OrderByDescending(t => t.CreatedAt)
                                   .ToListAsync();
        }

        public async Task<TaskItem?> GetTaskByIdAsync(int id)
        {
            await InitAsync();
            return await _database!.Table<TaskItem>()
                                   .Where(t => t.Id == id)
                                   .FirstOrDefaultAsync();
        }

        // ── UPDATE ───────────────────────────────────────────
        public async Task<int> UpdateTaskAsync(TaskItem task)
        {
            await InitAsync();
            task.UpdatedAt = DateTime.Now;
            return await _database!.UpdateAsync(task);
        }

        // ── DELETE ───────────────────────────────────────────
        public async Task<int> DeleteTaskAsync(TaskItem task)
        {
            await InitAsync();
            return await _database!.DeleteAsync(task);
        }

        public async Task<int> DeleteTaskByIdAsync(int id)
        {
            await InitAsync();
            return await _database!.DeleteAsync<TaskItem>(id);
        }
    }
}
