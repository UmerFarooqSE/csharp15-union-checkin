namespace UnionCheckIn.Legacy;

public enum CheckInStatus
{
    Approved,
    WaitingForHost,
    Denied
}

public static class Reception
{
    // 1. Switch expression with a discard arm
    public static string BadgeColor(CheckInStatus status) => status switch
    {
        CheckInStatus.Approved => "Green",
        CheckInStatus.WaitingForHost => "Yellow",
        _ => "Red"
    };

    // 2. Switch expression that lists every case, plus a discard arm
    public static string ScreenMessage(CheckInStatus status) => status switch
    {
        CheckInStatus.Approved => "Welcome! Please collect your badge.",
        CheckInStatus.WaitingForHost => "Please wait. Your host has been notified.",
        CheckInStatus.Denied => "Please see the front desk.",
        _ => "Please see the front desk."
    };

    // 3. Classic switch statement
    public static void NotifyHost(CheckInStatus status, string visitor)
    {
        switch (status)
        {
            case CheckInStatus.Approved:
                Console.WriteLine($"Host: {visitor} is on the way up.");
                break;
            case CheckInStatus.WaitingForHost:
                Console.WriteLine($"Host: {visitor} is waiting at reception.");
                break;
        }
    }

    // 4. if/else check
    public static bool OpenTurnstile(CheckInStatus status)
    {
        if (status == CheckInStatus.Denied)
            return false;

        return true;
    }

    // 5. Switch expression that only names one case
    public static string AuditCode(CheckInStatus status) => status switch
    {
        CheckInStatus.Approved => "OK",
        _ => "CHECK"
    };
}
