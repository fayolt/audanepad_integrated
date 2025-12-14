
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using NodaTime;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace AUDANEPAD_Integrated.ViewModels
{
    public class WP_WorkPlanSummaryVM
    {
        public string WPCycle_Id { get; set; }
        public string WPMainRecordId { get; set; }

        public int  Project_IdOPVMMain   { get; set; }
        public int  FiscalYear_IdOM  { get; set; }

        public int Period_Id { get; set; }
        public int  Employee_IdVM   { get; set; }
        public string FisYearVM  { get; set; }
        public string FisPeriodVM { get; set; }

        public int Directorate_Id { get; set; }

        public int Division_Id { get; set; }

        public string TaskNotes { get; set; }

        public string TaskNotesDisplay { get; set; }

        //Labels
        public string ProjectName { get; set; }
        public string MSBudget { get; set; }

        public string DPBudget { get; set; }
        public string ProcurementBudget { get; set; }
        public string MobilityBudget { get; set; }
        public string CommsBudget { get; set; }
        public string OthersBudget { get; set; }

        public List<WP_OutcomeIndicatorsSubGridVM> Outcomes { get; set; }
        public List<WP_OutputBudgetVM> Outputs { get; set; }

         //Labels
          public string Tasks_Ident { get; set; }

        
        
    }
}