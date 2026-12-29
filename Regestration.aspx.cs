using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Regestration_Page
{
    public partial class Regestration : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string username = TextBox1.Text;
            string password = TextBox2.Text;

            if (TextBox2.Text !=TextBox3.Text)
            {
                labelMessage.foreColor = System.Drawing.Color.Red;
                LabelMessage.Text = "Password do not match.";
                return;
            }

            string connectionstrng = ConfigurationManager.ConnectionStrings["WebAppA23"].ConnectionString;
            const string query = "INSERT INTO db.users (username, password, Email, Type)" + "VALUES (@Username," + "Password, Email, @type)";

            try
            {
                using(SqlConnection coneection = new SqlConnection(ConnectionStrings))
                using (SqlCommand command = new SqlCommand (query, connection))
                {
                    command parameters.AddWithValue("@Username", TextBox1.Text);
                    command Parameters.AddWithValue("@Passwoed",TextBox2.Text) ;
                    command parameters.AddWithValue("@Email", TextBox4.Text)  ;
                    command.Parameters.AddWithValue("@Type", RadioButtonList1.SelectedValue);

                    Connection.Open();
                    command.ExecuteNonQuery();
                }

                ClearForm();
                Label6.ForeColor = System.Drawing.Color.Green;
                Label6.Text = "Regestration Successful.";



                    
                        }

            catch (Exception ex)
            {
                Label6.ForeColor = System.Drawing.Color.Red;
                Label6.Text = "Regestration COuld not be saved."; 
            }







                

        }

        protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
        {


        }
    }
}