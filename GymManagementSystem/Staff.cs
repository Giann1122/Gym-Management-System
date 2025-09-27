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
    public partial class Staff : Form
    {
        public Staff()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                
                string fname = txtFname.Text;
                string lname = txtLname.Text;
                string gender = radioButton1.Checked ? radioButton1.Text : radioButton2.Text;
                string dob = dateTimePickerDOB.Value.ToString("yyyy-MM-dd");
                Int64 mobile = Int64.Parse(txtMobile.Text);
                string email = txtEmail.Text;
                string joindate = dateTimePickerJoinDate.Value.ToString("yyyy-MM-dd");
                string street = txtStreet.Text;
                string city = txtCity.Text;
                string province = txtProvince.Text;
                string start = comboBoxStart.Text;
                string end = comboBoxEnd.Text;

              
                string connstring = "server=localhost;uid=root;pwd=gian123;database=gym";

              
                int personId = 0;
                int addressId = 0;
                int staaaffId = 0;

                using (MySqlConnection conn = new MySqlConnection(connstring))
                {
                    conn.Open();

                   
                    string sqlPerson = "INSERT INTO person (firstname, lastname, gender, date_of_birth, mobile, email) " +
                                       "VALUES (@fname, @lname, @gender, @dob, @mobile, @Email)";

                    using (MySqlCommand cmdPerson = new MySqlCommand(sqlPerson, conn))
                    {
                        cmdPerson.Parameters.AddWithValue("@fname", fname);
                        cmdPerson.Parameters.AddWithValue("@lname", lname);
                        cmdPerson.Parameters.AddWithValue("@gender", gender);
                        cmdPerson.Parameters.AddWithValue("@dob", dob);
                        cmdPerson.Parameters.AddWithValue("@mobile", mobile);
                        cmdPerson.Parameters.AddWithValue("@Email", email);

                     
                        cmdPerson.ExecuteNonQuery();

                      
                        MySqlCommand cmdGetId = new MySqlCommand("SELECT LAST_INSERT_ID()", conn);
                        personId = Convert.ToInt32(cmdGetId.ExecuteScalar());
                    }

                
                    string sqlAddress = "INSERT INTO address (person_id, province, city, street) " +
                                        "VALUES (@personId, @province, @city, @street)";

                    using (MySqlCommand cmdAddress = new MySqlCommand(sqlAddress, conn))
                    {
                        cmdAddress.Parameters.AddWithValue("@personId", personId);
                        cmdAddress.Parameters.AddWithValue("@province", province);
                        cmdAddress.Parameters.AddWithValue("@city", city);
                        cmdAddress.Parameters.AddWithValue("@street", street);

                     
                        cmdAddress.ExecuteNonQuery();

                       
                        MySqlCommand cmdGetAddressId = new MySqlCommand("SELECT LAST_INSERT_ID()", conn);
                        addressId = Convert.ToInt32(cmdGetAddressId.ExecuteScalar());
                    }

                   
                    string sqlStaaaff = "INSERT INTO staff (person_id, join_date, work_start, work_end) " +
                                        "VALUES (@personId, @joindate, @start, @end)";

                    using (MySqlCommand cmdStaaaff = new MySqlCommand(sqlStaaaff, conn))
                    {
                        cmdStaaaff.Parameters.AddWithValue("@personId", personId);
                        cmdStaaaff.Parameters.AddWithValue("@joindate", joindate);
                        cmdStaaaff.Parameters.AddWithValue("@start", start);
                        cmdStaaaff.Parameters.AddWithValue("@end", end);

                      
                        int rowsAffected = cmdStaaaff.ExecuteNonQuery();
                        MessageBox.Show($"{rowsAffected} record(s) inserted successfully into the staff table.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }


        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtFname.Clear();
            txtLname.Clear();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            txtMobile.Clear();
            txtCity.Clear();
            txtStreet.Clear();
            txtProvince.Clear();
            txtEmail.Clear();
            comboBoxStart.ResetText();
            comboBoxEnd.ResetText();
            dateTimePickerDOB.Value = DateTime.Now;
            dateTimePickerJoinDate.Value = DateTime.Now;
        }
    }
}
