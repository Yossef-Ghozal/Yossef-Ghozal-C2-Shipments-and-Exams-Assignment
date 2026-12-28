using System.Text;
using System.Globalization;

// ================ 09 - Daily Summary Variables ================ \\

StringBuilder dailyShipmentSummary = new StringBuilder();

int totalShipments = 0;
int scheduledShipmentCount = 0;
int inTransitShipmentCount = 0;
int overdueShipmentCount = 0;
int deliveredOnTimeShipmentCount = 0;
int deliveredLateShipmentCount = 0;

double totalTripMinutes = 0;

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
        Console.Write("Shipment reference: ");

        shipmentReference = (Console.ReadLine() ?? string.Empty)
            .Trim()
            .ToUpperInvariant();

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
        Console.Write("Customer name: ");

        customerName = (Console.ReadLine() ?? string.Empty).Trim();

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

    string NormalizeCenterName(string centerName)
    {
        return centerName.Trim().ToUpperInvariant() switch
        {
            "BERLIN" => "Berlin",
            "CAIRO" => "Cairo",
            "DUBAI" => "Dubai",
            _ => string.Empty
        };
    }

    do
    {
        Console.Write("Origin: ");

        originCenter = NormalizeCenterName(Console.ReadLine() ?? string.Empty);

        if (originCenter == string.Empty)
        {
            Console.WriteLine("Unknown center. Enter Berlin, Cairo or Dubai.");
        }

    } while (originCenter == string.Empty);


    do
    {
        Console.Write("Destination: ");

        destinationCenter = NormalizeCenterName( Console.ReadLine() ?? string.Empty );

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
        Console.Write("Category (Express / Standard / Heavy Cargo): ");

        shipmentCategory = (Console.ReadLine() ?? string.Empty)
            .Trim()
            .ToUpperInvariant();

        shipmentCategory = shipmentCategory switch
        {
            "EXPRESS" => "Express",
            "STANDARD" => "Standard",
            "HEAVY CARGO" => "Heavy Cargo",
            _ => string.Empty
        };

        if (shipmentCategory == string.Empty)
        {
            Console.WriteLine("Unknown category.");
        }

    } while (shipmentCategory == string.Empty);

    // ================ 04 - Registration Date and Time ================ \\

    const string RegistrationDateTimeFormat = "yyyy-MM-dd HH:mm";

    DateTime registrationDateTime;

    string GetCenterTimeZoneId(string centerName)
    {
        switch (centerName)
        {
            case "Berlin":
                return "Europe/Berlin";

            case "Cairo":
                return "Africa/Cairo";

            case "Dubai":
                return "Asia/Dubai";

            default:
                return string.Empty;
        }
    }

    TimeZoneInfo originTimeZone = TimeZoneInfo.FindSystemTimeZoneById(
        GetCenterTimeZoneId(originCenter));

    while (true)
    {
        Console.Write("Registration date (yyyy-MM-dd): ");
        string registrationDateInput =
            (Console.ReadLine() ?? string.Empty).Trim();

        Console.Write("Registration time (HH:mm): ");
        string registrationTimeInput =
            (Console.ReadLine() ?? string.Empty).Trim();

        string registrationDateTimeInput =
            $"{registrationDateInput} {registrationTimeInput}";

        bool isNotValid = !DateTime.TryParseExact(
            registrationDateTimeInput,
            RegistrationDateTimeFormat,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out registrationDateTime);

        if (isNotValid)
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

        break;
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

        default:
            originOpeningTime = TimeSpan.FromHours(8);
            originCutoffTime = TimeSpan.FromHours(15);
            break;
    }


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


    DateTime dispatchDateTimeLocal = registrationDateTime;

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

    // ================ 05 - Dispatch Time Conversion ================ \\

    TimeZoneInfo destinationTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById(
            GetCenterTimeZoneId(destinationCenter));

    DateTime dispatchDateTimeUtc =
        TimeZoneInfo.ConvertTimeToUtc(
            dispatchDateTimeLocal, originTimeZone);

    DateTime destinationDispatchDateTime =
        TimeZoneInfo.ConvertTimeFromUtc(
            dispatchDateTimeUtc, destinationTimeZone);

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

        default:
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

        default:
            destinationClosingTime = TimeSpan.FromHours(17);
            break;
    }

    // ================ 06 - Delivery Deadline Calculation ================ \\

    DateTime deliveryDeadlineLocal = destinationDispatchDateTime.Date;

    int countedWorkingDays = 0;

    while (countedWorkingDays < requiredDeliveryDays)
    {
        deliveryDeadlineLocal = deliveryDeadlineLocal.AddDays(1);

        if (IsWorkingDay(destinationCenter, deliveryDeadlineLocal.DayOfWeek))
        {
            countedWorkingDays++;
        }
    }

    deliveryDeadlineLocal = deliveryDeadlineLocal.Date.Add(destinationClosingTime);

    DateTime deliveryDeadlineUtc = TimeZoneInfo.ConvertTimeToUtc(
        deliveryDeadlineLocal, destinationTimeZone);

    // ================ 07 - Delivery Validation ================ \\

    DateTime currentDateTimeUtc = new DateTime(
        2026, 12, 24, 15, 0, 0, DateTimeKind.Utc);

    bool isDelivered;

    DateTime? actualDeliveryDateTimeLocal = null;
    DateTime? actualDeliveryDateTimeUtc = null;

    while (true)
    {
        Console.Write("Delivered? (Y/N): ");

        string deliveryChoice = (Console.ReadLine() ?? string.Empty)
            .Trim()
            .ToUpperInvariant();

        if (deliveryChoice == "Y" || deliveryChoice == "N")
        {
            isDelivered = deliveryChoice == "Y";
            break;
        }

        Console.WriteLine("Invalid choice. Enter Y or N.");
    }


    if (isDelivered)
    {
        while (true)
        {
            Console.Write("Actual delivery (yyyy-MM-dd HH:mm): ");

            string deliveryDateTimeInput =
                (Console.ReadLine() ?? string.Empty).Trim();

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

            DateTime parsedDeliveryDateTimeUtc =
                TimeZoneInfo.ConvertTimeToUtc(
                    parsedDeliveryDateTime, destinationTimeZone);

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
        $"{registrationDateTime:yyyy-MM-dd HH:mm} ({originCenter})");

    AppendReportLine("Dispatch",
        $"{dispatchDateTimeLocal:yyyy-MM-dd HH:mm} ({originCenter})");

    AppendReportLine("Dispatch UTC",
        $"{dispatchDateTimeUtc:yyyy-MM-dd HH:mm} UTC");

    AppendReportLine("Destination Time",
        $"{destinationDispatchDateTime:yyyy-MM-dd HH:mm} ({destinationCenter})");

    AppendReportLine("Deadline",
        $"{deliveryDeadlineLocal:yyyy-MM-dd HH:mm} ({destinationCenter})");

    shipmentReport.AppendLine();


    if (actualDeliveryDateTimeLocal.HasValue)
    {
        AppendReportLine("Delivered",
            $"{actualDeliveryDateTimeLocal.Value:yyyy-MM-dd HH:mm} ({destinationCenter})");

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
        totalTripMinutes += tripTime.Value.TotalMinutes;
    }

    
    // ================ 09 - Continue Processing ================ \\

    string processAnotherShipmentChoice;

    do
    {
        Console.Write("Process another shipment? (Y/N): ");

        processAnotherShipmentChoice = (Console.ReadLine() ?? string.Empty)
            .Trim()
            .ToUpperInvariant();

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

// ================ 09 - Daily Summary Output ================ \\

dailyShipmentSummary.Insert(
    0, $"SHIPMENTS TODAY: {totalShipments}{Environment.NewLine}");

// ================ 09 - Average Trip Time ================ \\

int deliveredShipmentCount =
    deliveredOnTimeShipmentCount + deliveredLateShipmentCount;

string averageTripTimeText = "N/A";

if (deliveredShipmentCount > 0)
{
    double averageTripMinutes =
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

Console.Write(dailyShipmentSummary.ToString());

// ================ 08 - Trip Time Formatting ================ \\

string FormatTripTime(TimeSpan duration)
{
    string dayUnit = duration.Days == 1 ? "day" : "days";
    string hourUnit = duration.Hours == 1 ? "hour" : "hours";
    string minuteUnit = duration.Minutes == 1 ? "minute" : "minutes";

    return $"{duration.Days} {dayUnit}, " +
           $"{duration.Hours} {hourUnit}, " +
           $"{duration.Minutes} {minuteUnit}";
}
