using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;



namespace AUDANEPAD_Integrated.Models
{
    public class WP_Tasks
    {
        [Key]
        public string Transaction_Id { get; set; }
        public string WPCategoryMain { get; set; }
        public string WPReference_Id { get; set; }
        public string WPCategorySub1 { get; set; }
        public string WPCategorySub2 { get; set; }
        public string WPCategorySub3 { get; set; }
        public string WPCategorySub4 { get; set; }
        public string WPCategorySub5 { get; set; }

        public string WPTaskDescription { get; set; }
        public string WPTaskStatus { get; set; }

        public int  WPRequesterEmployee_Id { get; set; }
        public int  WPRepondentEmployee_Id { get; set; }

        public int  WPDirectorate_Id { get; set; }
        public int  WPDivision_Id { get; set; }

        public string  WPResponsibleDeptType { get; set; }
        public string  TaskNotes { get; set; }
        public string  WPFinalizationStatus { get; set; }
        public string  WPSendBackToWho { get; set; }

        //Indicators
        public string  SysAdmin { get; set; }
        public string  OCEO { get; set; }
        public string  Director { get; set; }
        public string  DivisionHead { get; set; }
        public string  Division { get; set; }
        public string  NEPADStaff { get; set; }
        public string  PIPD { get; set; }
        public string  ERP { get; set; }

        public string  Procurement { get; set; }
        public string  DOOAdministration { get; set; }
        public string  Finance { get; set; }
        public string  AUDAAdmin { get; set; }

        public int  WPStepNumber { get; set; }

        public string  CreatorTask { get; set; }

        
        public LocalDate TransactionDate { get; set; }

        
    }
}