using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace APIService
{
    public partial class CallerService : ServiceBase
    {
        public CallerService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            //TODO Consider running the CampsiteService through this service, but it is not required for the Camper application to function.
        }

        protected override void OnStop()
        {
        }
    }
}
