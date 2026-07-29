using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace UJ.Web
{
    public partial class AddUser : System.Web.UI.Page
    {
        WebService.Validator valid;
        public void bindDropDown()
        {
            WebService.WebServiceClient client = new WebService.WebServiceClient();

            drpUserList.DataSource = client.UserLogininList(out valid).ToList();
            drpUserList.DataTextField = "Name";
            drpUserList.DataValueField = "ID";

            drpUserList.DataBind();
            drpUserList.Items.Insert(0, "Select");
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                bindDropDown();

            }
        }

        protected void btnAdduser_Click(object sender, EventArgs e)
        {

            WebService.WebServiceClient client = new WebService.WebServiceClient();
            WebService.UserLogObject log = new WebService.UserLogObject();
            WebService.UserLoginObject use = new WebService.UserLoginObject();
            use.Name = txtName.Text;
            use.Surname = txtSurname.Text;
            use.Password = UJ.Library.SecurityHelper.Encrypt(txtPassword.Text);
            use.Username = txtUsername.Text;
            use.Status = 0;

         
            if (string.IsNullOrEmpty(lblUserID.Text))
            {

                valid = client.UserLoginCreate(use);
                if (valid.Status == "Success")
                {
                    log.UserLoginID = valid.ID;
                    client.UserLogCreate(log);
                }
            }
            else
            {
                use.ID = Guid.Parse(lblUserID.Text);
                log.UserLoginID = Guid.Parse(lblUserID.Text);

                valid = client.UserLoginUpdate(use);

                if (valid.Status == "Success")
                {
                    client.UserLogCreate(log);
                }

            }
            bindDropDown();
        }

        protected void drpUserList_SelectedIndexChanged(object sender, EventArgs e)
        {
            WebService.WebServiceClient client = new WebService.WebServiceClient();
            WebService.UserLoginObject use = new WebService.UserLoginObject()
            {
                Name = drpUserList.SelectedItem.ToString(),
            };
        
            WebService.Validator valid;
            use = client.UserLoginGetListeByName(use, out valid).ToList().FirstOrDefault();

            txtName.Text = use.Name;
            txtSurname.Text = use.Surname;
            txtUsername.Text = use.Username;
            lblUserID.Text = use.ID.ToString();
            lblUserID.Text = use.ID.ToString();
            txtDateCreated.Text = use.DateCreated.ToString();
            txtDateUpdated.Text = use.DateUpdated.ToString();
            txtActive.Text = use.Status.ToString();

        }


    }
}