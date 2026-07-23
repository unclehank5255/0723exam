using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _0723exam.exam1
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session.Timeout=10;
                Label1.Text = "username:";
                Label2.Text = "password:";
                Label3.Text = "預設使用者和密碼:user,0000";
            }
            //檢查是否有登入過，如果有就導向homepage
            if (Session["login"] != null)
            {
                Response.Redirect("login_success.aspx");
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (TextBox1.Text == "user" && TextBox2.Text == "0000")
            {
                Session["login"] = true;
               // Response.Write("<script>alert('登入成功')</script>");這邊其實不會顯示
                Response.Redirect("login_success.aspx");
            }
            else
            {
                Session["login"] = null;
                Response.Write("<script>alert('帳號密碼錯誤')</script>");
                
            }
        }
    }
}