using Legacy = UnionCheckIn.Legacy;
using UnionCheckIn.Unions;

Console.WriteLine("Legacy enum version");
Console.WriteLine($"  Denied badge: {Legacy.Reception.BadgeColor(Legacy.CheckInStatus.Denied)}");
Console.WriteLine($"  Denied turnstile opens: {Legacy.Reception.OpenTurnstile(Legacy.CheckInStatus.Denied)}");

Console.WriteLine("Union version");
CheckInResult denied = new Denied("No appointment");
Console.WriteLine($"  Denied badge: {Reception.BadgeColor(denied)}");
Console.WriteLine($"  Denied turnstile opens: {Reception.OpenTurnstile(denied)}");
