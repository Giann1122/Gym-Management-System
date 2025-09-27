using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GymManagementSystem
{
    public partial class SearchandDeleteStaff : Form
    {
        public SearchandDeleteStaff()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
           
            string connstring = "server=localhost;uid=root;pwd=gian123;database=gym";

           
            string idStaffText = txtSearch.Text.Trim();

           
            if (string.IsNullOrEmpty(idStaffText) || !int.TryParse(idStaffText, out int idStaff))
            {
                MessageBox.Show("Please enter a valid numeric Staff ID.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                
                using (MySqlConnection conn = new MySqlConnection(connstring))
                {
                    conn.Open();

                 
                    string sql = @"
                    SELECT 
                        s.idstaaff AS StaffID,
                        p.idperson AS PersonID,
                        p.firstname AS FirstName,
                        p.lastname AS LastName,
                        p.gender AS Gender,
                        p.date_of_birth AS DateOfBirth,
                        p.mobile AS Mobile,
                        p.email AS Email,
                        a.street AS Street,
                        a.city AS City,
                        a.province AS Province,
                        s.join_date AS JoinDate,
                        s.work_start AS WorkStart,
                        s.work_end AS WorkEnd
                    FROM 
                        staff s
                    JOIN 
                        person p ON s.person_id = p.idperson
                    LEFT JOIN 
                        address a ON p.idperson = a.person_id
                    WHERE 
                        s.idstaaff = @idstaff";

                 
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@idstaff", idStaff);

                       
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            
                            if (table.Rows.Count > 0)
                            {
                               
                                dataGridView1.DataSource = table;
                            }
                            else
                            {
                                MessageBox.Show("No staff found with the specified ID.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                dataGridView1.DataSource = null;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            
            string connstring = "server=localhost;uid=root;pwd=gian123;database=gym";

            
            string idStaffText = txtSearch.Text.Trim();

            
            if (string.IsNullOrEmpty(idStaffText) || !int.TryParse(idStaffText, out int idStaff))
            {
                MessageBox.Show("Please enter a valid numeric Staff ID.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
               
                using (MySqlConnection conn = new MySqlConnection(connstring))
                {
                    conn.Open();

                    
                    using (MySqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                          
                            string deleteSql = @"
                    DELETE FROM address 
                    WHERE person_id = (SELECT person_id FROM staff WHERE idstaaff = @idstaff);

                    DELETE FROM person 
                    WHERE idperson = (SELECT person_id FROM staff WHERE idstaaff = @idstaff);

                    DELETE FROM staff 
                    WHERE idstaaff = @idstaff;
                ";

                            using (MySqlCommand cmdDelete = new MySqlCommand(deleteSql, conn, transaction))
                            {
                                cmdDelete.Parameters.AddWithValue("@idstaff", idStaff);

                               
                                cmdDelete.ExecuteNonQuery();
                            }

                           
                            transaction.Commit();

                           
                            MessageBox.Show("Staff and related data deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                           
                            RefreshGridView();
                        }
                        catch (Exception deleteEx)
                        {
                            
                            transaction.Rollback();
                            MessageBox.Show($"An error occurred during deletion: {deleteEx.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

           
            void RefreshGridView()
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connstring))
                    {
                        conn.Open();

                        
                        string sql = @"
                SELECT 
                    s.idstaaff AS StaffID,
                    p.idperson AS PersonID,
                    p.firstname AS FirstName,
                    p.lastname AS LastName,
                    p.gender AS Gender,
                    p.date_of_birth AS DateOfBirth,
                    p.mobile AS Mobile,
                    p.email AS Email,
                    a.street AS Street,
                    a.city AS City,
                    a.province AS Province,
                    s.join_date AS JoinDate,
                    s.work_start AS WorkStart,
                    s.work_end AS WorkEnd
                FROM 
                    staff s
                JOIN 
                    person p ON s.person_id = p.idperson
                LEFT JOIN 
                    address a ON p.idperson = a.person_id
                ORDER BY 
                    s.idstaaff ASC;";

                       
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                           
                            dataGridView1.DataSource = table;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to refresh data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }





        }
    }
}
