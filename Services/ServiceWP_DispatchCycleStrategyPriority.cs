using System;
using System.Linq;
using AUDANEPAD_Integrated.Models;
using AUDANEPAD_Integrated.Interfaces;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using NodaTime;


namespace AUDANEPAD_Integrated.Services
{
    public class ServiceWP_DispatchCycleStrategyPriority: IWP_DispatchCycleStrategyPriorityRepository
    {
        private readonly AppDbContext context;
		private readonly ILogger<ServiceWP_DispatchCycleStrategyPriority> logger;
		public ServiceWP_DispatchCycleStrategyPriority(AppDbContext context, ILogger<ServiceWP_DispatchCycleStrategyPriority> logger)
		{
		    this.context = context;
		    this.logger = logger;
		}
		public WP_DispatchCycleStrategyPriority Add(WP_DispatchCycleStrategyPriority rec)
		{
		    rec.Transaction_Id = Guid.NewGuid().ToString();
		    context.WP_DispatchCycleStrategyPriority.Add(rec);
		    context.SaveChanges();
		    return rec;
		}

		public WP_DispatchCycleStrategyPriority Delete(string id)
		{
		    WP_DispatchCycleStrategyPriority rec = context.WP_DispatchCycleStrategyPriority.Find(id);
		    if (rec != null)
		    {
		        context.WP_DispatchCycleStrategyPriority.Remove(rec);
		        context.SaveChanges();
		    }
		    return rec;
		}

		public IEnumerable<WP_DispatchCycleStrategyPriority> GetAllRecords()
		{
		    return context.WP_DispatchCycleStrategyPriority;
		}
		public IEnumerable<WP_DispatchCycleStrategyPriority>  GetRecordsByWPCycle (string wpcycleid)
        {
            var records = context.WP_DispatchCycleStrategyPriority
                                .Where(s => s.WPCycle_id==wpcycleid)
                                .ToList();

            return records;
        }
		public WP_DispatchCycleStrategyPriority  GetRecordByDirectorateAndCycle (int dirid, string cycleid)
        {
            var rec = context.WP_DispatchCycleStrategyPriority
						.Where(s => s.Directorate_Id == dirid && s.WPCycle_id ==cycleid )
						.FirstOrDefault();
            return rec;
        }

        public WP_DispatchCycleStrategyPriority  GetRecordByStrategicPriorityAndCycle (int strategicpriorityid, string cycleid)
        {
            var rec = context.WP_DispatchCycleStrategyPriority
						.Where(s => s.StrategicPriority_Id == strategicpriorityid && s.WPCycle_id ==cycleid )
						.FirstOrDefault();
            return rec;
        }

		public WP_DispatchCycleStrategyPriority  GetRecordByDirectorateearPeriod (int dirid, int yearid, int periodid)
        {
            var rec = context.WP_DispatchCycleStrategyPriority
						.Where(s => s.Directorate_Id == dirid && s.FiscalYear_Id ==yearid && s.Period_Id==periodid)
						.FirstOrDefault();
            return rec;
        }

		public WP_DispatchCycleStrategyPriority  GetRecordByDirectorateYearPeriodStartEnd (int dirid, int yearid, int periodid, LocalDate PeriodStartDate, LocalDate PeriodEndDate)
        {
            var rec = context.WP_DispatchCycleStrategyPriority
						.Where(s => s.Directorate_Id == dirid && s.FiscalYear_Id ==yearid && s.Period_Id==periodid && s.PeriodStartDate==PeriodStartDate && s.PeriodEndDate==PeriodEndDate)
						.FirstOrDefault();
            return rec;
        }


		public WP_DispatchCycleStrategyPriority GetRecord(string Id)
		{
		    return context.WP_DispatchCycleStrategyPriority.Find(Id);
		}

		public WP_DispatchCycleStrategyPriority Update(WP_DispatchCycleStrategyPriority recChanges)
		{
		    var satype = context.WP_DispatchCycleStrategyPriority.Attach(recChanges);
		    satype.State = Microsoft.EntityFrameworkCore.EntityState.Modified;
		    context.SaveChanges();
		    return recChanges;
		}
        
    }
}