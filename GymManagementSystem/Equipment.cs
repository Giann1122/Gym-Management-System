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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace GymManagementSystem
{
    public partial class Equipment : Form
    {
        public Equipment()
        {
            InitializeComponent();
        }

        private void Equipment_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            try
            {
                
                String equipName = txtEquipName.Text;
                String description = txtDescription.Text;
                String muscleUsed = txtMuscleUsed.Text;
                String deliveryDate = dateTimePickerDeliveryDate.Value.ToString("yyyy-MM-dd");
                Int64 cost = Int64.Parse(txtCost.Text);


                
                string connstring = "server=localhost;uid=root;pwd=gian123;database=gym";


               
                string sql = "INSERT INTO equipment (equipment_name, description, muscle_used, delivery_date, cost) " +
             "VALUES (@equipName, @description, @muscleUsed, @deliveryDate, @cost)";

                using (MySqlConnection conn = new MySqlConnection(connstring))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        
                        cmd.Parameters.AddWithValue("@equipName", equipName);
                        cmd.Parameters.AddWithValue("@description", description);
                        cmd.Parameters.AddWithValue("@muscleUsed", muscleUsed);
                        cmd.Parameters.AddWithValue("@deliveryDate", deliveryDate);
                        cmd.Parameters.AddWithValue("@cost", cost);

                        
                        int rowsAffected = cmd.ExecuteNonQuery();
                        MessageBox.Show($"{rowsAffected} record(s) inserted successfully into equipment table.");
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
            txtEquipName.Clear();
            txtDescription.Clear();
            txtMuscleUsed.Clear();
            dateTimePickerDeliveryDate.Value = DateTime.Now;
            txtCost.Clear();
        }

        private void btnViewEquipment_Click(object sender, EventArgs e)
        {
            ViewEquipment ve = new ViewEquipment();
            ve.Show();
        }
    }
}
