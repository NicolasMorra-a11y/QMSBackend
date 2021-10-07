using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using EDXfromCMD.ServiceSupport;
using EDXfromCMD.QMSBackendService;

namespace EDXfromCMD
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                if (args.Length > 0)
                {
                    string Taskname = args[0];// "FF.qvw";
                    QMSClient Client = new QMSClient("BasicHttpBinding_IQMS", "http://10.2.0.57:4799/QMS/Service");
                    string key = Client.GetTimeLimitedServiceKey();
                    ServiceKeyClientMessageInspector.ServiceKey = key;

                    //Trigger the task
                    Client.TriggerEDXTask(new Guid("00000000-0000-0000-0000-000000000000"), Taskname, "123456", "", new string[0]);
                }
                
              

            }
            catch (System.Exception e)
            {
                Console.Write(e.Message);
            }
        }
    }
}
