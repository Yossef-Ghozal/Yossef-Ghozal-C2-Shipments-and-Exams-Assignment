#nullable enable

using System;
using System.Globalization;

// ================ 10 - Exam Time Zone Setup ================ \\

const string ExamDateTimeFormat = "yyyy-MM-dd HH:mm";

TimeZoneInfo germanyTimeZone;

try
{
    germanyTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");
}
catch (TimeZoneNotFoundException)
{
    Console.WriteLine("Required time zone data is not available on this system.");
    return;
}
catch (InvalidTimeZoneException)
{
    Console.WriteLine("Required time zone data is invalid on this system.");
    return;
}
catch (System.Security.SecurityException)
{
    Console.WriteLine("Access to required time zone data is denied.");
    return;
}

// ================ 10 - Exam Title ================ \\

string examTitle;

do
{
    if (!TryReadInput("Exam title: ", out examTitle))
    {
        return;
    }

    if (examTitle.Length == 0)
    {
        Console.WriteLine("Title cannot be empty.");
    }

} while (examTitle.Length == 0);

// ================ 10 - Exam Configuration ================ \\

if (!TryReadExamStart(out DateTime examStartLocal,
        out DateTime examStartUtc) ||
    !TryReadExamDuration(out int examDurationMinutes))
{
    return;
}

// ================ Input Handling ================ \\

bool TryReadInput(string prompt, out string input)
{
    Console.Write(prompt);
    string? rawInput = Console.ReadLine();

    if (rawInput is null)
    {
        input = string.Empty;
        Console.WriteLine();
        return false;
    }

    input = rawInput.Trim();
    return true;
}

// ================ 10 - Exam Start Validation ================ \\

bool TryReadExamStart(out DateTime localDateTime,
    out DateTime utcDateTime)
{
    localDateTime = default;
    utcDateTime = default;

    while (true)
    {
        if (!TryReadInput("Exam date in Germany (yyyy-MM-dd): ",
                out string examDateInput))
        {
            return false;
        }

        if (!TryReadInput("Exam time in Germany (HH:mm): ",
                out string examTimeInput))
        {
            return false;
        }

        string examDateTimeInput =
            $"{examDateInput} {examTimeInput}";

        bool isValidExamDateTime = DateTime.TryParseExact(
            examDateTimeInput,
            ExamDateTimeFormat,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out localDateTime);

        if (!isValidExamDateTime)
        {
            Console.WriteLine("Invalid date or time.");
            continue;
        }

        if (germanyTimeZone.IsInvalidTime(localDateTime))
        {
            Console.WriteLine("This time does not exist. Enter another time.");
            continue;
        }

        if (germanyTimeZone.IsAmbiguousTime(localDateTime))
        {
            Console.WriteLine("This time happens twice. Enter another time.");
            continue;
        }

        if (!TryConvertLocalToUtc(localDateTime, germanyTimeZone,
                out utcDateTime))
        {
            Console.WriteLine("Invalid date or time.");
            continue;
        }

        return true;
    }
}

// ================ 10 - Exam Duration Validation ================ \\

bool TryReadExamDuration(out int durationMinutes)
{
    const int MinimumDurationMinutes = 1;
    const int MaximumDurationMinutes = 480;

    durationMinutes = 0;

    while (true)
    {
        if (!TryReadInput("Duration in minutes (1-480): ",
                out string durationInput))
        {
            return false;
        }

        bool isValidDuration = int.TryParse(
            durationInput,
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out durationMinutes);

        if (isValidDuration &&
            durationMinutes >= MinimumDurationMinutes &&
            durationMinutes <= MaximumDurationMinutes)
        {
            return true;
        }

        Console.WriteLine("Invalid duration.");
    }
}

// ================ 10 - Safe Time Zone Conversion ================ \\

bool TryConvertLocalToUtc(DateTime localDateTime,
    TimeZoneInfo timeZone, out DateTime utcDateTime)
{
    utcDateTime = default;

    if (timeZone.IsInvalidTime(localDateTime) ||
        timeZone.IsAmbiguousTime(localDateTime))
    {
        return false;
    }

    long utcTicks =
        localDateTime.Ticks - timeZone.GetUtcOffset(localDateTime).Ticks;

    if (utcTicks < DateTime.MinValue.Ticks ||
        utcTicks > DateTime.MaxValue.Ticks)
    {
        return false;
    }

    utcDateTime =
        TimeZoneInfo.ConvertTimeToUtc(localDateTime, timeZone);

    return utcDateTime.Ticks == utcTicks;
}