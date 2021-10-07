using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using EDXfromWebPage.ServiceSupport;
using EDXfromWebPage.QMSBackendService;

namespace EDXfromWebPage
{
    public partial class Reload : System.Web.UI.Page
    {

        QMSClient Client;

        // For this example we will pick up some settings from web.config for the QMS URL, the name of task in QV and its password
        // Of course you need to create the QV reload task with an EDX trigger first.
        // Edit web.config for your needs

        string QMSURL = ConfigurationManager.AppSettings["QMSAPIURL"];
        //string Taskname = ConfigurationManager.AppSettings["Taskname"];
        string Taskpassword = ConfigurationManager.AppSettings["Taskpassword"];


        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack && !string.IsNullOrEmpty(Request.QueryString["tablero"]))
                {
                    string Taskname = Request.QueryString["tablero"];
                    Client = new QMSClient("BasicHttpBinding_IQMS", QMSURL);
                    string key = Client.GetTimeLimitedServiceKey();
                    ServiceKeyClientMessageInspector.ServiceKey = key;

                    //Trigger the task
                    Client.TriggerEDXTask(new Guid("00000000-0000-0000-0000-000000000000"), Taskname, Taskpassword, "", new string[0]);

                }
            }
            catch (System.Exception)
            {
                
            }


        }


    }
}