using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _0723exam.exam1
{
    public partial class count : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Application.Lock();
            if (Application["count"] == null)
            {
                
                Application["count"] = 0;
                Label1.Text = Application["count"].ToString();
            }   
            
            Label1.Text = Application["count"].ToString();
            Application.UnLock();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Application.Lock();
            Application["count"] = (int)Application["count"] + 1;
            Label1.Text = Application["count"].ToString();
            Application.UnLock();

        }
    }
}