using System;
using System.Linq;
using AUDANEPAD_Integrated.Models;
using AUDANEPAD_Integrated.Interfaces;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace AUDANEPAD_Integrated.Services
{
    public class ServiceWP_ProcurementConcept:IWP_ProcurementConceptRepository
    {
        private readonly AppDbContext context;
		private readonly ILogger<ServiceWP_ProcurementConcept> logger;
		public ServiceWP_ProcurementConcept (AppDbContext context, ILogger<ServiceWP_ProcurementConcept> logger)
		{
		    this.context = context;
		    this.logger = logger;
		}
		public WP_ProcurementConcept Add(WP_ProcurementConcept rec)
		{
		    rec.Transaction_Id = Guid.NewGuid().ToString();
		    context.WP_ProcurementConcept.Add(rec);
		    context.SaveChanges();
		    return rec;
		}

		public WP_ProcurementConcept Delete(string id)
		{
		    WP_ProcurementConcept rec = context.WP_ProcurementConcept.Find(id);
		    if (rec != null)
		    {
		        context.WP_ProcurementConcept.Remove(rec);
		        context.SaveChanges();
		    }
		    return rec;
		}

		public IEnumerable<WP_ProcurementConcept> GetAllRecords()
		{
		    return context.WP_ProcurementConcept;
		}
		
        public IEnumerable<WP_ProcurementConcept> GetRecordsByMainRecordId (string recid)
        {
            var records = context.WP_ProcurementConcept
                                .Where(s => s.WPMainRecord_id==recid)
                                .ToList();

            return records;
        }
        public IEnumerable<WP_ProcurementConcept> GetRecordsByProcurementId (string recid)
        {
            var records = context.WP_ProcurementConcept
                                .Where(s => s.WPProcurement_Id==recid)
                                .ToList();

            return records;
        }

		

		public WP_ProcurementConcept GetRecord(string Id)
		{
		    return context.WP_ProcurementConcept.Find(Id);
		}
		public WP_ProcurementConcept GetRecordByProcurementId (string recid)
        {
            var rec = context.WP_ProcurementConcept
						.Where(s => s.WPProcurement_Id == recid)
						.FirstOrDefault();
            return rec;
        }


        public WP_ProcurementConcept Update(WP_ProcurementConcept recChanges)
		{
		    var satype = context.WP_ProcurementConcept.Attach(recChanges);
		    satype.State = Microsoft.EntityFrameworkCore.EntityState.Modified;
		    context.SaveChanges();
		    return recChanges;
		}
        
    }
}