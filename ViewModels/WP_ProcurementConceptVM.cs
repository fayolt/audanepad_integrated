using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using NodaTime;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel;


namespace AUDANEPAD_Integrated.ViewModels
{
    public class WP_ProcurementConceptVM
    {
        public string Transaction_IdVM { get; set; }
        public string WPMainRecord_idVM { get; set; }
        public string WPProcurement_IdVM { get; set; }

        public string WPProcurement_BackgroundVM { get; set; }
        public string WPProcurement_ProjectDesignVM  { get; set; }
        public string WPProcurement_JustificationVM { get; set; }
        public string WPProcurement_ObjectivesVM { get; set; }
        public string WPProcurement_DeliverablesVM { get; set; }
        public string WPProcurement_ImplementationPlanVM  { get; set; }
    }
}