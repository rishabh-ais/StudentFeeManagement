using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPages_BoilerPlate.Pages.DAL;
using System.Data;
using System.Data.SqlClient;

namespace RazorPages_BoilerPlate.Pages.Controllers
{
    public class UserAuthh : Controller
    {
        
            public int SignUp(string name,
                              string profilePic,
                              string email,
                              string dob,
                              string hashedPassword)
            {
                SqlParameter[] parameters = [
                new() { ParameterName = "@Name", Value = name },
                new() { ParameterName = "@ProfilePic", Value = (object)profilePic ?? DBNull.Value},
                new() { ParameterName = "@Email", Value = email },
                new() { ParameterName = "@DOB", Value = dob, DbType = DbType.Date },
                new() { ParameterName = "@PasswordHash", Value = hashedPassword }
                ];


                string query = "INSERT INTO Users (Name, ProfilePic, Email, DOB, PasswordHash) VALUES (@Name, @ProfilePic, @Email, @DOB, @PasswordHash)";
                return SQLHelper.ExecuteNonQuery(SQLHelper.ConnectionString(), CommandType.Text, query, parameters);

            }

            public DataSet GetUserByEmail(string email)
            {
                SqlParameter[] parameters = [
                    new() { ParameterName = "@Email", Value = email }
                ];

                string query = "SELECT UserID, Name, PasswordHash FROM Users WHERE Email = @Email";
                return SQLHelper.ExecuteDataset(SQLHelper.ConnectionString(), CommandType.Text, query, parameters);
            }


            public void UpdateLastLogin(int userId)
            {
                SqlParameter[] parameters = [
                    new() { ParameterName = "@UserID", Value = userId }
                ];

                string query = "UPDATE Users SET LastLogin = GETDATE() WHERE UserID = @UserID";
                SQLHelper.ExecuteNonQuery(SQLHelper.ConnectionString(), CommandType.Text, query, parameters);
            }


            public DataSet GetDashboard()
            {
                string query = @"SELECT 
                (SELECT COUNT(*) FROM Users) AS TotalUsers,
                (SELECT TOP 1 Name + ' | ' + CONVERT(VARCHAR, LastLogin, 100) FROM Users WHERE LastLogin IS NOT NULL ORDER BY LastLogin DESC) AS LastLoginUser,
                (SELECT TOP 1 Name + ' | ' + CONVERT(VARCHAR, CreatedAt, 100) FROM Users ORDER BY CreatedAt DESC) AS RecentRegUser;";

                return SQLHelper.ExecuteDataset(SQLHelper.ConnectionString(), CommandType.Text, query, null);
            }

            public DataSet GetAllUsers()
            {
                string query = "SELECT UserID, Name, ProfilePic, Email, DOB FROM Users ORDER BY CreatedAt DESC";
                return SQLHelper.ExecuteDataset(SQLHelper.ConnectionString(), CommandType.Text, query, null);
            }

            public DataSet GetUserById(int userId)
            {
                SqlParameter[] parameters = [
                    new() { ParameterName = "@UserID", Value = userId }
                ];

                string query = "SELECT UserID, Name, ProfilePic, Email, DOB FROM Users WHERE UserID = @UserID";
                return SQLHelper.ExecuteDataset(SQLHelper.ConnectionString(), CommandType.Text, query, parameters);
            }

            public int UpdateUser(int userId, string name, string profilePic, string email, string dob)
            {
                SqlParameter[] parameters = [
                    new() { ParameterName = "@UserID", Value = userId },
                new() { ParameterName = "@Name", Value = name },
                new() { ParameterName = "@Email", Value = email },
                new() { ParameterName = "@ProfilePic", Value = (object)profilePic ?? DBNull.Value},
                new() { ParameterName = "@DOB", Value = dob, DbType = DbType.Date }
                ];

                string query = "UPDATE Users SET Name = @Name, ProfilePic = @ProfilePic, Email = @Email, DOB = @DOB WHERE UserID = @UserID";
                return SQLHelper.ExecuteNonQuery(SQLHelper.ConnectionString(), CommandType.Text, query, parameters);
            }


            public int DeleteUser(int userId)
            {
                SqlParameter[] parameters = [
                    new() { ParameterName = "@UserID", Value = userId }
                ];

                string query = "DELETE FROM Users WHERE UserID = @UserID";
                return SQLHelper.ExecuteNonQuery(SQLHelper.ConnectionString(), CommandType.Text, query, parameters);
            }

        //internal int SignUp(string name, IFormFile? profilePicPath, string email, string v, string hashedPassword)
        //{
        //    throw new NotImplementedException();
        //}
    }
    }

