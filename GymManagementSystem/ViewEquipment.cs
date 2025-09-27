using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace GymManagementSystem
{
    public partial class ViewEquipment : Form
    {
        public ViewEquipment()
        {
            InitializeComponent();
        }

        private void ViewEquipment_Load(object sender, EventArgs e)
        {
           
            string connstring = "server=localhost;uid=root;pwd=gian123;database=gym";

            
            string sql = "SELECT equipment_name, description, muscle_used, delivery_date, cost FROM equipment";

            
            DataTable dt = new DataTable();

            
            using (MySqlConnection conn = new MySqlConnection(connstring))
            {
                
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);

                try
                {
                    
                    conn.Open();

                    
                    da.Fill(dt);

                    
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
        }
    }
}
