using System.Text;
using System.Globalization;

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

