
#nullable enable

using System;
using System.Text;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

BenchmarkRunner.Run<ShipmentTextBenchmarks>();

// ================ 19 - Shipment Text Benchmarks ================ \\

[MemoryDiagnoser]
public class ShipmentTextBenchmarks
{
    private const string ShipmentLine =
        "SH-1001 | Ahmed Mostafa | Berlin to Cairo | Delivered Late";

    private static readonly string ShipmentLineWithNewLine =
        ShipmentLine + Environment.NewLine;

    // ================ 19 - Benchmark Parameters ================ \\

    [Params(10, 100, 1000)]
    public int LineCount { get; set; }

    // ================ 19 - Output Validation ================ \\

    [GlobalSetup]
    public void ValidateBenchmarkOutput()
    {
        string stringConcatResult = StringConcat();
        string builderResult = Builder();
        string builderWithCapacityResult = BuilderWithCapacity();

        if (!string.Equals(stringConcatResult,
                builderResult, StringComparison.Ordinal) ||
            !string.Equals(stringConcatResult,
                builderWithCapacityResult, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                "Benchmark methods must return the same text.");
        }
    }

    // ================ 19 - Way A: String Concatenation ================ \\

    [Benchmark(Baseline = true)]
    public string StringConcat()
    {
        string shipmentList = string.Empty;

        for (int lineIndex = 0;
             lineIndex < LineCount;
             lineIndex++)
        {
            shipmentList += ShipmentLineWithNewLine;
        }

        return shipmentList;
    }

    // ================ 19 - Way B: StringBuilder ================ \\

    [Benchmark]
    public string Builder()
    {
        StringBuilder shipmentList = new StringBuilder();

        for (int lineIndex = 0;
             lineIndex < LineCount;
             lineIndex++)
        {
            shipmentList.Append(ShipmentLineWithNewLine);
        }

        return shipmentList.ToString();
    }

    // ================ 19 - Way C: StringBuilder With Capacity ================ \\

    [Benchmark]
    public string BuilderWithCapacity()
    {
        int requiredCapacity =
            LineCount * ShipmentLineWithNewLine.Length;

        StringBuilder shipmentList =
            new StringBuilder(requiredCapacity);

        for (int lineIndex = 0;
             lineIndex < LineCount;
             lineIndex++)
        {
            shipmentList.Append(ShipmentLineWithNewLine);
        }

        return shipmentList.ToString();
    }
}