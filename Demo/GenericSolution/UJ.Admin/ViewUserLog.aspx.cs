using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace UJ.Admin
{
    public partial class ViewUserLog : System.Web.UI.Page
    {
        public String UserLoginList
        {
            get
            {
                object o = ViewState["UserLogin"];
                return (o == null) ? String.Empty : (string)o;
            }

            set
            {
                ViewState["UserLogin"] = value;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                WebService.WebServiceClient client = new WebService.WebServiceClient();
                WebService.Validator valid;

                List<WebService.UserLoginObject> userLoginObjectList = new List<WebService.UserLoginObject>();
                WebService.UserLogObject userLogObject = new WebService.UserLogObject();

                WebService.UserLoginObject userLoginObject = new WebService.UserLoginObject();
                userLoginObjectList = client.UserLogininList(out valid).ToList();
                  userLoginObject = userLoginObjectList.FirstOrDefault();
              //  userLoginObject = userLoginObjectList;


                  UserLoginList = Library.SecurityHelper.SerializeObject(userLoginObject);
                  var i = Library.SecurityHelper.DeserializeObject<WebService.UserLoginObject>(UserLoginList);


                GridViewUseLog.DataSource = userLoginObjectList;
                GridViewUseLog.DataBind();
                GridViewLogDetails.DataSource = client.UserLogList(out valid);
                //client.UserLogininList(out valid).ToList();
                GridViewLogDetails.DataBind();


            }
        }


        protected void GetSelectedRow(object sender, EventArgs e)
        {
            WebService.Validator valid;
            GridViewRow clickedRow = ((LinkButton)sender).NamingContainer as GridViewRow;
            HiddenField lblID = (HiddenField)clickedRow.FindControl("hfFeedID");

            WebService.WebServiceClient client = new WebService.WebServiceClient();

            GridViewLogDetails.DataSource = client.UserLogininList(out valid).ToList();
            GridViewLogDetails.DataBind();


        }
    }
}