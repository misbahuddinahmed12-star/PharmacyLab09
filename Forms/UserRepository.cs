using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Pharmacy.Models;
using Pharmacy.Utils;

namespace Pharmacy.Data
{
    /// <summary>All SQL about users lives in this one class (repository).</summary>
    public class UserRepository
    {
        // Returns the logged-in user, or null if the login is refused.
        // 'error' explains why the login was refused.
        public User Login(string username, string password, out string error)
        {
            error = "";
            // LEFT JOIN Customers: users who have no Customers row
            // (Admin, Owner) are still returned; their phone/city
            // columns are then NULL. A plain JOIN would hide them.
            string sql = @"SELECT u.UserId, u.FullName, u.Username, u.Email,
                                  u.Role, u.Status,
                                  c.PhoneNumber, c.City
                           FROM Users u
                           LEFT JOIN Customers c ON c.UserId = u.UserId
                           WHERE u.Username = @username
                             AND u.PasswordHash = @hash";

            using (SqlConnection con = DbHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@hash", PasswordHasher.Hash(password));
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        error = "Wrong username or password.";
                        return null;
                    }

                    string status = reader["Status"].ToString();
                    if (status == "Pending")
                    {
                        error = "Your account is waiting for Admin approval.";
                        return null;
                    }
                    if (status == "Suspended")
                    {
                        error = "Your account has been suspended. Contact the Admin.";
                        return null;
                    }

                    int id = (int)reader["UserId"];
                    string name = reader["FullName"].ToString();
                    string email = reader["Email"].ToString();
                    string role = reader["Role"].ToString();

                    // Create the right kind of object for the role (inheritance).
                    if (role == "Admin")
                        return new Admin(id, name, username, email);
                    if (role == "Owner")
                        return new Owner(id, name, username, email);

                    string phone = reader["PhoneNumber"] == DBNull.Value
                        ? "" : reader["PhoneNumber"].ToString();
                    string city = reader["City"] == DBNull.Value
                        ? "" : reader["City"].ToString();
                    return new Customer(id, name, username, email, phone, city);
                }
            }
        }

        public bool UsernameExists(string username)
        {
            object count = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Username = @username",
                new SqlParameter("@username", username));
            return (int)count > 0;
        }

        public bool EmailExists(string email)
        {
            object count = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Email = @email",
                new SqlParameter("@email", email));
            return (int)count > 0;
        }

        public bool PhoneExists(string phone)
        {
            object count = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Customers WHERE PhoneNumber = @phone",
                new SqlParameter("@phone", phone));
            return (int)count > 0;
        }

        // Customers become Active immediately.
        // Owners wait (Pending) until the Admin approves them.
        public int Register(string fullName, string username, string password,
                            string email, string role,
                            string phone, string city)
        {
            string sql = @"SET XACT_ABORT ON; BEGIN TRANSACTION;
                           INSERT INTO Users (FullName, Username, PasswordHash, Email, Role, Status)
                           VALUES (@name, @username, @hash, @email, @role, @status);
                           DECLARE @newId INT = SCOPE_IDENTITY();
                           IF @role = 'Customer'
                               INSERT INTO Customers (UserId, PhoneNumber, City)
                               VALUES (@newId, @phone, @city);
                           COMMIT TRANSACTION;
                           SELECT @newId;";

            object newId = DbHelper.ExecuteScalar(sql,
                new SqlParameter("@name", fullName),
                new SqlParameter("@username", username),
                new SqlParameter("@hash", PasswordHasher.Hash(password)),
                new SqlParameter("@email", email),
                new SqlParameter("@role", role),
                new SqlParameter("@status", role == "Owner" ? "Pending" : "Active"),
                new SqlParameter("@phone", (object)phone ?? DBNull.Value),
                new SqlParameter("@city", (object)city ?? DBNull.Value));
            return Convert.ToInt32(newId);
        }

        // Admin screen: search by name/username/email, filter by role and status.
        public DataTable GetAllUsers(string search, string roleFilter, string statusFilter)
        {
            string sql = @"SELECT UserId, FullName, Username, Email, Role, Status
                           FROM Users
                           WHERE (@search = '' OR FullName LIKE @like
                                  OR Username LIKE @like OR Email LIKE @like)
                             AND (@role = 'All Roles' OR Role = @role)
                             AND (@status = 'All Status' OR Status = @status)
                           ORDER BY Role, FullName";

            return DbHelper.ExecuteQuery(sql,
                new SqlParameter("@search", search ?? ""),
                new SqlParameter("@like", "%" + (search ?? "") + "%"),
                new SqlParameter("@role", roleFilter),
                new SqlParameter("@status", statusFilter));
        }

        // Approve / suspend / reactivate. The Admin account itself
        // can never be changed, so the platform always has an admin.
        public bool ChangeStatus(int userId, string newStatus)
        {
            int rows = DbHelper.ExecuteNonQuery(
                "UPDATE Users SET Status = @status " +
                "WHERE UserId = @id AND Role <> 'Admin'",
                new SqlParameter("@status", newStatus),
                new SqlParameter("@id", userId));
            return rows > 0;
        }
    }
}
