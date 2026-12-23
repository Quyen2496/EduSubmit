using System.Net.Http.Json;

var client = new HttpClient();

client.BaseAddress = new Uri("http://localhost:5000");

Console.WriteLine("=== EDUSUBMIT - STUDENT CLIENT ===");
Console.WriteLine();

var assignments = await client.GetFromJsonAsync<List<Assignment>>("/assignments");

Console.WriteLine("DANH SACH BAI TAP:");

foreach (var assignment in assignments!)
{
    Console.WriteLine($"{assignment.Id}. {assignment.Title}");
    Console.WriteLine($"   Mo ta: {assignment.Description}");
}

record Assignment(int Id, string Title, string Description);