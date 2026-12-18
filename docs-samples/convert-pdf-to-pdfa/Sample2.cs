PdfStandardConversionResult result = standardConverter.Result;

if (result.HasRemainingIssues)
{
    // The document was converted, but it does not fully conform to the standard
    foreach (string issue in result.RemainingIssues)
        Console.WriteLine("Remaining issue: " + issue);
}

Console.WriteLine("Fonts embedded: " + string.Join(", ", result.FontsEmbedded));
Console.WriteLine("Signatures removed: " + result.SignaturesRemoved);
