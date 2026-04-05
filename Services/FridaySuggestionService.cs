using Dapper;
using System.Data;

public class FridaySuggestionService
{
    private readonly DapperContext _context;

    public FridaySuggestionService(DapperContext context)
    {
        _context = context;
    }

    public async Task<FridaySuggestionStatusRow> Create(CreateFridaySuggestionRequest request)
    {
        using var connection = _context.CreateConnection();
        var result = await connection.QueryFirstOrDefaultAsync<FridaySuggestionStatusRow>(
            "sp_CreateFridaySuggestion",
            new { request.AdminId, request.Topic, request.Description },
            commandType: CommandType.StoredProcedure);
        return result ?? new FridaySuggestionStatusRow { Status = -1, Message = "No result." };
    }

    public async Task<List<FridaySuggestionDto>> GetByAdmin(int adminId)
    {
        using var connection = _context.CreateConnection();
        var rows = await connection.QueryAsync<FridaySuggestionRow>(
            "sp_GetFridaySuggestionsByAdmin",
            new { AdminId = adminId },
            commandType: CommandType.StoredProcedure);

        return rows
            .GroupBy(r => r.Id)
            .Select(g =>
            {
                var first = g.First();
                return new FridaySuggestionDto
                {
                    Id = first.Id,
                    Topic = first.Topic,
                    Description = first.Description,
                    IsActive = first.IsActive,
                    CreatedAt = first.CreatedAt,
                    Entries = g
                        .Where(r => r.EntryId.HasValue)
                        .Select(r => new FridaySuggestionEntryDto
                        {
                            Id = r.EntryId!.Value,
                            SuggestionText = r.SuggestionText!,
                            SubmittedAt = r.SubmittedAt!.Value
                        }).ToList()
                };
            })
            .ToList();
    }

    public async Task<FridaySuggestionStatusRow> SetStatus(int id, int adminId, bool isActive)
    {
        using var connection = _context.CreateConnection();
        var result = await connection.QueryFirstOrDefaultAsync<FridaySuggestionStatusRow>(
            "sp_SetFridaySuggestionStatus",
            new { Id = id, AdminId = adminId, IsActive = isActive },
            commandType: CommandType.StoredProcedure);
        return result ?? new FridaySuggestionStatusRow { Status = -1, Message = "No result." };
    }

    public async Task<FridaySuggestionStatusRow> Delete(int id, int adminId)
    {
        using var connection = _context.CreateConnection();
        var result = await connection.QueryFirstOrDefaultAsync<FridaySuggestionStatusRow>(
            "sp_DeleteFridaySuggestion",
            new { Id = id, AdminId = adminId },
            commandType: CommandType.StoredProcedure);
        return result ?? new FridaySuggestionStatusRow { Status = -1, Message = "No result." };
    }

    public async Task<List<FridaySuggestionTopicDto>> GetActiveForUser(int userId)
    {
        using var connection = _context.CreateConnection();
        var rows = await connection.QueryAsync<FridaySuggestionTopicDto>(
            "sp_GetActiveFridaySuggestionsForUser",
            new { UserId = userId },
            commandType: CommandType.StoredProcedure);
        return rows.ToList();
    }

    public async Task<FridaySuggestionStatusRow> Submit(SubmitFridaySuggestionRequest request)
    {
        using var connection = _context.CreateConnection();
        var result = await connection.QueryFirstOrDefaultAsync<FridaySuggestionStatusRow>(
            "sp_SubmitFridaySuggestion",
            new { request.FridaySuggestionId, request.UserId, request.SuggestionText },
            commandType: CommandType.StoredProcedure);
        return result ?? new FridaySuggestionStatusRow { Status = -1, Message = "No result." };
    }

    public async Task<MyFridaySuggestionDto> GetMySubmission(int fridaySuggestionId, int userId)
    {
        using var connection = _context.CreateConnection();
        var row = await connection.QueryFirstOrDefaultAsync<MySubmissionRow>(
            "sp_GetMyFridaySuggestion",
            new { FridaySuggestionId = fridaySuggestionId, UserId = userId },
            commandType: CommandType.StoredProcedure);

        return row == null
            ? new MyFridaySuggestionDto { HasSubmitted = false }
            : new MyFridaySuggestionDto { HasSubmitted = true, SuggestionText = row.SuggestionText, SubmittedAt = row.SubmittedAt };
    }
}
