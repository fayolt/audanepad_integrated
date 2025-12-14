using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NodaTime;

namespace AUDANEPAD_Integrated.Models
{
    public class WP_ProcurementConcept
    {
        [Key]
        public string Transaction_Id { get; set; }
        public string WPMainRecord_id { get; set; }
        public string WPProcurement_Id { get; set; }

        public string WPProcurement_Background { get; set; }
        public string WPProcurement_ProjectDesign  { get; set; }
        public string WPProcurement_Justification { get; set; }
        public string WPProcurement_Objectives { get; set; }
        public string WPProcurement_Deliverables { get; set; }
        public string WPProcurement_ImplementationPlan  { get; set; }
        
        public LocalDate TransactionDate { get; set; }
        
    }
}