using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using NodaTime;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel;


namespace AUDANEPAD_Integrated.ViewModels
{
    public class WP_CycleVM
    {
        public string WPCycle_Id { get; set; }
        public int Period_Id { get; set; }
        public int Directorate_Id { get; set; }

        public string WPTask_Id { get; set; }
        public string WPMainRecord_Id { get; set; }
        public string WPProject_Name { get; set; }

        //Workplan
        public string WPDivision_Id { get; set; }
        public string WPProgramme_Id { get; set; }
        public string WPProject_Id { get; set; }
        public string WPYear_Id { get; set; }
        public string WPPeriod_Id { get; set; }
        public string WPPeriod_Text { get; set; }


      
        
    }
}