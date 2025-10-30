using System.Data.SqlClient;
using VulnerableECommerce.Models;

namespace VulnerableECommerce {
    public class VulnerableDb {
        private readonly string _connectionString = "Server=localhost;Database=VulnerableECommerce;User Id=sa;Password=Your_password123;"; // Hardcoded secret

        public List<Product> GetProducts(string search) {
            var products = new List<Product>();
            using (var conn = new SqlConnection(_connectionString)) {
                conn.Open();
                // SQL Injection vulnerability
                var cmd = new SqlCommand($"SELECT * FROM Products WHERE Name LIKE '%{search}%'", conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read()) {
                    products.Add(new Product {
                        Id = (int)reader["Id"],
                        Name = reader["Name"].ToString(),
                        Description = reader["Description"].ToString(),
                        Price = (decimal)reader["Price"]
                    });
                }
            }
            return products;
        }

        public void AddUser(User user) {
            using (var conn = new SqlConnection(_connectionString)) {
                conn.Open();
                // No password hashing, plain text storage
                var cmd = new SqlCommand($"INSERT INTO Users (Username, Password, Role) VALUES ('{user.Username}', '{user.Password}', '{user.Role}')", conn);
                cmd.ExecuteNonQuery();
            }
        }

        public User GetUser(string username) {
            using (var conn = new SqlConnection(_connectionString)) {
                conn.Open();
                // SQL Injection vulnerability
                var cmd = new SqlCommand($"SELECT * FROM Users WHERE Username = '{username}'", conn);
                var reader = cmd.ExecuteReader();
                if (reader.Read()) {
                    return new User {
                        Id = (int)reader["Id"],
                        Username = reader["Username"].ToString(),
                        Password = reader["Password"].ToString(),
                        Role = reader["Role"].ToString()
                    };
                }
            }
            return null;
        }

        public List<User> GetAllUsers() {
            var users = new List<User>();
            using (var conn = new SqlConnection(_connectionString)) {
                conn.Open();
                // SQL Injection vulnerability
                var cmd = new SqlCommand("SELECT * FROM Users", conn);
                var reader = cmd.ExecuteReader();
                while (reader.Read()) {
                    users.Add(new User {
                        Id = (int)reader["Id"],
                        Username = reader["Username"].ToString(),
                        Password = reader["Password"].ToString(),
                        Role = reader["Role"].ToString()
                    });
                }
            }
            return users;
        }
    }
}
