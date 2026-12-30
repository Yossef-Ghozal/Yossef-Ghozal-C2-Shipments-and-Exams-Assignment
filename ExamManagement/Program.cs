#nullable enable

using System;
using System.Globalization;
using System.Text;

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

const int ExamReportLabelWidth = 12;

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

// ================ 17 - Certificate Counter ================ \\

int certificateCounter = 0;

// ================ 18 - Daily Summary Variables ================ \\

StringBuilder dailyCandidateSummary = new StringBuilder();

int totalCandidates = 0;

int acceptedCandidateCount = 0;
int rejectedCandidateCount = 0;

int passedCandidateCount = 0;
int failedCandidateCount = 0;

int invalidSubmissionCount = 0;

decimal totalExamScore = 0m;
decimal highestExamScore = 0m;

// ================ 18 - Candidate Processing Loop ================ \\

while (TryProcessCandidate())
{
    if (!ShouldProcessAnotherCandidate())
    {
        break;
    }
}

PrintDailySummary();

// ================ 18 - Candidate Processing ================ \\

bool TryProcessCandidate()
{
    // ================ 12 - Candidate Name ================ \\

    string candidateFullName;
    bool isValidCandidateName;

    do
    {
        if (!TryReadInput("Candidate full name: ",
                out candidateFullName))
        {
            return false;
        }

        isValidCandidateName = TryNormalizeCandidateName(
            candidateFullName, out string normalizedCandidateName);

        if (isValidCandidateName)
        {
            candidateFullName = normalizedCandidateName;
        }
        else
        {
            Console.WriteLine(
                "Invalid name. Enter first and last name, letters only.");
        }

    } while (!isValidCandidateName);

    // ================ 12 - Candidate Location ================ \\

    const int MinimumLocationChoice = 1;
    const int MaximumLocationChoice = 4;

    int candidateLocationChoice;
    bool isValidCandidateLocation;

    do
    {
        if (!TryReadInput(
                "Location (1 Germany, 2 Egypt, 3 UAE, 4 New York): ",
                out string locationInput))
        {
            return false;
        }

        isValidCandidateLocation =
            int.TryParse(
                locationInput,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out candidateLocationChoice) &&
            candidateLocationChoice >= MinimumLocationChoice &&
            candidateLocationChoice <= MaximumLocationChoice;

        if (!isValidCandidateLocation)
        {
            Console.WriteLine(
                "Invalid location. Enter a number from 1 to 4.");
        }

    } while (!isValidCandidateLocation);

    // ================ 12 - Candidate Location Mapping ================ \\

    string candidateLocation;
    string candidateTimeZoneId;

    switch (candidateLocationChoice)
    {
        case 2:
            candidateLocation = "Egypt";
            candidateTimeZoneId = "Africa/Cairo";
            break;

        case 3:
            candidateLocation = "UAE";
            candidateTimeZoneId = "Asia/Dubai";
            break;

        case 4:
            candidateLocation = "New York";
            candidateTimeZoneId = "America/New_York";
            break;

        default: // Germany (validated above)
            candidateLocation = "Germany";
            candidateTimeZoneId = "Europe/Berlin";
            break;
    }

    // ================ 12 - Candidate Time Zone Setup ================ \\

    TimeZoneInfo candidateTimeZone;

    try
    {
        candidateTimeZone =
            TimeZoneInfo.FindSystemTimeZoneById(candidateTimeZoneId);
    }
    catch (TimeZoneNotFoundException)
    {
        Console.WriteLine("Required time zone data is not available on this system.");
        return false;
    }
    catch (InvalidTimeZoneException)
    {
        Console.WriteLine("Required time zone data is invalid on this system.");
        return false;
    }
    catch (System.Security.SecurityException)
    {
        Console.WriteLine("Access to required time zone data is denied.");
        return false;
    }

    // ================ 12 - Candidate Local Exam Times ================ \\

    if (!TryConvertUtcToLocal(examStartUtc, candidateTimeZone,
            out DateTime candidateExamStartLocal) ||
        !TryConvertUtcToLocal(examEndUtc, candidateTimeZone,
            out DateTime candidateExamEndLocal))
    {
        Console.WriteLine("Invalid date or time.");
        return false;
    }

    TimeSpan candidateExamStartOffset =
        candidateTimeZone.GetUtcOffset(examStartUtc);

    TimeSpan candidateExamEndOffset =
        candidateTimeZone.GetUtcOffset(examEndUtc);

    DateTimeOffset candidateExamStart = new DateTimeOffset(
        DateTime.SpecifyKind(
            candidateExamStartLocal, DateTimeKind.Unspecified),
        candidateExamStartOffset);

    DateTimeOffset candidateExamEnd = new DateTimeOffset(
        DateTime.SpecifyKind(
            candidateExamEndLocal, DateTimeKind.Unspecified),
        candidateExamEndOffset);

    // ================ 12 - Candidate Exam Schedule Output ================ \\

    const int CandidateScheduleLabelWidth = 16;

    StringBuilder candidateScheduleReport = new StringBuilder();

    candidateScheduleReport.AppendLine(
        $"{"Local exam start",-CandidateScheduleLabelWidth}: " +
        FormatLocalExamDateTime(candidateExamStart));

    candidateScheduleReport.AppendLine(
        $"{"Local exam end",-CandidateScheduleLabelWidth}: " +
        FormatLocalExamDateTime(candidateExamEnd));

    Console.Write(candidateScheduleReport.ToString());

    // ================ 13 - Candidate Login Time ================ \\

    if (!TryReadCandidateDateTime(
            "Local login time (yyyy-MM-dd HH:mm): ",
            candidateTimeZone, out DateTime candidateLoginUtc))
    {
        return false;
    }

    // ================ 13 - Candidate Login Eligibility ================ \\

    bool isLoginAccepted = true;

    string loginStatus;

    DateTime candidateStartUtc = examStartUtc;

    if (candidateLoginUtc < loginOpeningTimeUtc)
    {
        loginStatus = "Rejected: too early";
        isLoginAccepted = false;
    }
    else if (candidateLoginUtc > loginClosingTimeUtc ||
             candidateLoginUtc > examEndUtc)
    {
        loginStatus = "Rejected: too late";
        isLoginAccepted = false;
    }
    else if (candidateLoginUtc < examStartUtc)
    {
        TimeSpan waitingTime =
            examStartUtc - candidateLoginUtc;

        loginStatus =
            $"Accepted, wait {FormatMinutes(waitingTime)}";
    }
    else if (candidateLoginUtc == examStartUtc)
    {
        loginStatus = "Accepted on time";
    }
    else
    {
        TimeSpan lateTime =
            candidateLoginUtc - examStartUtc;

        candidateStartUtc = candidateLoginUtc;

        loginStatus =
            $"Accepted late by {FormatMinutes(lateTime)}";
    }

    Console.WriteLine(loginStatus);

    // ================ 13 - Available Exam Time ================ \\

    if (isLoginAccepted)
    {
        TimeSpan availableExamTime =
            examEndUtc - candidateStartUtc;

        Console.WriteLine(
            $"Available exam time: {FormatMinutes(availableExamTime)}");
    }

    // ================ 14 - Submission Eligibility ================ \\

    if (!isLoginAccepted)
    {
        RecordCandidate(
            candidateFullName,
            candidateLocation,
            false,
            loginStatus);

        return true;
    }

    // ================ 14 - Candidate Submission Time ================ \\

    if (!TryReadCandidateDateTime(
            "Local submission time (yyyy-MM-dd HH:mm): ",
            candidateTimeZone, out DateTime candidateSubmissionUtc))
    {
        return false;
    }

    // ================ 14 - Submission Time Validation ================ \\

    if (candidateSubmissionUtc < candidateStartUtc ||
        candidateSubmissionUtc > examEndUtc)
    {
        const string InvalidSubmissionStatus =
            "Submission rejected: outside the allowed time";

        Console.WriteLine(InvalidSubmissionStatus);

        RecordCandidate(
            candidateFullName,
            candidateLocation,
            true,
            InvalidSubmissionStatus);

        return true;
    }

    // ================ 14 - Candidate Answers Validation ================ \\

    string candidateAnswers;
    bool isValidCandidateAnswers;

    do
    {
        if (!TryReadInput("Answers (A-D, - for blank): ",
                out candidateAnswers))
        {
            return false;
        }

        candidateAnswers = NormalizeAnswerText(candidateAnswers);

        isValidCandidateAnswers = IsValidCandidateAnswers(
            candidateAnswers, numberOfQuestions);

        if (!isValidCandidateAnswers)
        {
            Console.WriteLine(
                "Invalid answers. Use A to D, or - for a blank.");
        }

    } while (!isValidCandidateAnswers);

    // ================ 15 - Answer Marking ================ \\

    StringBuilder markingLine = new StringBuilder();

    int correctAnswerCount = 0;

    for (int answerIndex = 0;
         answerIndex < numberOfQuestions;
         answerIndex++)
    {
        char candidateAnswer = candidateAnswers[answerIndex];
        char correctAnswer = answerKey[answerIndex];

        if (candidateAnswer == '-')
        {
            markingLine.Append('-');
        }
        else if (candidateAnswer == correctAnswer)
        {
            markingLine.Append('+');
            correctAnswerCount++;
        }
        else
        {
            markingLine.Append('x');
        }
    }

    // ================ 15 - Score Calculation ================ \\

    decimal examScore =
        correctAnswerCount * 100m / numberOfQuestions;

    // ================ 15 - Grade Calculation ================ \\

    string examGrade = GetExamGrade(examScore);

    // ================ 16 - Used Exam Time ================ \\

    TimeSpan usedExamTime =
        candidateSubmissionUtc - candidateStartUtc;

    // ================ 16 - Result Values Formatting ================ \\

    string usedExamTimeText = FormatMinutes(usedExamTime);
    string examScoreText = FormatExamScore(examScore);

    // ================ 16 - Exam Result Report ================ \\

    const int ResultLabelWidth = 12;
    const int ResultSeparatorWidth = 40;

    StringBuilder examResultReport = new StringBuilder();

    string resultSeparator = new string('=', ResultSeparatorWidth);
    string resultTitle = "EXAM RESULT";

    void AppendResultLine(string label, string value)
    {
        examResultReport.AppendLine(
            $"{label,-ResultLabelWidth} : {value}");
    }

    examResultReport.AppendLine(resultSeparator);

    examResultReport.AppendLine(
        resultTitle.PadLeft(
            (ResultSeparatorWidth + resultTitle.Length) / 2));

    examResultReport.AppendLine(resultSeparator);

    AppendResultLine("Candidate", candidateFullName);
    AppendResultLine("Exam", examTitle);
    AppendResultLine("Location", candidateLocation);
    AppendResultLine("Used time", usedExamTimeText);

    examResultReport.AppendLine();

    AppendResultLine("Answer key", answerKey);
    AppendResultLine("Your answers", candidateAnswers);
    AppendResultLine("Marking", markingLine.ToString());

    AppendResultLine("Correct", $"{correctAnswerCount} of {numberOfQuestions}");

    AppendResultLine("Score", examScoreText);
    AppendResultLine("Grade", examGrade);

    examResultReport.AppendLine(resultSeparator);

    Console.Write(examResultReport.ToString());

    // ================ 17 - Certificate Eligibility ================ \\

    if (examGrade != "Fail")
    {
        PrintCertificate(
            candidateFullName, examGrade, candidateSubmissionUtc);
    }

    // ================ 18 - Completed Candidate ================ \\

    RecordCandidate(
        candidateFullName,
        candidateLocation,
        true,
        $"{examGrade} {examScoreText}",
        examScore);

    return true;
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

bool IsValidAnswerKey(string key)
{
    if (key.Length == 0)
    {
        return false;
    }

    foreach (char answer in key)
    {
        if (answer < 'A' || answer > 'D')
        {
            return false;
        }
    }

    return true;
}

// ================ 12 - Candidate Name Normalization ================ \\

bool TryNormalizeCandidateName(string candidateName,
    out string normalizedName)
{
    const int MinimumNameWords = 2;

    normalizedName = string.Empty;

    StringBuilder nameBuilder = new StringBuilder();

    int wordCount = 0;
    bool isStartOfWord = true;

    foreach (char character in candidateName)
    {
        if (character == ' ')
        {
            isStartOfWord = true;
            continue;
        }

        if (!char.IsLetter(character))
        {
            return false;
        }

        if (isStartOfWord)
        {
            if (nameBuilder.Length > 0)
            {
                nameBuilder.Append(' ');
            }

            nameBuilder.Append(char.ToUpperInvariant(character));

            wordCount++;
            isStartOfWord = false;
        }
        else
        {
            nameBuilder.Append(char.ToLowerInvariant(character));
        }
    }

    if (wordCount < MinimumNameWords)
    {
        return false;
    }

    normalizedName = nameBuilder.ToString();

    return true;
}

// ================ 12 - Local Exam Date and Time Formatting ================ \\

string FormatLocalExamDateTime(DateTimeOffset dateTime)
{
    const string LocalExamDateTimeFormat = "yyyy-MM-dd HH:mm zzz";

    return dateTime.ToString(
        LocalExamDateTimeFormat,
        CultureInfo.InvariantCulture);
}

// ================ 13 - Candidate Date and Time Validation ================ \\

bool TryReadCandidateDateTime(string prompt,
    TimeZoneInfo timeZone, out DateTime utcDateTime)
{
    utcDateTime = default;

    while (true)
    {
        if (!TryReadInput(prompt, out string dateTimeInput))
        {
            return false;
        }

        bool isValidDateTime = DateTime.TryParseExact(
            dateTimeInput,
            ExamDateTimeFormat,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime localDateTime);

        if (!isValidDateTime)
        {
            Console.WriteLine("Invalid date or time.");
            continue;
        }

        if (timeZone.IsInvalidTime(localDateTime))
        {
            Console.WriteLine("This time does not exist. Enter another time.");
            continue;
        }

        if (timeZone.IsAmbiguousTime(localDateTime))
        {
            Console.WriteLine("This time happens twice. Enter another time.");
            continue;
        }

        if (!TryConvertLocalToUtc(localDateTime, timeZone,
                out utcDateTime))
        {
            Console.WriteLine("Invalid date or time.");
            continue;
        }

        return true;
    }
}

// ================ 13 - Minutes Formatting ================ \\

string FormatMinutes(TimeSpan duration)
{
    long totalMinutes =
        duration.Ticks / TimeSpan.TicksPerMinute;

    string minuteUnit =
        totalMinutes == 1 ? "minute" : "minutes";

    return $"{totalMinutes} {minuteUnit}";
}

// ================ 14 - Answer Character and Length Validation ================ \\

bool IsValidCandidateAnswers(string candidateAnswers,
    int expectedAnswerCount)
{
    if (candidateAnswers.Length != expectedAnswerCount)
    {
        return false;
    }

    foreach (char answer in candidateAnswers)
    {
        if (answer != '-' && (answer < 'A' || answer > 'D'))
        {
            return false;
        }
    }

    return true;
}

// ================ 15 - Exam Grade Classification ================ \\

string GetExamGrade(decimal score)
{
    if (score >= 90)
    {
        return "Excellent";
    }

    if (score >= 80)
    {
        return "Very Good";
    }

    if (score >= 70)
    {
        return "Good";
    }

    if (score >= 60)
    {
        return "Pass";
    }

    return "Fail";
}

// ================ 16 - Exam Score Formatting ================ \\

string FormatExamScore(decimal score)
{
    return $"{score.ToString("F2", CultureInfo.InvariantCulture)}%";
}

// ================ 17 - Certificate Generation ================ \\

void PrintCertificate(string fullName, string grade,
    DateTime submissionUtc)
{
    const int CertificateValidityYears = 2;

    if (!TryConvertUtcToLocal(submissionUtc, germanyTimeZone,
            out DateTime submissionInGermany) ||
        submissionInGermany.Year >
            DateTime.MaxValue.Year - CertificateValidityYears)
    {
        Console.WriteLine(
            "Certificate date is outside the supported range.");
        return;
    }

    DateTime certificateIssueDate = submissionInGermany.Date;

    DateTime certificateExpiryDate =
        certificateIssueDate.AddYears(CertificateValidityYears);

    // ================ 17 - Certificate Initials ================ \\

    int lastNameStartIndex = fullName.LastIndexOf(' ') + 1;

    string candidateInitials =
        $"{fullName[0]}{fullName[lastNameStartIndex]}";

    // ================ 17 - Certificate Number ================ \\

    certificateCounter++;

    string certificateDateCode =
        certificateIssueDate.ToString(
            "yyyyMMdd", CultureInfo.InvariantCulture);

    string certificateSequence =
        certificateCounter.ToString(
            "D4", CultureInfo.InvariantCulture);

    string certificateNumber =
        $"CERT-{certificateDateCode}-" +
        $"{candidateInitials}-{certificateSequence}";

    // ================ 17 - Certificate Template ================ \\

    StringBuilder certificate = new StringBuilder();

    certificate.AppendLine("Certificate {NUMBER}");

    certificate.AppendLine(
        "This certifies that {NAME} passed {EXAM}");

    certificate.AppendLine(
        "with grade {GRADE} on {DATE}. Valid until {EXPIRY}.");

    // ================ 17 - Certificate Replacement ================ \\

    certificate.Replace("{NUMBER}", certificateNumber);

    certificate.Replace("{NAME}", fullName);

    certificate.Replace("{GRADE}", grade);

    certificate.Replace("{DATE}",
        certificateIssueDate.ToString(
            "yyyy-MM-dd", CultureInfo.InvariantCulture));

    certificate.Replace("{EXPIRY}",
        certificateExpiryDate.ToString(
            "yyyy-MM-dd", CultureInfo.InvariantCulture));

    certificate.Replace("{EXAM}", examTitle);

    Console.Write(certificate.ToString());
}

// ================ 18 - Daily Candidate Recording ================ \\

void RecordCandidate(string fullName, string location,
    bool loginAccepted, string status, decimal? score = null)
{
    totalCandidates++;

    dailyCandidateSummary.AppendLine(
        $"{totalCandidates}. {fullName} | {location} | {status}");

    // ================ 18 - Login Statistics ================ \\

    if (!loginAccepted)
    {
        rejectedCandidateCount++;
        return;
    }

    acceptedCandidateCount++;

    // ================ 18 - Submission Statistics ================ \\

    if (!score.HasValue)
    {
        invalidSubmissionCount++;
        return;
    }

    // ================ 18 - Grade Statistics ================ \\

    decimal candidateScore = score.Value;

    if (GetExamGrade(candidateScore) == "Fail")
    {
        failedCandidateCount++;
    }
    else
    {
        passedCandidateCount++;
    }

    // ================ 18 - Score Statistics ================ \\

    totalExamScore += candidateScore;

    if (candidateScore > highestExamScore)
    {
        highestExamScore = candidateScore;
    }
}

// ================ 18 - Continue Processing ================ \\

bool ShouldProcessAnotherCandidate()
{
    while (true)
    {
        if (!TryReadInput("Process another candidate? (Y/N): ",
                out string processAnotherCandidateChoice))
        {
            return false;
        }

        processAnotherCandidateChoice =
            processAnotherCandidateChoice.ToUpperInvariant();

        if (processAnotherCandidateChoice == "Y")
        {
            return true;
        }

        if (processAnotherCandidateChoice == "N")
        {
            return false;
        }

        Console.WriteLine("Invalid choice. Enter Y or N.");
    }
}

// ================ 18 - Daily Summary Output ================ \\

void PrintDailySummary()
{
    const int SummaryLabelWidth = 18;

    dailyCandidateSummary.Insert(
        0, $"CANDIDATES TODAY: {totalCandidates}{Environment.NewLine}");

    // ================ 18 - Average and Highest Score ================ \\

    int scoredCandidateCount =
        passedCandidateCount + failedCandidateCount;

    string averageScoreText = "N/A";
    string highestScoreText = "N/A";

    if (scoredCandidateCount > 0)
    {
        decimal averageScore =
            totalExamScore / scoredCandidateCount;

        averageScoreText = FormatExamScore(averageScore);

        highestScoreText = FormatExamScore(highestExamScore);
    }

    // ================ 18 - Daily Statistics Formatting ================ \\

    void AppendSummaryLine(string label, string value)
    {
        dailyCandidateSummary.AppendLine(
            $"{label,-SummaryLabelWidth} : {value}");
    }

    dailyCandidateSummary.AppendLine();

    AppendSummaryLine("Accepted",
        acceptedCandidateCount.ToString(CultureInfo.InvariantCulture));

    AppendSummaryLine("Rejected",
        rejectedCandidateCount.ToString(CultureInfo.InvariantCulture));

    AppendSummaryLine("Passed",
        passedCandidateCount.ToString(CultureInfo.InvariantCulture));

    AppendSummaryLine("Failed",
        failedCandidateCount.ToString(CultureInfo.InvariantCulture));

    AppendSummaryLine("Invalid submission",
        invalidSubmissionCount.ToString(CultureInfo.InvariantCulture));

    AppendSummaryLine("Average score", averageScoreText);

    AppendSummaryLine("Highest score", highestScoreText);

    Console.Write(dailyCandidateSummary.ToString());
}