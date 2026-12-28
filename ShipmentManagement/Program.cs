#nullable enable

using System;
using System.Globalization;
using System.Text;

// ================ 09 - Daily Summary Variables ================ \\

StringBuilder dailyShipmentSummary = new StringBuilder();

int totalShipments = 0;
int scheduledShipmentCount = 0;
int inTransitShipmentCount = 0;
int overdueShipmentCount = 0;
int deliveredOnTimeShipmentCount = 0;
int deliveredLateShipmentCount = 0;

long totalTripMinutes = 0;

// ================ 04 - Time Zone Setup ================ \\

const string RegistrationDateTimeFormat = "yyyy-MM-dd HH:mm";

TimeZoneInfo berlinTimeZone;
TimeZoneInfo cairoTimeZone;
TimeZoneInfo dubaiTimeZone;

try
{
    berlinTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");
    cairoTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Africa/Cairo");
    dubaiTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Dubai");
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

// ================ 07 - Fixed Current Time ================ \\

DateTime currentDateTimeUtc = new DateTime(
    2026, 12, 24, 15, 0, 0, DateTimeKind.Utc);

// ================ 09 - Shipment Processing Loop ================ \\

while (true)
{
    // ================ 01 - Shipment Reference ================ \\

    const string ShipmentReferencePrefix = "SH-";
    const int ShipmentReferenceLength = 7;

    string shipmentReference;
    bool isValidShipmentReference;

    do
    {
        if (!TryReadInput("Shipment reference: ", out shipmentReference))
        {
            PrintDailySummary();
            return;
        }

        shipmentReference = shipmentReference.ToUpperInvariant();

        isValidShipmentReference =
            shipmentReference.Length == ShipmentReferenceLength &&
            shipmentReference.StartsWith(ShipmentReferencePrefix,
                StringComparison.Ordinal);

        if (isValidShipmentReference)
        {
            for (int characterIndex = ShipmentReferencePrefix.Length;
                 characterIndex < shipmentReference.Length;
                 characterIndex++)
            {
                if (shipmentReference[characterIndex] < '0' ||
                    shipmentReference[characterIndex] > '9')
                {
                    isValidShipmentReference = false;
                    break;
                }
            }
        }

        if (!isValidShipmentReference)
        {
            Console.WriteLine("Invalid reference. Use SH- and 4 digits.");
        }

    } while (!isValidShipmentReference);

    // ================ 02 - Customer Name ================ \\

    string customerName;
    bool isValidCustomerName;

    do
    {
        if (!TryReadInput("Customer name: ", out customerName))
        {
            PrintDailySummary();
            return;
        }

        isValidCustomerName = customerName.Length > 0;

        foreach (char character in customerName)
        {
            if (!char.IsLetter(character) && character != ' ')
            {
                isValidCustomerName = false;
                break;
            }
        }

        if (!isValidCustomerName)
        {
            Console.WriteLine("Invalid name. Use letters and spaces only.");
        }

    } while (!isValidCustomerName);

    StringBuilder normalizedCustomerName = new StringBuilder();

    bool isStartOfWord = true;

    foreach (char character in customerName)
    {
        if (character == ' ')
        {
            if (!isStartOfWord)
            {
                normalizedCustomerName.Append(' ');
                isStartOfWord = true;
            }
        }
        else
        {
            if (isStartOfWord)
            {
                normalizedCustomerName.Append(char.ToUpperInvariant(character));
            }
            else
            {
                normalizedCustomerName.Append(char.ToLowerInvariant(character));
            }

            isStartOfWord = false;
        }
    }

    customerName = normalizedCustomerName.ToString();

    // ================ 03 - Shipment Route ================ \\

    string originCenter;
    string destinationCenter;

    do
    {
        if (!TryReadInput("Origin: ", out string originInput))
        {
            PrintDailySummary();
            return;
        }

        originCenter = NormalizeCenterName(originInput);

        if (originCenter == string.Empty)
        {
            Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
        }

    } while (originCenter == string.Empty);

    do
    {
        if (!TryReadInput("Destination: ", out string destinationInput))
        {
            PrintDailySummary();
            return;
        }

        destinationCenter = NormalizeCenterName(destinationInput);

        if (destinationCenter == string.Empty)
        {
            Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
        }
        else if (destinationCenter == originCenter)
        {
            Console.WriteLine("Destination must be different from origin.");
        }

    } while (destinationCenter == string.Empty || destinationCenter == originCenter);

    // ================ 03 - Shipment Category ================ \\

    string shipmentCategory;

    do
    {
        if (!TryReadInput("Category (Express / Standard / Heavy Cargo): ",
                out shipmentCategory))
        {
            PrintDailySummary();
            return;
        }

        shipmentCategory = shipmentCategory.ToUpperInvariant();

        switch (shipmentCategory)
        {
            case "EXPRESS":
                shipmentCategory = "Express";
                break;

            case "STANDARD":
                shipmentCategory = "Standard";
                break;

            case "HEAVY CARGO":
                shipmentCategory = "Heavy Cargo";
                break;

            default:
                shipmentCategory = string.Empty;
                break;
        }

        if (shipmentCategory == string.Empty)
        {
            Console.WriteLine("Unknown category.");
        }

    } while (shipmentCategory == string.Empty);

    // ================ 04 - Registration Date and Time ================ \\

    DateTime registrationDateTime;

    TimeZoneInfo originTimeZone = GetCenterTimeZone(originCenter);
    TimeZoneInfo destinationTimeZone = GetCenterTimeZone(destinationCenter);

    DateTime dispatchDateTimeLocal;
    DateTime dispatchDateTimeUtc;
    DateTime destinationDispatchDateTime;
    DateTime deliveryDeadlineLocal;
    DateTime deliveryDeadlineUtc;

    while (true)
    {
        if (!TryReadInput("Registration date (yyyy-MM-dd): ",
                out string registrationDateInput))
        {
            PrintDailySummary();
            return;
        }

        if (!TryReadInput("Registration time (HH:mm): ",
                out string registrationTimeInput))
        {
            PrintDailySummary();
            return;
        }

        string registrationDateTimeInput =
            $"{registrationDateInput} {registrationTimeInput}";

        bool isValidRegistrationDateTime = DateTime.TryParseExact(
            registrationDateTimeInput,
            RegistrationDateTimeFormat,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out registrationDateTime);

        if (!isValidRegistrationDateTime)
        {
            Console.WriteLine("Invalid date or time.");
            continue;
        }

        if (originTimeZone.IsInvalidTime(registrationDateTime))
        {
            Console.WriteLine("This time does not exist. Enter another time.");
            continue;
        }

        if (originTimeZone.IsAmbiguousTime(registrationDateTime))
        {
            Console.WriteLine("This time happens twice. Enter another time.");
            continue;
        }

        if (!TryConvertLocalToUtc(registrationDateTime, originTimeZone, out _))
        {
            Console.WriteLine("Invalid date or time.");
            continue;
        }

        // ================ 05 - Dispatch Calculation ================ \\

        TimeSpan originOpeningTime;
        TimeSpan originCutoffTime;

        switch (originCenter)
        {
            case "Cairo":
                originOpeningTime = TimeSpan.FromHours(9);
                originCutoffTime = TimeSpan.FromHours(14);
                break;

            case "Dubai":
                originOpeningTime = TimeSpan.FromHours(8);
                originCutoffTime = TimeSpan.FromHours(16);
                break;

            default: // Berlin (validated in Task 03)
                originOpeningTime = TimeSpan.FromHours(8);
                originCutoffTime = TimeSpan.FromHours(15);
                break;
        }

        dispatchDateTimeLocal = registrationDateTime;

        try
        {
            if (!IsWorkingDay(originCenter, registrationDateTime.DayOfWeek) ||
                registrationDateTime.TimeOfDay > originCutoffTime)
            {
                do
                {
                    dispatchDateTimeLocal = dispatchDateTimeLocal.Date.AddDays(1);
                } while (!IsWorkingDay(originCenter, dispatchDateTimeLocal.DayOfWeek));

                dispatchDateTimeLocal = dispatchDateTimeLocal.Date.Add(originOpeningTime);
            }
            else if (registrationDateTime.TimeOfDay < originOpeningTime)
            {
                dispatchDateTimeLocal = registrationDateTime.Date.Add(originOpeningTime);
            }
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Invalid date or time.");
            continue;
        }

        // ================ 05 - Dispatch Time Conversion ================ \\

        if (!TryConvertLocalToUtc(dispatchDateTimeLocal, originTimeZone,
                out dispatchDateTimeUtc) ||
            !TryConvertUtcToLocal(dispatchDateTimeUtc, destinationTimeZone,
                out destinationDispatchDateTime))
        {
            Console.WriteLine("Invalid date or time.");
            continue;
        }

        // ================ 06 - Delivery Requirements ================ \\

        int requiredDeliveryDays;
        TimeSpan destinationClosingTime;

        switch (shipmentCategory)
        {
            case "Express":
                requiredDeliveryDays = 1;
                break;

            case "Standard":
                requiredDeliveryDays = 3;
                break;

            default: // Heavy Cargo (validated in Task 03)
                requiredDeliveryDays = 5;
                break;
        }

        switch (destinationCenter)
        {
            case "Cairo":
                destinationClosingTime = TimeSpan.FromHours(16);
                break;

            case "Dubai":
                destinationClosingTime = TimeSpan.FromHours(18);
                break;

            default: // Berlin (validated in Task 03)
                destinationClosingTime = TimeSpan.FromHours(17);
                break;
        }

        // ================ 06 - Delivery Deadline Calculation ================ \\

        deliveryDeadlineLocal = destinationDispatchDateTime.Date;
        int countedWorkingDays = 0;

        try
        {
            while (countedWorkingDays < requiredDeliveryDays)
            {
                deliveryDeadlineLocal = deliveryDeadlineLocal.AddDays(1);

                if (IsWorkingDay(destinationCenter, deliveryDeadlineLocal.DayOfWeek))
                {
                    countedWorkingDays++;
                }
            }

            deliveryDeadlineLocal = deliveryDeadlineLocal.Date.Add(destinationClosingTime);
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Invalid date or time.");
            continue;
        }

        if (!TryConvertLocalToUtc(deliveryDeadlineLocal, destinationTimeZone,
                out deliveryDeadlineUtc))
        {
            Console.WriteLine("Invalid date or time.");
            continue;
        }

        break;
    }

    // ================ 07 - Delivery Validation ================ \\

    bool isDelivered;

    DateTime? actualDeliveryDateTimeLocal = null;
    DateTime? actualDeliveryDateTimeUtc = null;

    while (true)
    {
        if (!TryReadInput("Delivered? (Y/N): ", out string deliveryChoice))
        {
            PrintDailySummary();
            return;
        }

        deliveryChoice = deliveryChoice.ToUpperInvariant();

        if (deliveryChoice == "Y" || deliveryChoice == "N")
        {
            if (deliveryChoice == "Y" && dispatchDateTimeUtc > currentDateTimeUtc)
            {
                Console.WriteLine("Delivery time is not possible.");
                continue;
            }

            isDelivered = deliveryChoice == "Y";
            break;
        }

        Console.WriteLine("Invalid choice. Enter Y or N.");
    }

    if (isDelivered)
    {
        while (true)
        {
            if (!TryReadInput("Actual delivery (yyyy-MM-dd HH:mm): ",
                    out string deliveryDateTimeInput))
            {
                PrintDailySummary();
                return;
            }

            if (!DateTime.TryParseExact(
                    deliveryDateTimeInput,
                    RegistrationDateTimeFormat,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime parsedDeliveryDateTime))
            {
                Console.WriteLine("Invalid date or time.");
                continue;
            }

            if (destinationTimeZone.IsInvalidTime(parsedDeliveryDateTime))
            {
                Console.WriteLine("This time does not exist. Enter another time.");
                continue;
            }

            if (destinationTimeZone.IsAmbiguousTime(parsedDeliveryDateTime))
            {
                Console.WriteLine("This time happens twice. Enter another time.");
                continue;
            }

            if (!TryConvertLocalToUtc(parsedDeliveryDateTime, destinationTimeZone,
                    out DateTime parsedDeliveryDateTimeUtc))
            {
                Console.WriteLine("Delivery time is not possible.");
                continue;
            }

            if (parsedDeliveryDateTimeUtc < dispatchDateTimeUtc ||
                parsedDeliveryDateTimeUtc > currentDateTimeUtc)
            {
                Console.WriteLine("Delivery time is not possible.");
                continue;
            }

            actualDeliveryDateTimeLocal = parsedDeliveryDateTime;
            actualDeliveryDateTimeUtc = parsedDeliveryDateTimeUtc;

            break;
        }
    }

    // ================ 07 - Shipment Status and Trip Time ================ \\

    string shipmentStatus;
    TimeSpan? tripTime = null;

    if (actualDeliveryDateTimeUtc.HasValue)
    {
        if (actualDeliveryDateTimeUtc.Value <= deliveryDeadlineUtc)
        {
            shipmentStatus = "Delivered on Time";
        }
        else
        {
            shipmentStatus = "Delivered Late";
        }

        tripTime = actualDeliveryDateTimeUtc.Value - dispatchDateTimeUtc;
    }
    else if (currentDateTimeUtc < dispatchDateTimeUtc)
    {
        shipmentStatus = "Scheduled";
    }
    else if (currentDateTimeUtc <= deliveryDeadlineUtc)
    {
        shipmentStatus = "In Transit";
    }
    else
    {
        shipmentStatus = "Overdue";
    }

    // ================ 08 - Shipment Report ================ \\

    const int ReportLabelWidth = 16;
    const int ReportSeparatorWidth = 40;

    StringBuilder shipmentReport = new StringBuilder();

    string reportSeparator = new string('=', ReportSeparatorWidth);
    string reportTitle = "SHIPMENT REPORT";

    void AppendReportLine(string label, string value)
    {
        shipmentReport.AppendLine($"{label,-ReportLabelWidth} : {value}");
    }

    shipmentReport.AppendLine(reportSeparator);

    shipmentReport.AppendLine(
        reportTitle.PadLeft((ReportSeparatorWidth + reportTitle.Length) / 2));

    shipmentReport.AppendLine(reportSeparator);

    AppendReportLine("Reference", shipmentReference);
    AppendReportLine("Customer", customerName);
    AppendReportLine("Route", $"{originCenter} to {destinationCenter}");
    AppendReportLine("Category", shipmentCategory);

    shipmentReport.AppendLine();

    AppendReportLine("Registered",
        $"{FormatReportDateTime(registrationDateTime)} ({originCenter})");

    AppendReportLine("Dispatch",
        $"{FormatReportDateTime(dispatchDateTimeLocal)} ({originCenter})");

    AppendReportLine("Dispatch UTC",
        $"{FormatReportDateTime(dispatchDateTimeUtc)} UTC");

    AppendReportLine("Destination Time",
        $"{FormatReportDateTime(destinationDispatchDateTime)} ({destinationCenter})");

    AppendReportLine("Deadline",
        $"{FormatReportDateTime(deliveryDeadlineLocal)} ({destinationCenter})");

    shipmentReport.AppendLine();

    if (actualDeliveryDateTimeLocal.HasValue)
    {
        AppendReportLine("Delivered",
            $"{FormatReportDateTime(actualDeliveryDateTimeLocal.Value)} ({destinationCenter})");

        if (tripTime.HasValue)
        {
            AppendReportLine("Trip Time", FormatTripTime(tripTime.Value));
        }
    }
    else
    {
        AppendReportLine("Delivered", "not delivered yet");
    }

    AppendReportLine("Status", shipmentStatus);

    shipmentReport.AppendLine(reportSeparator);

    Console.Write(shipmentReport.ToString());

    // ================ 09 - Daily Shipment List ================ \\

    totalShipments++;

    dailyShipmentSummary.AppendLine(
        $"{totalShipments}. {shipmentReference} | " +
        $"{customerName} | {originCenter} to {destinationCenter} | " +
        $"{shipmentStatus}");

    // ================ 09 - Shipment Statistics ================ \\

    switch (shipmentStatus)
    {
        case "Scheduled":
            scheduledShipmentCount++;
            break;

        case "In Transit":
            inTransitShipmentCount++;
            break;

        case "Overdue":
            overdueShipmentCount++;
            break;

        case "Delivered on Time":
            deliveredOnTimeShipmentCount++;
            break;

        case "Delivered Late":
            deliveredLateShipmentCount++;
            break;
    }

    if (tripTime.HasValue)
    {
        totalTripMinutes += tripTime.Value.Ticks / TimeSpan.TicksPerMinute;
    }

    // ================ 09 - Continue Processing ================ \\

    string processAnotherShipmentChoice;

    do
    {
        if (!TryReadInput("Process another shipment? (Y/N): ",
                out processAnotherShipmentChoice))
        {
            PrintDailySummary();
            return;
        }

        processAnotherShipmentChoice = processAnotherShipmentChoice.ToUpperInvariant();

        if (processAnotherShipmentChoice != "Y" &&
            processAnotherShipmentChoice != "N")
        {
            Console.WriteLine("Invalid choice. Enter Y or N.");
        }

    } while (processAnotherShipmentChoice != "Y" &&
             processAnotherShipmentChoice != "N");

    if (processAnotherShipmentChoice == "N")
    {
        break;
    }
}

PrintDailySummary();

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

// ================ 03 - Center Name Normalization ================ \\

string NormalizeCenterName(string centerName)
{
    switch (centerName.ToUpperInvariant())
    {
        case "BERLIN":
            return "Berlin";
        case "CAIRO":
            return "Cairo";
        case "DUBAI":
            return "Dubai";
        default:
            return string.Empty;
    }
}

// ================ 04 - Center Time Zone ================ \\

TimeZoneInfo GetCenterTimeZone(string centerName)
{
    switch (centerName)
    {
        case "Cairo":
            return cairoTimeZone;
        case "Dubai":
            return dubaiTimeZone;
        default: // Berlin (validated in Task 03)
            return berlinTimeZone;
    }
}

// ================ 04 - Safe Time Zone Conversion ================ \\

bool TryConvertLocalToUtc(DateTime localDateTime, TimeZoneInfo timeZone,
    out DateTime utcDateTime)
{
    utcDateTime = default;

    if (timeZone.IsInvalidTime(localDateTime) ||
        timeZone.IsAmbiguousTime(localDateTime))
    {
        return false;
    }

    long utcTicks = localDateTime.Ticks - timeZone.GetUtcOffset(localDateTime).Ticks;

    if (utcTicks < DateTime.MinValue.Ticks || utcTicks > DateTime.MaxValue.Ticks)
    {
        return false;
    }

    utcDateTime = TimeZoneInfo.ConvertTimeToUtc(localDateTime, timeZone);
    return utcDateTime.Ticks == utcTicks;
}

bool TryConvertUtcToLocal(DateTime utcDateTime, TimeZoneInfo timeZone,
    out DateTime localDateTime)
{
    localDateTime = default;

    long localTicks = utcDateTime.Ticks + timeZone.GetUtcOffset(utcDateTime).Ticks;

    if (localTicks < DateTime.MinValue.Ticks || localTicks > DateTime.MaxValue.Ticks)
    {
        return false;
    }

    localDateTime = TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, timeZone);
    return localDateTime.Ticks == localTicks;
}

