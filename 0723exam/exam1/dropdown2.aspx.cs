using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _0723exam.exam1
{
    public partial class dropdown2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                Label1.Text = "輸入文字更新";
                Button1.Text = "送出";
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TextBox1.Text))
            {
                Label1.Text = TextBox1.Text;
            }
            if (Request.Cookies["select"].Value != null)
            {
               
                if (Request.Cookies["select"].Value == "red")
                {
                    Label1.ForeColor = System.Drawing.Color.Red;
                }
                else if(Request.Cookies["select"].Value == "green")
                {
                    Label1.ForeColor = System.Drawing.Color.Green;
                }
            }

        }
    }
}