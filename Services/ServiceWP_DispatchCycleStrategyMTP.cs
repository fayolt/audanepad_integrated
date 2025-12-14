using System;
using System.Linq;
using AUDANEPAD_Integrated.Models;
using AUDANEPAD_Integrated.Interfaces;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using NodaTime;

namespace AUDANEPAD_Integrated.Services
{
    public class ServiceWP_DispatchCycleStrategyMTP: IWP_DispatchCycleStrategyMTPRepository
    {
        private readonly AppDbContext context;
		private readonly ILogger<ServiceWP_DispatchCycleStrategyMTP> logger;
		public ServiceWP_DispatchCycleStrategyMTP(AppDbContext context, ILogger<ServiceWP_DispatchCycleStrategyMTP> logger)
		{
		    this.context = context;
		    this.logger = logger;
		}
		public WP_DispatchCycleStrategyMTP Add(WP_DispatchCycleStrategyMTP rec)
		{
		    rec.Transaction_Id = Guid.NewGuid().ToString();
		    context.WP_DispatchCycleStrategyMTP.Add(rec);
		    context.SaveChanges();
		    return rec;
		}

		public WP_DispatchCycleStrategyMTP Delete(string id)
		{
		    WP_DispatchCycleStrategyMTP rec = context.WP_DispatchCycleStrategyMTP.Find(id);
		    if (rec != null)
		    {
		        context.WP_DispatchCycleStrategyMTP.Remove(rec);
		        context.SaveChanges();
		    }
		    return rec;
		}

		public IEnumerable<WP_DispatchCycleStrategyMTP> GetAllRecords()
		{
		    return context.WP_DispatchCycleStrategyMTP;
		}
		public IEnumerable<WP_DispatchCycleStrategyMTP>  GetRecordsByWPCycle (string wpcycleid)
        {
            var records = context.WP_DispatchCycleStrategyMTP
                                .Where(s => s.WPCycle_id==wpcycleid)
                                .ToList();

            return records;
        }
		public WP_DispatchCycleStrategyMTP  GetRecordByDirectorateAndCycle (int dirid, string cycleid)
        {
            var rec = context.WP_DispatchCycleStrategyMTP
						.Where(s => s.Directorate_Id == dirid && s.WPCycle_id ==cycleid )
						.FirstOrDefault();
            return rec;
        }
        public WP_DispatchCycleStrategyMTP  GetRecordByMTPAndCycle (int mtpid, string cycleid)
        {
            var rec = context.WP_DispatchCycleStrategyMTP
						.Where(s => s.StrategicMTP_Id == mtpid && s.WPCycle_id ==cycleid )
						.FirstOrDefault();
            return rec;
        }

		public WP_DispatchCycleStrategyMTP  GetRecordByDirectorateearPeriod (int dirid, int yearid, int periodid)
        {
            var rec = context.WP_DispatchCycleStrategyMTP
						.Where(s => s.Directorate_Id == dirid && s.FiscalYear_Id ==yearid && s.Period_Id==periodid)
						.FirstOrDefault();
            return rec;
        }

		public WP_DispatchCycleStrategyMTP  GetRecordByDirectorateYearPeriodStartEnd (int dirid, int yearid, int periodid, LocalDate PeriodStartDate, LocalDate PeriodEndDate)
        {
            var rec = context.WP_DispatchCycleStrategyMTP
						.Where(s => s.Directorate_Id == dirid && s.FiscalYear_Id ==yearid && s.Period_Id==periodid && s.PeriodStartDate==PeriodStartDate && s.PeriodEndDate==PeriodEndDate)
						.FirstOrDefault();
            return rec;
        }


		public WP_DispatchCycleStrategyMTP GetRecord(string Id)
		{
		    return context.WP_DispatchCycleStrategyMTP.Find(Id);
		}

		public WP_DispatchCycleStrategyMTP Update(WP_DispatchCycleStrategyMTP recChanges)
		{
		    var satype = context.WP_DispatchCycleStrategyMTP.Attach(recChanges);
		    satype.State = Microsoft.EntityFrameworkCore.EntityState.Modified;
		    context.SaveChanges();
		    return recChanges;
		}
        
    }
}