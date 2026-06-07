using System;
using System.Data;
using System.Data.SqlClient;
using DecodeVaultApp.Data;

namespace DecodeVaultApp.Services
{
    public class CustomerService
    {
        public bool CreateCustomer(string fullName, string email)
        {
            using (SqlConnection conn = DatabaseManager.GetConnection())
            {
                string query = "INSERT INTO Customers (FullName, Email) VALUES (@FullName, @Email)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@Email", email);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public DataTable GetAllCustomers()
        {
            DataTable dataTable = new DataTable();
            using (SqlConnection conn = DatabaseManager.GetConnection())
            {
                string query = "SELECT CustomerID, FullName, Email FROM Customers";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dataTable.Load(reader);
                    }
                }
            }
            return dataTable;
        }

        public bool UpdateCustomer(int customerId, string newFullName, string newEmail)
        {
            using (SqlConnection conn = DatabaseManager.GetConnection())
            {
                string query = "UPDATE Customers SET FullName = @FullName, Email = @Email WHERE CustomerID = @CustomerID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);
                    cmd.Parameters.AddWithValue("@FullName", newFullName);
                    cmd.Parameters.AddWithValue("@Email", newEmail);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool DeleteCustomer(int customerId)
        {
            using (SqlConnection conn = DatabaseManager.GetConnection())
            {
                string query = "DELETE FROM Customers WHERE CustomerID = @CustomerID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}