using System;
using System.Linq;
using AUDANEPAD_Integrated.Models;
using AUDANEPAD_Integrated.Interfaces;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;


namespace AUDANEPAD_Integrated.Services
{
    public class ServiceStruc_DivProgrammeMapping : IStruc_DivProgrammeMappingRepository
    {
        private readonly AppDbContext context;
		private readonly ILogger<ServiceStruc_DivProgrammeMapping> logger;

        public ServiceStruc_DivProgrammeMapping(AppDbContext context, ILogger<ServiceStruc_DivProgrammeMapping> logger)
		{
		    this.context = context;
		    this.logger = logger;
		}
        public Struc_DivProgrammeMapping Add(Struc_DivProgrammeMapping rec)
        {
            rec.Transaction_Id = Guid.NewGuid().ToString();
            context.Struc_DivProgrammeMapping.Add(rec);
            context.SaveChanges();
            return rec;
        }

        public Struc_DivProgrammeMapping Delete(string id)
        {
            Struc_DivProgrammeMapping rec = context.Struc_DivProgrammeMapping.Find(id);
		    if (rec != null)
		    {
		        context.Struc_DivProgrammeMapping.Remove(rec);
		        context.SaveChanges();
		    }
		    return rec;
        }

        public Struc_DivProgrammeMapping GetRecordByDirectorateDivisionProgramme(int Directorate_Id, int Division_Id, int Programme_Id)
        {
            var rec = context.Struc_DivProgrammeMapping
                                .Where(s => s.Directorate_Id == Directorate_Id && s.Division_Id==Division_Id && s.Programme_Id==Programme_Id)
                                .FirstOrDefault();

            return rec;
        }

        public IEnumerable<Struc_DivProgrammeMapping> GetAllRecords()
        {
            return context.Struc_DivProgrammeMapping;
        }

        public IEnumerable<Struc_DivProgrammeMapping> GetAllRecordsByDirectorate(int Directorate_Id)
        {
            var records = context.Struc_DivProgrammeMapping
                            .Where(s => s.Directorate_Id == Directorate_Id)
                            .ToList();

            return records;
        }

        public IEnumerable<Struc_DivProgrammeMapping> GetAllRecordsByDivision(int Division_Id)
        {
            var records = context.Struc_DivProgrammeMapping
                            .Where(s => s.Division_Id == Division_Id)
                            .ToList();

            return records;
        }

        public Struc_DivProgrammeMapping GetRecord(string Id)
        {
            return context.Struc_DivProgrammeMapping.Find(Id);
        }

        public Struc_DivProgrammeMapping Update(Struc_DivProgrammeMapping recChanges)
        {
            var satype = context.Struc_DivProgrammeMapping.Attach(recChanges);
		    satype.State = Microsoft.EntityFrameworkCore.EntityState.Modified;
		    context.SaveChanges();
		    return recChanges;
        }
    }
}