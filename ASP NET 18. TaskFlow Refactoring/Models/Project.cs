namespace ASP_NET_18._TaskFlow_Refactoring.Models;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string OwnerId { get; set; } = string.Empty;
    public ApplicationUser Owner { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public bool IsApproved { get; set; } = false;
    public DateTimeOffset? ApprovedAt { get; set; }
    public string? ApprovedByUserId { get; set; }
    public ApplicationUser? ApprovedByUser { get; set; }


    public IEnumerable<TaskItem> Tasks { get; set; } = new List<TaskItem>();

    public IEnumerable<ProjectMember> Members { get; set; } = new List<ProjectMember>();
}
