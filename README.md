# C# 15 Union Check-In Demo

The same visitor check-in code, written twice: once with an `enum`, once with a C# 15 `union`. Then one new case, `Blacklisted`, is added to both, and the compiler shows which places it catches.

1. **Legacy version:** an `enum` with `_ =>` defaults, a classic `switch` statement and an `if`/`else` check, the way older code is often written.
2. **Union version:** the same five places using a C# 15 `union`, with two switch expressions that name every case and no discard.

The check-in states are made up for this demo. They are inspired by a reception desk, not taken from a real system.

## The Five Places

| # | Method | Code style |
|---|---|---|
| 1 | `BadgeColor` | Switch expression |
| 2 | `ScreenMessage` | Switch expression |
| 3 | `NotifyHost` | Classic `switch` statement |
| 4 | `OpenTurnstile` | `if`/`else` check that blocks only `Denied` |
| 5 | `AuditCode` | Switch expression with a `_ =>` discard |

## What You Need

1. [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0). C# 15 is the default language version for `net11.0`.
2. Any editor. The results come from `dotnet build`, so the editor doesn't matter.

## How to Run

```bash
git clone https://github.com/UmerFarooqSE/csharp15-union-checkin.git
cd csharp15-union-checkin
dotnet run
```

The repo builds with no warnings. `Blacklisted` doesn't exist yet. You add it in the steps below.

## Repeat the Experiment

### Step 1: Add Blacklisted to the enum

In `Legacy/Reception.cs`, add `Blacklisted` after `Denied`:

```csharp
public enum CheckInStatus
{
    Approved,
    WaitingForHost,
    Denied,
    Blacklisted
}
```

Then build:

```bash
dotnet build --no-incremental
```

### Step 2: Add Blacklisted to the union

In `Unions/Reception.cs`, add the new case type and add it to the union:

```csharp
public record Blacklisted(string Reason);

public union CheckInResult(Approved, WaitingForHost, Denied, Blacklisted);
```

Build again and look at the warnings.

### Step 3: Run it with a blacklisted visitor

Add this to the end of `Program.cs`, then run `dotnet run`:

```csharp
Console.WriteLine();
Console.WriteLine("Blacklisted visitor, legacy enum");
var legacyBlacklisted = Legacy.CheckInStatus.Blacklisted;
Console.WriteLine($"  Badge: {Legacy.Reception.BadgeColor(legacyBlacklisted)}");
Console.WriteLine($"  Audit: {Legacy.Reception.AuditCode(legacyBlacklisted)}");
Console.WriteLine($"  Turnstile opens: {Legacy.Reception.OpenTurnstile(legacyBlacklisted)}");
Legacy.Reception.NotifyHost(legacyBlacklisted, "Visitor A");
Console.WriteLine("  (end of host notification)");

Console.WriteLine();
Console.WriteLine("Blacklisted visitor, union");
CheckInResult unionBlacklisted = new Blacklisted("On the watchlist");
Console.WriteLine($"  Audit: {Reception.AuditCode(unionBlacklisted)}");
Console.WriteLine($"  Turnstile opens: {Reception.OpenTurnstile(unionBlacklisted)}");
Reception.NotifyHost(unionBlacklisted, "Visitor A");
Console.WriteLine("  (end of host notification)");
try
{
    Console.WriteLine($"  Badge: {Reception.BadgeColor(unionBlacklisted)}");
}
catch (Exception ex)
{
    Console.WriteLine($"  Badge threw: {ex.GetType().Name}");
}
```

### Step 4: Turn the warning into an error

Add this inside `<PropertyGroup>` in `UnionCheckIn.csproj`, then build:

```xml
<WarningsAsErrors>CS8509</WarningsAsErrors>
```

The two warnings from step 2 are now errors, and the build stops.

### Step 5: Rewrite the other three places as switch expressions

In `Unions/Reception.cs`, replace `NotifyHost`, `OpenTurnstile` and `AuditCode` with these versions. Each one names every case and has no `_ =>` discard:

```csharp
public static void NotifyHost(CheckInResult result, string visitor)
{
    string message = result switch
    {
        Approved a => $"{a.HostName}: {visitor} is on the way up.",
        WaitingForHost w => $"{w.HostName}: {visitor} is waiting at reception.",
        Denied => $"Front desk: {visitor} was denied entry."
    };
    Console.WriteLine(message);
}

public static bool OpenTurnstile(CheckInResult result) => result switch
{
    Approved => true,
    WaitingForHost => false,
    Denied => false
};

public static string AuditCode(CheckInResult result) => result switch
{
    Approved => "OK",
    WaitingForHost => "CHECK",
    Denied => "CHECK"
};
```

Build again. All five places now fail with `CS8509`.

### Step 6: Handle Blacklisted everywhere

Add one arm for `Blacklisted` to each of the five switch expressions in `Unions/Reception.cs`. Put a comma after the arm above it.

1. `BadgeColor`: `Blacklisted => "Black"`
2. `ScreenMessage`: `Blacklisted => "Please wait. Security has been notified."`
3. `NotifyHost`: `Blacklisted => $"Security: {visitor} is on the watchlist. Do not admit."`
4. `OpenTurnstile`: `Blacklisted => false`
5. `AuditCode`: `Blacklisted => "ALERT"`

Build, then run `dotnet run`. The union version now keeps the turnstile closed.

## Results

Tested with the .NET 11 SDK and C# 15.

| Place | Code style | Enum | Union, plain conversion | Union, every decision a switch expression |
|---|---|---|---|---|
| 1. `BadgeColor` | Switch expression | Missed | Caught | Caught |
| 2. `ScreenMessage` | Switch expression | Missed | Caught | Caught |
| 3. `NotifyHost` | Switch statement | Missed | Missed | Caught |
| 4. `OpenTurnstile` | `if`/`else` | Missed | Missed | Caught |
| 5. `AuditCode` | Switch expression with `_ =>` | Missed | Missed | Caught |
| **Total** | | **0 of 5** | **2 of 5** | **5 of 5** |

1. The union warnings were `CS8509`: the switch expression does not handle `Blacklisted`.
2. At runtime, before the rewrite, the turnstile opened for a blacklisted visitor in both versions, and the host notification printed nothing.
3. The enum gave the blacklisted visitor a red badge, only because the `_ =>` default returned "Red".
4. The union's `BadgeColor` threw `SwitchExpressionException`, because the warning was ignored.
5. With `WarningsAsErrors`, the warnings became errors and the build stopped.
6. After rewriting the other three places as switch expressions, the build failed with 5 `CS8509` errors, one per place.
7. After handling `Blacklisted` in all five places, the build passed and the turnstile stayed closed.

## Honest Notes

1. Unions only help in switch expressions with no `_ =>` discard. Switch statements, `if`/`else` chains and discards are not checked.
2. The turnstile bug is a logic problem: the check blocked one case and allowed everything else. Writing it as "allow only what's approved" would block a new case even without the compiler.
3. The rewritten `NotifyHost` also prints a message for `Denied`, which the original switch statement skipped.
4. Closed hierarchies in C# 15 also give exhaustive switch expressions. This demo only covers unions.
5. This is a small demo with five places. A real codebase has many more, in many more styles.

## License

This project is licensed under the [MIT License](LICENSE).

[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)