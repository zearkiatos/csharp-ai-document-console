using System;
using System.Threading.Tasks;
using Azure;
using Azure.AI.FormRecognizer.DocumentAnalysis;
using Azure.Core;
using Azure.Identity;
using AIDocumentConsole.Configuration;

class Program
{
    private static readonly string endpoint = AppConfiguration.azureCognitiveServiceUrl;
    private static readonly string apiKey = AppConfiguration.azureCognitiveServiceKey;
    private static readonly Uri invoiceUri = new Uri(AppConfiguration.azureStorageUrl);

    static async Task Main(string[] args)
    {
        var credential = new AzureKeyCredential(apiKey);
        var client = new DocumentAnalysisClient(new Uri(endpoint), credential);

        AnalyzeDocumentOperation operation = await client.AnalyzeDocumentFromUriAsync(WaitUntil.Completed, "prebuilt-invoice", invoiceUri);

        AnalyzeResult result = operation.Value;

        Console.WriteLine("Resultados del análisis:");
        foreach (var document in result.Documents)
        {
            Console.WriteLine($"Tipo de documento: {document.DocumentType}");
            foreach (var field in document.Fields)
            {
                Console.WriteLine($"{field.Key}: {field.Value.Content}");
            }
        }
    }
}
