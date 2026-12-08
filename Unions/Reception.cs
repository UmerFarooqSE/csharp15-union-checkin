namespace UnionCheckIn.Unions;

public record Approved(string HostName);
public record WaitingForHost(string HostName);
public record Denied(string Reason);

public union CheckInResult(Approved, WaitingForHost, Denied);

public static class Reception
{
    // 1. Switch expression, every case listed, no discard
    public static string BadgeColor(CheckInResult result) => result switch
    {
        Approved => "Green",
        WaitingForHost => "Yellow",
        Denied => "Red"
    };

    // 2. Switch expression, every case listed, no discard
    public static string ScreenMessage(CheckInResult result) => result switch
    {
        Approved a => $"Welcome! {a.HostName} is expecting you.",
        WaitingForHost w => $"Please wait. {w.HostName} has been notified.",
        Denied => "Please see the front desk."
    };

    // 3. Classic switch statement
    public static void NotifyHost(CheckInResult result, string visitor)
    {
        switch (result)
        {
            case Approved a:
                Console.WriteLine($"{a.HostName}: {visitor} is on the way up.");
                break;
            case WaitingForHost w:
                Console.WriteLine($"{w.HostName}: {visitor} is waiting at reception.");
                break;
        }
    }

    // 4. if/else check
    public static bool OpenTurnstile(CheckInResult result)
    {
        if (result is Denied)
            return false;

        return true;
    }

    // 5. Switch expression that keeps a discard arm
    public static string AuditCode(CheckInResult result) => result switch
    {
        Approved => "OK",
        _ => "CHECK"
    };
}
