using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp15.ModelEF;

namespace WindowsFormsApp15
{
    public partial class FormDir: Form
    {
        public FormDir()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FormParent_Load(object sender, EventArgs e)
        {
            Model1 model = new Model1();
            label2.Text = Form1.Enter_User.First_Name + " " + Form1.Enter_User.Second_Name;
            label3.Text = model.Roles.First(x => x.ID == Form1.Enter_User.RoleID).Name;
            pictureBox1.Image = Image.FromFile(@"Photo\" + Form1.Enter_User.Pictures);
        }
    }
}
