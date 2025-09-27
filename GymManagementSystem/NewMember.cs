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
    public partial class NewMember : Form
    {
        public NewMember()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
               
                string fname = txtFirstName.Text;
                string lname = txtLastName.Text;
                string gender = radioButton1.Checked ? radioButton1.Text : radioButton2.Text;
                string dob = dateTimePickerDOB.Value.ToString("yyyy-MM-dd");
                Int64 mobile = Int64.Parse(txtMobile.Text);
                string email = txtEmail.Text;
                string joindate = dateTimePickerJoinDate.Value.ToString("yyyy-MM-dd");
                string gymstart = comboBoxStart.Text;
                string gymend = comboBoxEnd.Text;
                string membership = comboBoxMembership.Text;
                string street = txtStreet.Text;
                string city = txtCity.Text;
                string province = txtProvince.Text;

               
                string connstring = "server=localhost;uid=root;pwd=gian123;database=gym";

                
                int personId = 0;
                int gymtimeId = 0;
                int addressId = 0;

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

                   
                    string sqlGymtime = "INSERT INTO gymtime (person_id, gym_start, gym_end) " +
                                        "VALUES (@personId, @gymstart, @gymend)";

                    using (MySqlCommand cmdGymtime = new MySqlCommand(sqlGymtime, conn))
                    {
                        cmdGymtime.Parameters.AddWithValue("@personId", personId); 
                        cmdGymtime.Parameters.AddWithValue("@gymstart", gymstart);
                        cmdGymtime.Parameters.AddWithValue("@gymend", gymend);

                        cmdGymtime.ExecuteNonQuery();

                     
                        MySqlCommand cmdGetGymtimeId = new MySqlCommand("SELECT LAST_INSERT_ID()", conn);
                        gymtimeId = Convert.ToInt32(cmdGetGymtimeId.ExecuteScalar());
                    }

                   
                    string sqlMember = "INSERT INTO member (person_id, join_date, gymtime_id, membership) " +
                                       "VALUES (@personId, @joindate, @gymtimeId, @membership)";

                    using (MySqlCommand cmdMember = new MySqlCommand(sqlMember, conn))
                    {
                        cmdMember.Parameters.AddWithValue("@personId", personId);
                        cmdMember.Parameters.AddWithValue("@joindate", joindate);
                        cmdMember.Parameters.AddWithValue("@gymtimeId", gymtimeId); 
                        cmdMember.Parameters.AddWithValue("@membership", membership);

                        int rowsAffected = cmdMember.ExecuteNonQuery();
                        MessageBox.Show($"{rowsAffected} record(s) inserted successfully into member table.");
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
            txtFirstName.Clear();
            txtLastName.Clear();

            radioButton1.Checked = false;
            radioButton2.Checked = false;

            txtMobile.Clear();
            txtEmail.Clear();

            comboBoxStart.ResetText();
            comboBoxEnd.ResetText();
            comboBoxMembership.ResetText();
            txtStreet.Clear();

            dateTimePickerDOB.Value = DateTime.Now;
            dateTimePickerJoinDate.Value = DateTime.Now;

            txtCity.Clear();
            txtProvince.Clear();

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void NewMember_Load(object sender, EventArgs e)
        {

        }
    }
}

