using System;

namespace EnjoyApp.Services;

public static class TimeIntervalHelper
{
    public static bool HasOverlap(
            TimeSpan start1,
            TimeSpan end1,
            TimeSpan start2,
            TimeSpan end2)
    {
        return start1 < end2 && start2 < end1;
    }


    public static bool IsActiveAt(
        TimeSpan start,
        TimeSpan end,
        TimeSpan now)
    {
        return start <= now && now < end;
    }

}
