using SQLite;
using System.Threading.Tasks;

namespace ahma
{
    // to store user login details
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class DatabaseHelper
    {
        private readonly SQLiteAsyncConnection _database;

        public DatabaseHelper(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<User>().Wait();
        }

        public Task<int> RegisterUser(User user)
        {
            return _database.InsertAsync(user);
        }

        public Task<User> LoginUser(string email, string password)
        {
            return _database.Table<User>().Where(u => u.Email == email && u.Password == password).FirstOrDefaultAsync();
        }
    }
}
