using Dapper;
using System.Data;

public class AuthService
{
    private const string GetLoginCredentialProc = "sp_GetPasswordHashByEmail";
    private const string DefaultPassword = "Welcome@123";

    private readonly DapperContext _context;

    public AuthService(DapperContext context)
    {
        _context = context;
    }

    public async Task<AuthResponse> LoginUser(LoginRequest request)
    {
        using var connection = _context.CreateConnection();

        var row = await connection.QueryFirstOrDefaultAsync<LoginCredentialRow>(
            GetLoginCredentialProc,
            new { Email = request.Email },
            commandType: CommandType.StoredProcedure);

        if (row is null || string.IsNullOrWhiteSpace(row.PasswordHash))
            return InvalidLogin();

        if (!BCrypt.Net.BCrypt.Verify(request.Password, row.PasswordHash))
            return InvalidLogin();

        if (!string.Equals(row.Role?.Trim(), request.Role?.Trim(), StringComparison.OrdinalIgnoreCase))
            return InvalidLogin();

        return new AuthResponse
        {
            Status = 1,
            Message = "Login successful",
            UserId = row.UserId,
            Name = row.Name,
            IsPasswordChanged = row.IsPasswordChanged
        };

        static AuthResponse InvalidLogin() =>
            new() { Status = 0, Message = "Invalid credentials or role mismatch" };
    }

    public async Task<AuthResponse> RegisterUser(RegisterRequest request)
    {
        using var connection = _context.CreateConnection();

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(DefaultPassword);

        var parameters = new DynamicParameters();
        parameters.Add("@AdminId", request.AdminId);
        parameters.Add("@Name", request.Name);
        parameters.Add("@Email", request.Email);
        parameters.Add("@PasswordHash", passwordHash);

        var result = await connection.QueryFirstOrDefaultAsync<AuthResponse>(
            "sp_RegisterUser",
            parameters,
            commandType: CommandType.StoredProcedure
        );

        return result
            ?? new AuthResponse { Status = -1, Message = "Registration returned no result." };
    }

    public async Task<AuthResponse> SetPasswordFirstTime(SetPasswordFirstTimeRequest request)
    {
        using var connection = _context.CreateConnection();
        var newHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        var parameters = new DynamicParameters();
        parameters.Add("@UserId", request.UserId);
        parameters.Add("@NewPasswordHash", newHash);
        var result = await connection.QueryFirstOrDefaultAsync<AuthResponse>(
            "sp_SetPasswordFirstTime", parameters, commandType: CommandType.StoredProcedure);
        return result ?? new AuthResponse { Status = -1, Message = "Operation returned no result." };
    }

    public async Task<AuthResponse> ChangePassword(ChangePasswordRequest request)
    {
        using var connection = _context.CreateConnection();

        var row = await connection.QueryFirstOrDefaultAsync<LoginCredentialRow>(
            GetLoginCredentialProc,
            new { Email = request.Email },
            commandType: CommandType.StoredProcedure);

        if (row is null || string.IsNullOrWhiteSpace(row.PasswordHash))
            return new AuthResponse { Status = 0, Message = "Invalid old password" };

        if (!BCrypt.Net.BCrypt.Verify(request.OldPassword, row.PasswordHash))
            return new AuthResponse { Status = 0, Message = "Invalid old password" };

        var newHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

        var parameters = new DynamicParameters();
        parameters.Add("@UserId", request.UserId);
        parameters.Add("@OldPasswordHash", row.PasswordHash);
        parameters.Add("@NewPasswordHash", newHash);

        var result = await connection.QueryFirstOrDefaultAsync<AuthResponse>(
            "sp_ChangePassword",
            parameters,
            commandType: CommandType.StoredProcedure);

        return result
            ?? new AuthResponse { Status = -1, Message = "Change password returned no result." };
    }

    public async Task<AuthResponse> ForgotPassword(ForgotPasswordRequest request)
    {
        using var connection = _context.CreateConnection();

        var newHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

        var parameters = new DynamicParameters();
        parameters.Add("@Email", request.Email);
        parameters.Add("@NewPasswordHash", newHash);

        var result = await connection.QueryFirstOrDefaultAsync<AuthResponse>(
            "sp_ForgotPassword",
            parameters,
            commandType: CommandType.StoredProcedure);

        return result
            ?? new AuthResponse { Status = -1, Message = "Forgot password returned no result." };
    }

    public async Task<AuthResponse> GenerateOtp(GenerateOtpRequest request)
    {
        using var connection = _context.CreateConnection();

        var otpCode = Random.Shared.Next(100000, 999999).ToString();

        var parameters = new DynamicParameters();
        parameters.Add("@Email", request.Email);
        parameters.Add("@OTPCode", otpCode);
        parameters.Add("@ExpiryMinutes", 5);

        var result = await connection.QueryFirstOrDefaultAsync<AuthResponse>(
            "sp_GenerateOTP",
            parameters,
            commandType: CommandType.StoredProcedure);

        return result
            ?? new AuthResponse { Status = -1, Message = "OTP generation returned no result." };
    }

    public async Task<AuthResponse> VerifyOtpAndResetPassword(VerifyOtpResetPasswordRequest request)
    {
        using var connection = _context.CreateConnection();

        var newHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

        var parameters = new DynamicParameters();
        parameters.Add("@Email", request.Email);
        parameters.Add("@OTPCode", request.OtpCode);
        parameters.Add("@NewPasswordHash", newHash);

        var result = await connection.QueryFirstOrDefaultAsync<AuthResponse>(
            "sp_VerifyOTPAndResetPassword",
            parameters,
            commandType: CommandType.StoredProcedure);

        return result
            ?? new AuthResponse { Status = -1, Message = "OTP verification returned no result." };
    }

    public async Task<AuthResponse> RegisterAdmin(RegisterAdminRequest request)
    {
        using var connection = _context.CreateConnection();

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var parameters = new DynamicParameters();
        parameters.Add("@Name", request.Name);
        parameters.Add("@Email", request.Email);
        parameters.Add("@PasswordHash", passwordHash);

        var result = await connection.QueryFirstOrDefaultAsync<AuthResponse>(
            "sp_RegisterAdmin",
            parameters,
            commandType: CommandType.StoredProcedure);

        return result
            ?? new AuthResponse { Status = -1, Message = "Admin registration returned no result." };
    }

    public async Task<AuthResponse> DeleteAdmin(DeleteAdminRequest request)
    {
        using var connection = _context.CreateConnection();
        var result = await connection.QueryFirstOrDefaultAsync<AuthResponse>(
            "sp_DeleteAdmin",
            new { AdminId = request.AdminId },
            commandType: CommandType.StoredProcedure);
        return result
            ?? new AuthResponse { Status = -1, Message = "Delete admin returned no result." };
    }

    public async Task<IEnumerable<UserRow>> GetUsersByAdmin(int adminId)
    {
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<UserRow>(
            "sp_GetUsersByAdmin",
            new { AdminId = adminId },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<AuthResponse> DeleteUser(DeleteUserRequest request)
    {
        using var connection = _context.CreateConnection();
        var result = await connection.QueryFirstOrDefaultAsync<AuthResponse>(
            "sp_DeleteUser",
            new { UserId = request.UserId, AdminId = request.AdminId },
            commandType: CommandType.StoredProcedure);
        return result
            ?? new AuthResponse { Status = -1, Message = "Delete user returned no result." };
    }
}
