using Dapper;
using System.Data;

public class PollService
{
    private readonly DapperContext _context;

    public PollService(DapperContext context)
    {
        _context = context;
    }

    public async Task<CreatePollResponse> CreatePoll(CreatePollRequest request)
    {
        using var connection = _context.CreateConnection();

        var parameters = new DynamicParameters();
        parameters.Add("@Title", request.Title);
        parameters.Add("@Description", request.Description);
        parameters.Add("@AdminId", request.AdminId);

        var result = await connection.QueryFirstOrDefaultAsync<CreatePollResponse>(
            "sp_CreatePoll",
            parameters,
            commandType: CommandType.StoredProcedure);

        return result
            ?? new CreatePollResponse { Status = -1, Message = "Poll creation returned no result." };
    }

    public async Task<AddOptionResponse> AddOption(AddOptionRequest request)
    {
        using var connection = _context.CreateConnection();

        var parameters = new DynamicParameters();
        parameters.Add("@PollId", request.PollId);
        parameters.Add("@OptionText", request.OptionText);

        var result = await connection.QueryFirstOrDefaultAsync<AddOptionResponse>(
            "sp_AddOption",
            parameters,
            commandType: CommandType.StoredProcedure);

        return result
            ?? new AddOptionResponse { Status = -1, Message = "Add option returned no result." };
    }

    public async Task<VoteResponse> Vote(VoteRequest request)
    {
        using var connection = _context.CreateConnection();

        var parameters = new DynamicParameters();
        parameters.Add("@PollId", request.PollId);
        parameters.Add("@OptionId", request.OptionId);
        parameters.Add("@UserId", request.UserId);

        var result = await connection.QueryFirstOrDefaultAsync<VoteResponse>(
            "sp_Vote",
            parameters,
            commandType: CommandType.StoredProcedure);

        return result
            ?? new VoteResponse { Status = -1, Message = "Vote returned no result." };
    }

    public async Task<IEnumerable<PollResultOption>> GetPollResults(int pollId)
    {
        using var connection = _context.CreateConnection();

        return await connection.QueryAsync<PollResultOption>(
            "sp_GetPollResults",
            new { PollId = pollId },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<TrendingPollResponse?> GetTrendingPoll()
    {
        using var connection = _context.CreateConnection();

        return await connection.QueryFirstOrDefaultAsync<TrendingPollResponse>(
            "sp_GetTrendingPoll",
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<RecentVoteRow>> GetRecentVotes()
    {
        using var connection = _context.CreateConnection();

        return await connection.QueryAsync<RecentVoteRow>(
            "sp_GetRecentVotes",
            commandType: CommandType.StoredProcedure);
    }

    public async Task<VoteResponse> SetPollStatus(SetPollStatusRequest request)
    {
        using var connection = _context.CreateConnection();

        var parameters = new DynamicParameters();
        parameters.Add("@PollId", request.PollId);
        parameters.Add("@IsActive", request.IsActive);

        var result = await connection.QueryFirstOrDefaultAsync<VoteResponse>(
            "sp_SetPollStatus",
            parameters,
            commandType: CommandType.StoredProcedure);

        return result
            ?? new VoteResponse { Status = -1, Message = "Set poll status returned no result." };
    }

    public async Task<IEnumerable<PollDto>> GetAllPolls(int userId)
    {
        using var connection = _context.CreateConnection();

        var rows = await connection.QueryAsync<PollRow>(
            "sp_GetAllPolls",
            new { UserId = userId },
            commandType: CommandType.StoredProcedure);

        return MapPollRows(rows);
    }

    public async Task<IEnumerable<PollDto>> GetAllPollsByAdmin(int adminId)
    {
        using var connection = _context.CreateConnection();

        var rows = await connection.QueryAsync<PollRow>(
            "sp_GetAllPollsByAdmin",
            new { AdminId = adminId },
            commandType: CommandType.StoredProcedure);

        return MapPollRows(rows);
    }

    private static IEnumerable<PollDto> MapPollRows(IEnumerable<PollRow> rows)
    {
        return rows.GroupBy(r => r.PollId).Select(g =>
        {
            var first = g.First();
            return new PollDto
            {
                PollId = first.PollId,
                Title = first.Title,
                Description = first.Description,
                IsActive = first.IsActive,
                IsResultVisible = first.IsResultVisible,
                CreatedAt = first.CreatedAt,
                UserVotedOptionId = first.UserVotedOptionId,
                CanDelete = first.CanDelete,
                Options = g.Where(r => r.OptionId.HasValue).Select(r => new PollOptionDto
                {
                    OptionId = r.OptionId!.Value,
                    OptionText = r.OptionText!,
                    VoteCount = r.VoteCount
                }).ToList()
            };
        });
    }

    public async Task<VoteResponse> DeletePoll(DeletePollRequest request)
    {
        using var connection = _context.CreateConnection();
        var result = await connection.QueryFirstOrDefaultAsync<VoteResponse>(
            "sp_DeletePoll",
            new { request.PollId, request.AdminId },
            commandType: CommandType.StoredProcedure);
        return result ?? new VoteResponse { Status = -1, Message = "No result." };
    }

    public async Task<VoteResponse> SetResultVisibility(SetResultVisibilityRequest request)
    {
        using var connection = _context.CreateConnection();

        var parameters = new DynamicParameters();
        parameters.Add("@PollId", request.PollId);
        parameters.Add("@IsVisible", request.IsVisible);

        var result = await connection.QueryFirstOrDefaultAsync<VoteResponse>(
            "sp_SetResultVisibility",
            parameters,
            commandType: CommandType.StoredProcedure);

        return result
            ?? new VoteResponse { Status = -1, Message = "Set result visibility returned no result." };
    }
}
