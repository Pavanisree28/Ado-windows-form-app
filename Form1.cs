using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Ado_windows_form_app
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("server=PAVANISREE\\SQLEXPRESS;database=logindatabse;Trusted_connection=True");
            con.Open();
            string query = "insert into userinfo values ('" + txtusername.Text + "','" + txtpassword.Text + "')";
            SqlCommand cmd = new SqlCommand(query, con);
            int i=cmd.ExecuteNonQuery();

            if(i==1)
            {
                lblmsg.Text = "Records are inserted";
                lblmsg.ForeColor = Color.Green;
            }
            else
            {
                lblmsg.Text = "Records are not inserted";
                lblmsg.ForeColor = Color.Red;
            }

        }

        private void btnupdate_Click_1(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("server=PAVANISREE\\SQLEXPRESS;database=logindatabse;Trusted_connection=True");
            con.Open();
            string query = "UPDATE userinfo SET password='" + txtpassword.Text +
                       "' WHERE username='" + txtusername.Text + "'";
            SqlCommand cmd = new SqlCommand(query,con);  
            int i= cmd.ExecuteNonQuery();
            if(i==1)
            {
                lblmsg.Text = "Updated record successfully";
                lblmsg.ForeColor = Color.Green;
            }
            else
            {
                lblmsg.Text = "it is not updated ";
                lblmsg.ForeColor = Color.Red;
            }

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("server=PAVANISREE\\SQLEXPRESS;database=logindatabse;Trusted_connection=True");
            con.Open();
            string query = "DELETE FROM userinfo WHERE username='" + txtusername.Text + "'";
            SqlCommand cmd=new SqlCommand(query,con);
            int i=cmd.ExecuteNonQuery();
            if(i==1)
            {
                lblmsg.Text = "delete successfully";
                lblmsg.ForeColor = Color.Green;
            }
            else
            {
                lblmsg.Text = "it not deleteing";
                lblmsg.ForeColor = Color.Red;   
            }

        }
    }
}
