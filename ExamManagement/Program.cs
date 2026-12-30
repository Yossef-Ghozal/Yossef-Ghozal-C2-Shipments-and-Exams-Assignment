#nullable enable

using System;
using System.Text;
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

const int LoginOpeningMinutesBeforeStart = 30;
const int LoginClosingMinutesAfterStart = 15;

DateTime examStartLocal;
DateTime examStartUtc;

DateTime examEndLocal;
DateTime examEndUtc;

DateTime loginOpeningTimeUtc;
DateTime loginClosingTimeUtc;

int examDurationMinutes;

while (true)
{
    if (!TryReadExamStart(out examStartLocal,
            out examStartUtc) ||
        !TryReadExamDuration(out examDurationMinutes))
    {
        return;
    }

    // ================ 10 - Exam Schedule Calculation ================ \\

    try
    {
        examEndUtc =
            examStartUtc.AddMinutes(examDurationMinutes);

        loginOpeningTimeUtc =
            examStartUtc.AddMinutes(-LoginOpeningMinutesBeforeStart);

        loginClosingTimeUtc =
            examStartUtc.AddMinutes(LoginClosingMinutesAfterStart);
    }
    catch (ArgumentOutOfRangeException)
    {
        Console.WriteLine("Invalid date or time.");
        continue;
    }

    if (!TryConvertUtcToLocal(examEndUtc, germanyTimeZone,
            out examEndLocal))
    {
        Console.WriteLine("Invalid date or time.");
        continue;
    }

    break;
}



// ================ 11 - Answer Key Validation ================ \\

string answerKey;
bool isValidAnswerKey;

do
{
    if (!TryReadInput("Answer key: ", out answerKey))
    {
        return;
    }

    answerKey = NormalizeAnswerText(answerKey);

    isValidAnswerKey = IsValidAnswerKey(answerKey);

    if (!isValidAnswerKey)
    {
        Console.WriteLine(
            "Invalid answer key. Use the letters A to D only.");
    }

} while (!isValidAnswerKey);

// ================ 11 - Question Count ================ \\

int numberOfQuestions = answerKey.Length;


// ================ 10 - Official Exam Times ================ \\

const int ExamReportLabelWidth = 17;

StringBuilder examScheduleReport = new StringBuilder();

void AppendExamScheduleLine(string label, string value)
{
    examScheduleReport.AppendLine(
        $"{label,-ExamReportLabelWidth} : {value}");
}

AppendExamScheduleLine("Exam", examTitle);

AppendExamScheduleLine("Germany",
    $"{FormatExamDateTime(examStartLocal)} to " +
    $"{FormatExamDateTime(examEndLocal)}");

AppendExamScheduleLine("UTC",
    $"{FormatExamDateTime(examStartUtc)} to " +
    $"{FormatExamDateTime(examEndUtc)}");

AppendExamScheduleLine("Login opens",
    $"{FormatExamDateTime(loginOpeningTimeUtc)} UTC");

AppendExamScheduleLine("Login closes",
    $"{FormatExamDateTime(loginClosingTimeUtc)} UTC");

Console.Write(examScheduleReport.ToString());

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


// ================ 10 - Safe UTC to Local Conversion ================ \\

bool TryConvertUtcToLocal(DateTime utcDateTime,
    TimeZoneInfo timeZone, out DateTime localDateTime)
{
    localDateTime = default;

    long localTicks =
        utcDateTime.Ticks + timeZone.GetUtcOffset(utcDateTime).Ticks;

    if (localTicks < DateTime.MinValue.Ticks ||
        localTicks > DateTime.MaxValue.Ticks)
    {
        return false;
    }

    localDateTime =
        TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, timeZone);

    return localDateTime.Ticks == localTicks;
}

// ================ 10 - Exam Date and Time Formatting ================ \\

string FormatExamDateTime(DateTime dateTime)
{
    return dateTime.ToString(
        ExamDateTimeFormat,
        CultureInfo.InvariantCulture);
}


// ================ 11 - Answer Text Normalization ================ \\

string NormalizeAnswerText(string answerText)
{
    return answerText
        .Replace(" ", string.Empty)
        .ToUpperInvariant();
}

// ================ 11 - Answer Key Character Validation ================ \\

bool IsValidAnswerKey(string answerKey)
{
    if (answerKey.Length == 0)
    {
        return false;
    }

    foreach (char answer in answerKey)
    {
        if (answer < 'A' || answer > 'D')
        {
            return false;
        }
    }

    return true;
}
