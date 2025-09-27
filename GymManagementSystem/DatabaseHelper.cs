using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem
{
    internal class DatabaseHelper
    {
        private string connString = "server=localhost;uid=root;pwd=gian123;database=gym";

       
        public int InsertPerson(string fname, string lname, string gender, string dob, long mobile, string email)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string sql = "INSERT INTO person (firstname, lastname, gender, date_of_birth, mobile, email) " +
                                 "VALUES (@fname, @lname, @gender, @dob, @mobile, @Email)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@fname", fname);
                        cmd.Parameters.AddWithValue("@lname", lname);
                        cmd.Parameters.AddWithValue("@gender", gender);
                        cmd.Parameters.AddWithValue("@dob", dob);
                        cmd.Parameters.AddWithValue("@mobile", mobile);
                        cmd.Parameters.AddWithValue("@Email", email);

                        cmd.ExecuteNonQuery();
                    }

                   
                    string getPersonIdQuery = "SELECT LAST_INSERT_ID()";
                    MySqlCommand getPersonIdCmd = new MySqlCommand(getPersonIdQuery, conn);
                    return Convert.ToInt32(getPersonIdCmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while inserting into the person table: {ex.Message}");
                return -1;  
            }
        }

        
        public int InsertAddress(int personId, string province, string city, string street)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string sql = "INSERT INTO address (person_id, province, city, street) " +
                                 "VALUES (@personId, @province, @city, @street)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@personId", personId);
                        cmd.Parameters.AddWithValue("@province", province);
                        cmd.Parameters.AddWithValue("@city", city);
                        cmd.Parameters.AddWithValue("@street", street);

                        cmd.ExecuteNonQuery();
                    }

                    
                    string getAddressIdQuery = "SELECT LAST_INSERT_ID()";
                    MySqlCommand getAddressIdCmd = new MySqlCommand(getAddressIdQuery, conn);
                    return Convert.ToInt32(getAddressIdCmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while inserting into the address table: {ex.Message}");
                return -1;  
            }
        }

        
        public int InsertGymtime(int personId, string gymStart, string gymEnd)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string sql = "INSERT INTO gymtime (person_id, gym_start, gym_end) " +
                                 "VALUES (@personId, @gymStart, @gymEnd)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@personId", personId);
                        cmd.Parameters.AddWithValue("@gymStart", gymStart);
                        cmd.Parameters.AddWithValue("@gymEnd", gymEnd);

                        cmd.ExecuteNonQuery();
                    }

               
                    string getGymtimeIdQuery = "SELECT LAST_INSERT_ID()";
                    MySqlCommand getGymtimeIdCmd = new MySqlCommand(getGymtimeIdQuery, conn);
                    return Convert.ToInt32(getGymtimeIdCmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while inserting into the gymtime table: {ex.Message}");
                return -1; 
            }
        }

        
        public void InsertMember(int personId, int gymtimeId, string membership)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string sql = "INSERT INTO member (person_id, gymtime_id, membership) " +
                                 "VALUES (@personId, @gymtimeId, @membership)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@personId", personId);
                        cmd.Parameters.AddWithValue("@gymtimeId", gymtimeId);
                        cmd.Parameters.AddWithValue("@membership", membership);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while inserting into the member table: {ex.Message}");
            }
        }

        // Method to insert into the staff table (optional, depending on usage)
        /* public void InsertStaff(int personId, string province, string city)
         {
             try
             {
                 using (MySqlConnection conn = new MySqlConnection(connString))
                 {
                     conn.Open();
                     string sql = "INSERT INTO staaaff (person_id, province, city) " +
                                  "VALUES (@personId, @province, @city)";

                     using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                     {
                         cmd.Parameters.AddWithValue("@personId", personId);
                         cmd.Parameters.AddWithValue("@province", province);
                         cmd.Parameters.AddWithValue("@city", city);

                         cmd.ExecuteNonQuery();
                     }
                 }
             }
             catch (Exception ex)
             {
                 MessageBox.Show($"An error occurred while inserting into the staff table: {ex.Message}");
             } */
        //}



    }
}
