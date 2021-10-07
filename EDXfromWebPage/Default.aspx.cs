using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using EDXfromWebPage.ServiceSupport;
using EDXfromWebPage.QMSBackendService;


//Basic example of how to start a QlikView Task using EDX

namespace EDXfromWebPage
{
    public partial class Default : System.Web.UI.Page
    {

        QMSClient Client;

        // For this example we will pick up some settings from web.config for the QMS URL, the name of task in QV and its password
        // Of course you need to create the QV reload task with an EDX trigger first.
        // Edit web.config for your needs

        string QMSURL = ConfigurationManager.AppSettings["QMSAPIURL"];
        string Taskname = ConfigurationManager.AppSettings["Taskname"];
        string Taskpassword = ConfigurationManager.AppSettings["Taskpassword"]; 


        protected void Page_Load(object sender, EventArgs e)
        {
            // When the page loads we will just display a link for the user to click on.

            // To start an EDX task users need to be either a QV Administrator OR be in a group called QlikView EDX
            // When you run a web page it may not run as the end user, but as the Web Servers identity instead
            // This example uses impersonation so that the end users identity is used to start the task but many other approaches could be used

            lnkStart.Text = "Start Task:  " + Taskname;
        }


        void reloadviaEDX(string Taskname, string Taskpassword, string QMSURL)
        {
            // First of all connect to the QMS service and handle the service key
            Client = new QMSClient("BasicHttpBinding_IQMS", QMSURL);
            string key = Client.GetTimeLimitedServiceKey();
            ServiceKeyClientMessageInspector.ServiceKey = key;

            //Trigger the task
            Client.TriggerEDXTask(new Guid("00000000-0000-0000-0000-000000000000"), Taskname, Taskpassword, "", new string[0]);
        }

        protected void lnkStart_Click(object sender, EventArgs e)
        {
            reloadviaEDX(Taskname, Taskpassword, QMSURL);
        }
    }
}