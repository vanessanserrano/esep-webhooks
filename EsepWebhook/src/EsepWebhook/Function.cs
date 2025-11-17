using System;
using System.IO;
using System.Net.Http;
using System.Text;
using Amazon.Lambda.Core;
using Newtonsoft.Json;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace EsepWebhook;

public class Function
{
    private static readonly HttpClient HttpClient = new HttpClient();
    
    public string FunctionHandler(object input, ILambdaContext context)
    {
        context.Logger.LogInformation($"FunctionHandler received: {input}");

        // First, deserialize the outer envelope
        dynamic outer = JsonConvert.DeserializeObject<dynamic>(input.ToString());

        // If coming from API Gateway (non-proxy), the real JSON is in outer.body
        dynamic payload;
        if (outer.body != null)
        {
            context.Logger.LogInformation($"Outer body: {outer.body}");
            payload = JsonConvert.DeserializeObject<dynamic>((string)outer.body);
        }
        else
        {
            // If we ever call Lambda directly with raw JSON
            payload = outer;
        }

        // Now payload should look like the real GitHub JSON:
        // { "action": "...", "issue": { "html_url": "...", ... }, "repository": {...} }

        string issueUrl = "(no issue url)";
        try
        {
            issueUrl = (string)(payload.issue?.html_url ?? "(no issue url)");
        }
        catch (Exception ex)
        {
            context.Logger.LogError($"Error extracting issue url: {ex}");
        }

        string slackText = $"Issue Created: {issueUrl}";
        string payloadJson = JsonConvert.SerializeObject(new { text = slackText });

        var request = new HttpRequestMessage(
            HttpMethod.Post,
            Environment.GetEnvironmentVariable("SLACK_URL"))
        {
            Content = new StringContent(payloadJson, Encoding.UTF8, "application/json")
        };

        var response = HttpClient.Send(request);
        using var reader = new StreamReader(response.Content.ReadAsStream());
        return reader.ReadToEnd();
    }
}

