using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Xml.Serialization;
using UserLoginSQLite.Models;
using Microsoft.Data.Sqlite;

namespace UserLoginSQLite.Controllers
{
    public class DataHandler
    {
        private string dbPath;

        public ObservableCollection<User> Users { get; set; } = new();

        public DataHandler()
        {
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var projectDir = Directory.GetParent(baseDir).Parent.Parent.Parent.FullName;

            dbPath = Path.Combine(projectDir, "Data", "users.db");

            InitDatabase();
            LoadUsers();
        }

        private void InitDatabase()
        {
            using var connection = new SqliteConnection($"Data Source={dbPath}");
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText =
            @"
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY,
                Name TEXT NOT NULL,
                Password TEXT NOT NULL,
                IsAdmin INTEGER NOT NULL
            );
            ";
            command.ExecuteNonQuery();
        }

        private void LoadUsers()
        {
            Users.Clear();

            using var connection = new SqliteConnection($"Data Source={dbPath}");
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, Password, IsAdmin FROM Users";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var id = reader.GetInt32(0);
                var name = reader.GetString(1);
                var pass = reader.GetString(2);
                var isAdmin = reader.GetInt32(3);

                if (isAdmin == 1)
                    Users.Add(new Admin(id, name, pass));
                else
                    Users.Add(new User(id, name, pass));
            }

            // pokud DB prázdná → vytvoř admina
            if (Users.Count == 0)
            {
                AddNewUser("admin", PasswordHelper.Hash("admin"), true);
            }
        }

        public void AddNewUser(string name, string passwd, bool isAdmin = false)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(passwd))
                return;

            using var connection = new SqliteConnection($"Data Source={dbPath}");
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText =
            @"
            INSERT INTO Users (Name, Password, IsAdmin)
            VALUES ($name, $pass, $admin);
            ";
            command.Parameters.AddWithValue("$name", name);
            command.Parameters.AddWithValue("$pass", passwd);
            command.Parameters.AddWithValue("$admin", isAdmin ? 1 : 0);

            command.ExecuteNonQuery();

            LoadUsers();
        }

        public void RemoveUser(User user)
        {
            using var connection = new SqliteConnection($"Data Source={dbPath}");
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Users WHERE Id = $id";
            command.Parameters.AddWithValue("$id", user.Id);

            command.ExecuteNonQuery();

            LoadUsers();
        }

        public void ResetPass(User user, string passwdHash)
        {
            using var connection = new SqliteConnection($"Data Source={dbPath}");
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText =
            "UPDATE Users SET Password = $pass WHERE Id = $id";

            command.Parameters.AddWithValue("$pass", passwdHash);
            command.Parameters.AddWithValue("$id", user.Id);

            command.ExecuteNonQuery();

            LoadUsers();
        }

        public User Login(string username, string passwd)
        {
            var user = Users.FirstOrDefault(u => u.Name == username);
            if (user == null) return null;

            return user.CheckPasswd(passwd) ? user : null;
        }

    }
}
