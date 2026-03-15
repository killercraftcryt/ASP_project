using TaskTrackerAPI.Models;

namespace TaskTrackerAPI.Models;

// Records — современная фича C# для DTO (Data Transfer Objects)
// Используются для тела запросов POST

public record CreateBugReportRequest(string Title, SeverityLevel SeverityLevel);

public record CreateFeatureRequest(string Title, double EstimatedHours);
