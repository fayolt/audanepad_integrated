using System;
using System.Collections.Generic;
using AUDANEPAD_Integrated.Models;
using NodaTime;

namespace AUDANEPAD_Integrated.Interfaces
{
    public interface IWP_DispatchCycleStrategyPriorityRepository
    {

        WP_DispatchCycleStrategyPriority GetRecord (string Id);

        IEnumerable<WP_DispatchCycleStrategyPriority> GetAllRecords();
        IEnumerable<WP_DispatchCycleStrategyPriority>  GetRecordsByWPCycle (string wpcycleid);

        WP_DispatchCycleStrategyPriority  GetRecordByDirectorateAndCycle (int dirid, string cycleid);
        WP_DispatchCycleStrategyPriority  GetRecordByStrategicPriorityAndCycle (int strategicpriorityid, string cycleid);

        WP_DispatchCycleStrategyPriority  GetRecordByDirectorateearPeriod (int dirid, int yearid, int periodid);
        WP_DispatchCycleStrategyPriority  GetRecordByDirectorateYearPeriodStartEnd (int dirid, int yearid, int periodid, LocalDate PeriodStartDate, LocalDate PeriodEndDate);


        WP_DispatchCycleStrategyPriority Add(WP_DispatchCycleStrategyPriority rec);
        WP_DispatchCycleStrategyPriority Update(WP_DispatchCycleStrategyPriority recChanges);
        WP_DispatchCycleStrategyPriority Delete(string id);         
    }
}