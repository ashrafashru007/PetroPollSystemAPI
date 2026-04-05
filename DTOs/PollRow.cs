public class PollRow
{
    public int PollId { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public bool IsActive { get; set; }
    public bool IsResultVisible { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? OptionId { get; set; }
    public string? OptionText { get; set; }
    public int VoteCount { get; set; }
    public int? UserVotedOptionId { get; set; }
    public bool CanDelete { get; set; }
}

public class PollOptionDto
{
    public int OptionId { get; set; }
    public string OptionText { get; set; } = "";
    public int VoteCount { get; set; }
}

public class PollDto
{
    public int PollId { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public bool IsActive { get; set; }
    public bool IsResultVisible { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? UserVotedOptionId { get; set; }
    public bool CanDelete { get; set; }
    public List<PollOptionDto> Options { get; set; } = [];
}

public class DeletePollRequest
{
    public int PollId { get; set; }
    public int AdminId { get; set; }
}
