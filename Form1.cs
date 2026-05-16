using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1;
using System.Data.SqlClient;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public void RefreshData()
        {
            UserController useCon = new UserController();
            dataGridView1.DataSource = useCon.LoadData();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshData();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = txtUsername.Text;
            string password = txtpassword.Text;

            UserController useCon = new UserController();
            useCon.Adduser(name, password); 
            RefreshData(); 
        }
    }
}
