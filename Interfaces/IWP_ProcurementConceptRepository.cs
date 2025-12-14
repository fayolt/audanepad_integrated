using System;
using System.Collections.Generic;
using AUDANEPAD_Integrated.Models;


namespace AUDANEPAD_Integrated.Interfaces
{
    public interface IWP_ProcurementConceptRepository
    {
        WP_ProcurementConcept GetRecord (string Id);
        IEnumerable<WP_ProcurementConcept> GetRecordsByMainRecordId (string recid);
        IEnumerable<WP_ProcurementConcept> GetRecordsByProcurementId (string recid);

        IEnumerable<WP_ProcurementConcept> GetAllRecords();

        WP_ProcurementConcept GetRecordByProcurementId (string recid);

    
        WP_ProcurementConcept Add(WP_ProcurementConcept rec);
        WP_ProcurementConcept Update(WP_ProcurementConcept recChanges);
        WP_ProcurementConcept Delete(string id);
         
    }
}