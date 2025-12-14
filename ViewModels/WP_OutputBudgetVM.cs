using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using NodaTime;



namespace AUDANEPAD_Integrated.ViewModels
{
    public class WP_OutputBudgetVM
    {
         //Inter
        public int Count_Id { get; set; }
        public string Count_IdString { get; set; }
        public string Output_BudgetAmountOBVMString   { get; set; }

        public string Output_MSBudgetAmountOBVMString   { get; set; }
        public string Output_DPBudgetAmountOBVMString   { get; set; }
        public string Output_Type   { get; set; }
        public string Output_FundingSource   { get; set; }

        public string Transaction_IdOBVM { get; set; }
        public string WPMainRecord_idOBVM  { get; set; }
        public int  Project_IdOBVM  { get; set; }
        public int  FiscalYear_IdOBVM  { get; set; }
        public int  Period_IdOBVM  { get; set; }
        public string WPOutput_IdOBVM  { get; set; }
        public double Output_BudgetAmountOBVM   { get; set; }
        public double Output_MSBudgetAmountOBVM   { get; set; }
        public double Output_DPBudgetAmountOBVM   { get; set; }
        public string WPSAPLink_IdOBVM   { get; set; }
        public string WPSAPBudget_WBSOBVM   { get; set; }
        public double UtilizationPercentageOBVM  { get; set; }

        public bool? LinkToSAPExecution  { get; set; }
        public string LinkToSAPExecutionString  { get; set; }

        //Procurement

        public string Procurement_DescriptionOBVM   { get; set; }
        public string Procurement_TypeOBVM   { get; set; }
        public string Procurement_SourceOBVM   { get; set; }
        public string Procurement_CostOBVM   { get; set; }


        //Mobility

        public string Mobility_DescriptionOBVM   { get; set; }
        public string Mobility_PeriodOBVM   { get; set; }
        public string Mobility_LocationOBVM   { get; set; }
        public string Mobility_StaffOBVM   { get; set; }
     
  


        public int Employee_IdOBVM {get; set;}
        


        
    }
}