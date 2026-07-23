using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _0723exam.exam1
{
    public partial class login_success : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["login"] != null && (bool)Session["login"] == true )
            {
               
                Label1.Text = "歡迎回家主人";
            }
            else
            {
                
                    Response.Redirect("Login.aspx");
                
            }
        }
    }
}