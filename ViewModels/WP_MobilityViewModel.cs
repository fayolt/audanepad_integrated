using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using NodaTime;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel;


namespace AUDANEPAD_Integrated.ViewModels
{
    public class WP_MobilityViewModel
    {
        [Key]
        public string Transaction_IdVM { get; set; }
    
        public string WPMainRecord_idVM { get; set; }
        public string OutputActivity_IdVM  { get; set; }
        public int  Project_IdVM { get; set; }
        public int  FiscalYear_IdVM { get; set; }
        public int  Period_IdVM { get; set; }
        public string WPOutput_IdVM { get; set; }
         public string WPOutput_StatementGVM { get; set; }

        public string WPOutputActivity_IdVM { get; set; }

        public string WPMobility_DescriptionVM { get; set; }
        public int Country_IdVM  { get; set; }
        public string WPMobility_CityVM  { get; set; }
        public int ActivityType_IdVM  { get; set; }
        public LocalDate MobilityStartDateVM { get; set; }
        public LocalDate MobilityEndDateVM { get; set; }
        public double  MobilityCostVM { get; set; }
        public LocalDate TransactionDateVM { get; set; }

        //Added Attributes
        public string mobility_period { get; set; }
        public string mobility_destination { get; set; }
        public string mobility_internalstaff { get; set; }
        public string mobility_externalstaff { get; set; }
        public int Directorate_IdGVM  { get; set; }
        public string Directorate_NameGVM  { get; set; }
        public int Division_IdGVM { get; set; }
        public string Division_NameGVM { get; set; }

        
    }
}