using System;
using System.Collections.Generic;
using AUDANEPAD_Integrated.Models;


namespace AUDANEPAD_Integrated.Interfaces
{
    public interface IStruc_DivProgrammeMappingRepository
    {
        Struc_DivProgrammeMapping GetRecord (string Id);

        IEnumerable<Struc_DivProgrammeMapping> GetAllRecords();

        IEnumerable<Struc_DivProgrammeMapping> GetAllRecordsByDivision(int Division_Id);
        IEnumerable<Struc_DivProgrammeMapping> GetAllRecordsByDirectorate(int Directorate_Id);

        Struc_DivProgrammeMapping GetRecordByDirectorateDivisionProgramme(int Directorate_Id, int Division_Id, int Programme_Id);
    
        Struc_DivProgrammeMapping Add(Struc_DivProgrammeMapping rec);
        Struc_DivProgrammeMapping Update(Struc_DivProgrammeMapping recChanges);
        Struc_DivProgrammeMapping Delete(string id);

         
    }
}