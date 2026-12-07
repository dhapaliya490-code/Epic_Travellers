using System;
using System.Web.UI;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using System.Web.UI.WebControls;

namespace Epic_Travelers.Pages
{
    public partial class register : Page
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;
        DataSet ds;

        string s = ConfigurationManager.ConnectionStrings["dbcon"].ConnectionString;

        void getcon()
        {
            con = new SqlConnection(s);
            con.Open();
        }

        void clear()
        {
            txtFullName.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
        }


        void filldata()
        {
            getcon();
            da = new SqlDataAdapter("select * from user_tbl where Id=" + ViewState["id"],con);
            ds = new DataSet();
            da.Fill(ds);

            txtFullName.Text = ds.Tables[0].Rows[0]["Full Name"].ToString();
            txtEmail.Text = ds.Tables[0].Rows[0]["Email"].ToString();
            txtPassword.Text = ds.Tables[0].Rows[0]["Password"].ToString();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            getcon();
        }

        protected void btnCreateAccount_Click(object sender, EventArgs e)
        {
            if (btnCreateAccount.Text == "Create Account 🎉")
            {
                getcon();
                cmd = new SqlCommand("INSERT INTO user_tbl ([Full Name], Email, Password) " +
                                     "VALUES('" + txtFullName.Text + "','" + txtEmail.Text + "','" + txtPassword.Text + "')", con);
                cmd.ExecuteNonQuery();
                clear();

                Response.Redirect("login.aspx");
            }
            else
            {
                getcon();
                cmd = new SqlCommand("UPDATE user_tbl SET [Full Name]='" + txtFullName.Text + "', Email='" + txtEmail.Text + "', Password='" + txtPassword.Text + "' WHERE Id=" + ViewState["id"], con);
                cmd.ExecuteNonQuery();
                clear();
                btnCreateAccount.Text = "Create Account 🎉";
            }
        }

    }
}