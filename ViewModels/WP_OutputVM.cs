using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using NodaTime;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel;


namespace AUDANEPAD_Integrated.ViewModels
{
    public class WP_OutputVM
    {
        public string  Transaction_IdOVM { get; set; }
        public string IdentityUserIdOVM { get; set; }
        public int Programme_IdOVM  { get; set; }
        public int  Project_IdOVM  { get; set; }
        public int  FYearOVM { get; set; }
        public int  FPeriodOVM  { get; set; }
        public int  Employee_IdOVM  { get; set; }

        public int  Directorate_IdOVM  { get; set; }

        public int  Division_IdOVM  { get; set; }
        public string FisPeriodOVM  { get; set; }

        public string OutputOVM  { get; set; }
        public bool PartnerFundingOVM   { get; set; }
        public string PartnerFundingDescrOVM   { get; set; }

        public int  WPOutputLinkType_IdOVM { get; set; }
        
        
    }
}