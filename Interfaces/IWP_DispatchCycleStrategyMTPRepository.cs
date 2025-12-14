using System;
using System.Collections.Generic;
using AUDANEPAD_Integrated.Models;
using NodaTime;

namespace AUDANEPAD_Integrated.Interfaces
{
    public interface IWP_DispatchCycleStrategyMTPRepository
    {
        WP_DispatchCycleStrategyMTP GetRecord (string Id);

		IEnumerable<WP_DispatchCycleStrategyMTP> GetAllRecords();
        IEnumerable<WP_DispatchCycleStrategyMTP>  GetRecordsByWPCycle (string wpcycleid);

        WP_DispatchCycleStrategyMTP  GetRecordByDirectorateAndCycle (int dirid, string cycleid);
        WP_DispatchCycleStrategyMTP  GetRecordByMTPAndCycle (int mtpid, string cycleid);

        WP_DispatchCycleStrategyMTP  GetRecordByDirectorateearPeriod (int dirid, int yearid, int periodid);
        WP_DispatchCycleStrategyMTP  GetRecordByDirectorateYearPeriodStartEnd (int dirid, int yearid, int periodid, LocalDate PeriodStartDate, LocalDate PeriodEndDate);


		WP_DispatchCycleStrategyMTP Add(WP_DispatchCycleStrategyMTP rec);
		WP_DispatchCycleStrategyMTP Update(WP_DispatchCycleStrategyMTP recChanges);
		WP_DispatchCycleStrategyMTP Delete(string id);
         
    }
}