// ================ 05 - Working Day Validation ================ \\

bool IsWorkingDay(string centerName, DayOfWeek dayOfWeek)
{
    switch (centerName)
    {
        case "Berlin":
            return dayOfWeek != DayOfWeek.Saturday &&
                   dayOfWeek != DayOfWeek.Sunday;

        case "Cairo":
            return dayOfWeek != DayOfWeek.Friday &&
                   dayOfWeek != DayOfWeek.Saturday;

        case "Dubai":
            return dayOfWeek != DayOfWeek.Sunday;

        default:
            return false;
    }
}

// ================ 08 - Report Formatting ================ \\

string FormatReportDateTime(DateTime dateTime)
{
    return dateTime.ToString(RegistrationDateTimeFormat, CultureInfo.InvariantCulture);
}

string FormatTripTime(TimeSpan duration)
{
    string dayUnit = duration.Days == 1 ? "day" : "days";
    string hourUnit = duration.Hours == 1 ? "hour" : "hours";
    string minuteUnit = duration.Minutes == 1 ? "minute" : "minutes";

    return $"{duration.Days} {dayUnit}, " +
           $"{duration.Hours} {hourUnit}, " +
           $"{duration.Minutes} {minuteUnit}";
}

// ================ 09 - Daily Summary Output ================ \\

