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
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public static Users Enter_User;
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Enter_User = null;
            Model1 model1 = new Model1();

            Enter_User = model1.Users.FirstOrDefault(x => x.Login == textBox2.Text && x.Password == textBox1.Text);
            if (Enter_User != null)
            {
                switch (Enter_User.RoleID)
                { 
                    case 1:
                        FormMan formManager = new FormMan();
                        formManager.ShowDialog();
                        break;
                    case 2:
                        FormSel formSeller = new FormSel();
                        formSeller.ShowDialog();
                        break;
                    case 3:
                        FormDir formDirector = new FormDir();
                        formDirector.ShowDialog();
                        break;
                    default: throw new Exception("Роль не найдена!");
                }
            }
        }
    }
}
