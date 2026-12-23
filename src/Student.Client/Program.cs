
using System.Net.Http.Json;

var client = new HttpClient();

client.BaseAddress = new Uri("http://localhost:5000");

Console.WriteLine("=== EDUSUBMIT - STUDENT CLIENT ===");
Console.WriteLine();

// 1. Lay danh sach bai tap
var assignments = await client.GetFromJsonAsync<List<Assignment>>("/assignments");

Console.WriteLine("DANH SACH BAI TAP:");

foreach (var assignment in assignments!)
{
    Console.WriteLine($"{assignment.Id}. {assignment.Title}");
    Console.WriteLine($"   Mo ta: {assignment.Description}");
}

Console.WriteLine();
Console.WriteLine("=== NOP BAI TAP ===");

// 2. Nhap thong tin sinh vien
Console.Write("Nhap ma sinh vien: ");
string studentId = Console.ReadLine() ?? "";

Console.Write("Nhap ID bai tap muon nop: ");
int assignmentId = int.Parse(Console.ReadLine() ?? "0");

Console.Write("Nhap GitHub Repository URL: ");
string repositoryUrl = Console.ReadLine() ?? "";

// 3. Tao yeu cau nop bai
var request = new CreateSubmissionRequest(
    studentId,
    repositoryUrl
);

// 4. Gui yeu cau den Submission API
var response = await client.PostAsJsonAsync(
    $"/assignments/{assignmentId}/submissions",
    request
);

// 5. Hien thi ket qua
if (response.IsSuccessStatusCode)
{
    var submission = await response.Content.ReadFromJsonAsync<Submission>();

    Console.WriteLine();
    Console.WriteLine("NOP BAI THANH CONG!");
    Console.WriteLine($"Ma bai nop: {submission!.Id}");
    Console.WriteLine($"Trang thai: {submission.Status}");
}
else
{
    Console.WriteLine();
    Console.WriteLine("NOP BAI THAT BAI!");
    Console.WriteLine($"Ma loi HTTP: {(int)response.StatusCode}");
}

// Cac kieu du lieu
record Assignment(int Id, string Title, string Description);

record CreateSubmissionRequest(string StudentId, string RepositoryUrl);

class Submission
{
    public Guid Id { get; set; }
    public int AssignmentId { get; set; }
    public string StudentId { get; set; } = "";
    public string RepositoryUrl { get; set; } = "";
    public string Status { get; set; } = "";
}
