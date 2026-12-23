
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

// Danh sách bài tập mẫu
var assignments = new[]
{
    new Assignment(1, "Bai tap C#", "Lap trinh C# co ban"),
    new Assignment(2, "Bai tap Web API", "Xay dung RESTful API"),
    new Assignment(3, "Bai tap phan tan", "He thong giao tiep phan tan")
};

// Danh sách bài nộp tạm thời
var submissions = new List<Submission>();

// Kiểm tra API
app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        service = "Submission.Api",
        status = "running"
    });
});

// 1. Lấy danh sách bài tập
app.MapGet("/assignments", () =>
{
    return Results.Ok(assignments);
});

// 2. Nộp bài
app.MapPost("/assignments/{id:int}/submissions", (int id, CreateSubmissionRequest request) =>
{
    var assignment = assignments.FirstOrDefault(x => x.Id == id);

    if (assignment == null)
    {
        return Results.NotFound(new
        {
            message = "Khong tim thay bai tap"
        });
    }

    if (string.IsNullOrWhiteSpace(request.StudentId) ||
        string.IsNullOrWhiteSpace(request.RepositoryUrl))
    {
        return Results.BadRequest(new
        {
            message = "Thong tin nop bai khong hop le"
        });
    }

    var submission = new Submission
    {
        Id = Guid.NewGuid(),
        AssignmentId = id,
        StudentId = request.StudentId,
        RepositoryUrl = request.RepositoryUrl,
        Status = "Submitted",
        SubmittedAt = DateTimeOffset.Now
    };

    submissions.Add(submission);

    return Results.Created(
        $"/submissions/{submission.Id}",
        submission
    );
});

// 3. Xem chi tiết bài nộp
app.MapGet("/submissions/{id:guid}", (Guid id) =>
{
    var submission = submissions.FirstOrDefault(x => x.Id == id);

    if (submission == null)
    {
        return Results.NotFound(new
        {
            message = "Khong tim thay bai nop"
        });
    }

    return Results.Ok(submission);
});

// 4. Xem bài nộp của sinh viên
app.MapGet("/students/{studentId}/submissions", (string studentId) =>
{
    var result = submissions
        .Where(x => x.StudentId == studentId)
        .ToList();

    return Results.Ok(result);
});

app.Run();

// Các kiểu dữ liệu
record Assignment(int Id, string Title, string Description);

record CreateSubmissionRequest(
    string StudentId,
    string RepositoryUrl
);

class Submission
{
    public Guid Id { get; set; }
    public int AssignmentId { get; set; }
    public string StudentId { get; set; } = "";
    public string RepositoryUrl { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTimeOffset SubmittedAt { get; set; }
}
