using System.Text;

Dictionary<string, decimal> salesData =
    new Dictionary<string, decimal>
{
    { "January.txt", 15420.50m },
    { "February.txt", 18990.75m },
    { "March.txt", 22110.30m }
};

GenerateSalesSummary(salesData);

static void GenerateSalesSummary(
    Dictionary<string, decimal> salesData)
{
    decimal totalSales = salesData.Values.Sum();

    StringBuilder report = new StringBuilder();

    report.AppendLine("Sales Summary");
    report.AppendLine("----------------------------");
    report.AppendLine($"Total Sales: {totalSales:C}");
    report.AppendLine();
    report.AppendLine("Details:");

    foreach (var item in salesData)
    {
        report.AppendLine(
            $"{item.Key}: {item.Value:C}");
    }

    File.WriteAllText(
        "sales-summary.txt",
        report.ToString());

    Console.WriteLine(
        "Sales summary report created successfully.");
}