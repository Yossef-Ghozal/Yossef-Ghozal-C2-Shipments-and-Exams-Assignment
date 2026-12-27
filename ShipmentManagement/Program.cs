using System.Text;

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

Console.WriteLine($"{customerName}");