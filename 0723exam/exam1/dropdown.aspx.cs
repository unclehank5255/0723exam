using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _0723exam.exam1
{
    public partial class dropdown : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Button1.Text = "送出";
            }
            

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if(DropDownList1.SelectedValue!=null)
            {
                string a = DropDownList1.SelectedValue.ToString();
                HttpCookie cookie = new HttpCookie("select", a);
                Response.Cookies.Add(cookie);
                Response.Cookies["select"].Expires = DateTime.Now.AddHours(1);
                Response.Redirect("dropdown2.aspx");
            }
        }
    }
}