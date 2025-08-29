using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Calender2
{
	public partial class EmployeesForm : System.Web.UI.Page
	{
        SqlConnection con = new SqlConnection("data source=LAPTOP-6DK8V12M\\MSSQLSERVER01; initial catalog=db_calender1; integrated security=true");
		protected void Page_Load(object sender, EventArgs e)
		{
            ShowData();
        }

        protected void btnsave_Click(object sender, EventArgs e)
        {
            if (btnsave.Text == "Save")
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("insert_employees", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@empname", txtname.Text);
                cmd.Parameters.AddWithValue("@empcity", txtcity.Text);
                cmd.Parameters.AddWithValue("@empgender", txtgender.Text);
                cmd.Parameters.AddWithValue("@empcourse", txtcourse.Text);
                cmd.Parameters.AddWithValue("@date_of_birth", txtdob.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                ShowData();
                Clear();
            }
            else if (btnsave.Text == "Update")
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("update_employees", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@empid", ViewState["IDD"]);
                cmd.Parameters.AddWithValue("@empname", txtname.Text);
                cmd.Parameters.AddWithValue("@empcity", txtcity.Text);
                cmd.Parameters.AddWithValue("@empgender", txtgender.Text);
                cmd.Parameters.AddWithValue("@empcourse", txtcourse.Text);
                cmd.Parameters.AddWithValue("@date_of_birth", txtdob.Text);
                cmd.ExecuteNonQuery();
                con.Close();
                ShowData();
                Clear();
                btnsave.Text = "Save";
            }
            
        }
        public void ShowData()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("show_data", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            gvemployee.DataSource = dt;
            gvemployee.DataBind();
        }
        public void Clear()
        {
            txtname.Text = "";
            txtcity.Text = "";
            txtgender.Text = "";
            txtcourse.Text = "";
            txtdob.Text = "";
            btnsave.Text = "Save";
            ViewState["IDD"] = "0";
        }
        protected void gvemployee_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "A")
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("delete_employees", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@empid", e.CommandArgument);
                cmd.ExecuteNonQuery();
                con.Close();
                ShowData();
            }
            else if (e.CommandName == "B")
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("edit_employees", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@empid", e.CommandArgument);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                con.Close();
                txtname.Text = dt.Rows[0]["empname"].ToString();
                txtcity.Text = dt.Rows[0]["empcity"].ToString();
                txtgender.Text = dt.Rows[0]["empgender"].ToString();
                txtcourse.Text = dt.Rows[0]["empcourse"].ToString();
                txtdob.Text = dt.Rows[0]["date_of_birth"].ToString();
                btnsave.Text = "Update";
                ViewState["IDD"] = e.CommandArgument;
            }
        }
    }
}