using System;
using System.Text;
using System.Text.Json;

class Program
{
    static async Task Main()
    {
        string webhookUrl = File.ReadAllText("token.txt"); // You can hardcode your token if you want
        string message = File.ReadAllText("value.txt"); //Same here for the message to send

        using var client = new HttpClient();
        string json = JsonSerializer.Serialize(new
        {
            username = "WebhookName",
            content = message
        });
        var content = new StringContent(json, Encoding.UTF8, "application/json"); 
        await client.PostAsync(webhookUrl, content);

        Console.WriteLine("Message envoyé !");
    }
}
