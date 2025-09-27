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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void newMemberToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NewMember nm = new NewMember();
            nm.Show();
        }

        Boolean b = true;

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (b)
            {
                // Change the image on a specific menu item and adjust the MenuStrip docking
                //newMemberToolStripMenuItem.Image = Image.FromFile(@"C:\Users\Neil\Downloads\img1.jpg");
                menuStrip1.Dock = DockStyle.Left; // Dock the entire MenuStrip
                b = false;
            }
            else
            {
                // newMemberToolStripMenuItem.Image = Image.FromFile(@"C:\Users\Neil\Downloads\img2.jpg");
                menuStrip1.Dock = DockStyle.Top; // Dock the entire MenuStrip back to the top
                b = true;
            }
        }

        private void newStaffToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Staff staf = new Staff();
            staf.Show();
        }

        private void equipmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Equipment equip = new Equipment();
            equip.Show();
        }

        private void searchMemberToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchMember searchMember = new SearchMember();
            searchMember.Show();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchandDeleteStaff searchandDeleteStaff = new SearchandDeleteStaff();
            searchandDeleteStaff.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("This will close your Application. Confirm)", "CLOSE", MessageBoxButtons.YesNo, MessageBoxIcon.Error) == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
            {
                MessageBox.Show("Welcome Back", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            {

            }
        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("LOG OUT || CONFIRM)", "LOG OUT", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                this.Close();
                Form1 form = new Form1();
                form.Show();
            }
            {

            }
        }
    }
}
