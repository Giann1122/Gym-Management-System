using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace GymManagementSystem
{
    public partial class SearchMember : Form
    {
        public SearchMember()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            
            string connstring = "server=localhost;uid=root;pwd=gian123;database=gym";

           
            string idMemberText = txtSearch.Text.Trim();

            
            if (string.IsNullOrEmpty(idMemberText) || !int.TryParse(idMemberText, out int idMember))
            {
                MessageBox.Show("Please enter a valid numeric Member ID.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
               
                using (MySqlConnection conn = new MySqlConnection(connstring))
                {
                    conn.Open();

                    
                    string sql = @"
    SELECT 
        m.idmemberr AS MemberID,
        p.idperson AS PersonID,
        g.idgymtimee AS GymTimeID,
        p.firstname AS FirstName,
        p.lastname AS LastName,
        p.gender AS Gender,
        p.date_of_birth AS DateOfBirth,
        p.mobile AS Mobile,
        p.email AS Email,
        a.street AS Street,
        a.city AS City,
        a.province AS Province,  
        g.gym_start AS GymStart,
        g.gym_end AS GymEnd
    FROM 
        member m
    JOIN 
        person p ON m.person_id = p.idperson
    LEFT JOIN 
        address a ON p.idperson = a.person_id
    LEFT JOIN 
        gymtime g ON m.gymtime_id = g.idgymtimee
    WHERE 
        m.idmemberr = @idmember";


                   
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@idmember", idMember);

                        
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
                                MessageBox.Show("No member found with the specified ID.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void button1_Click(object sender, EventArgs e)
        {
           
            string connstring = "server=localhost;uid=root;pwd=gian123;database=gym";

            
            string idMemberText = txtSearch.Text.Trim();

           
            if (string.IsNullOrEmpty(idMemberText) || !int.TryParse(idMemberText, out int idMember))
            {
                MessageBox.Show("Please enter a valid numeric Member ID.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                
                using (MySqlConnection conn = new MySqlConnection(connstring))
                {
                    conn.Open();

                    
                    DialogResult result = MessageBox.Show("Are you sure you want to delete this member and related data?",
                                                          "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result != DialogResult.Yes)
                    {
                        return;
                    }

                   
                    using (MySqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                           
                            string deletePersonSql = @"
                    DELETE FROM person 
                    WHERE idperson = (SELECT person_id FROM member WHERE idmemberr = @idmember)";

                            using (MySqlCommand cmd = new MySqlCommand(deletePersonSql, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@idmember", idMember);
                                cmd.ExecuteNonQuery();
                            }

                            
                            transaction.Commit();

                          
                            MessageBox.Show("Member and related data deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                           
                            RefreshGridView();
                        }
                        catch (Exception ex)
                        {
                            
                            transaction.Rollback();
                            MessageBox.Show($"An error occurred during deletion: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                m.idmemberr AS 'Member ID',
                p.firstname AS 'First Name',
                p.lastname AS 'Last Name',
                p.gender AS 'Gender',
                p.date_of_birth AS 'Date of Birth',
                p.mobile AS 'Mobile',
                p.email AS 'Email',
                g.gym_start AS 'Gym Start',
                g.gym_end AS 'Gym End',
                a.street AS 'Street',
                a.city AS 'City',
                a.province AS 'Province',
                m.join_date AS 'Join Date',
                m.membership AS 'Membership'
            FROM 
                member m
            INNER JOIN 
                person p ON m.person_id = p.idperson
            INNER JOIN 
                gymtime g ON m.gymtime_id = g.idgymtimee
            INNER JOIN 
                address a ON p.idperson = a.person_id
            ORDER BY 
                m.idmemberr";

                        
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