void PrintDailySummary()
{
    dailyShipmentSummary.Insert(
        0, $"SHIPMENTS TODAY: {totalShipments}{Environment.NewLine}");

    // ================ 09 - Average Trip Time ================ \\

    int deliveredShipmentCount =
        deliveredOnTimeShipmentCount + deliveredLateShipmentCount;

    string averageTripTimeText = "N/A";

    if (deliveredShipmentCount > 0)
    {
        long averageTripMinutes =
            totalTripMinutes / deliveredShipmentCount;

        TimeSpan averageTripTime =
            TimeSpan.FromMinutes(averageTripMinutes);

        averageTripTimeText = FormatTripTime(averageTripTime);
    }

    // ================ 09 - Daily Statistics Output ================ \\

    const int SummaryLabelWidth = 17;

    dailyShipmentSummary.AppendLine();

    dailyShipmentSummary.AppendLine(
        $"{"Scheduled",-SummaryLabelWidth} : {scheduledShipmentCount}");

    dailyShipmentSummary.AppendLine(
        $"{"In Transit",-SummaryLabelWidth} : {inTransitShipmentCount}");

    dailyShipmentSummary.AppendLine(
        $"{"Overdue",-SummaryLabelWidth} : {overdueShipmentCount}");

    dailyShipmentSummary.AppendLine(
        $"{"Delivered on Time",-SummaryLabelWidth} : {deliveredOnTimeShipmentCount}");

    dailyShipmentSummary.AppendLine(
        $"{"Delivered Late",-SummaryLabelWidth} : {deliveredLateShipmentCount}");

    dailyShipmentSummary.AppendLine(
        $"{"Average trip time",-SummaryLabelWidth} : {averageTripTimeText}");

    Console.Write(dailyShipmentSummary.ToString());
}
