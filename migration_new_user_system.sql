-- ============================================================
-- Migration: New User Management System
-- Run this script against your PollSystem database.
-- ============================================================

-- ── 1. Add AdminId FK column to Users table ────────────────
-- (Skip if column already exists)
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('Users') AND name = 'AdminId'
)
BEGIN
    ALTER TABLE Users ADD AdminId INT NULL;
    ALTER TABLE Users ADD CONSTRAINT FK_Users_Admin
        FOREIGN KEY (AdminId) REFERENCES Users(UserId) ON DELETE CASCADE;
END
GO

-- ── 2. sp_RegisterAdmin ────────────────────────────────────
-- Checks global email uniqueness across ALL accounts, then inserts.
CREATE OR ALTER PROCEDURE sp_RegisterAdmin
    @Name         NVARCHAR(100),
    @Email        NVARCHAR(150),
    @PasswordHash NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Users WHERE Email = @Email)
    BEGIN
        SELECT 0 AS Status, 'An account with this email already exists.' AS Message,
               NULL AS UserId, NULL AS Name;
        RETURN;
    END

    INSERT INTO Users (Name, Email, PasswordHash, Role, AdminId)
    VALUES (@Name, @Email, @PasswordHash, 'Admin', NULL);

    SELECT 1 AS Status, 'Admin registered successfully.' AS Message,
           SCOPE_IDENTITY() AS UserId, @Name AS Name;
END
GO

-- ── 3. sp_RegisterUser ─────────────────────────────────────
-- Admin registers a user. Checks global email uniqueness.
CREATE OR ALTER PROCEDURE sp_RegisterUser
    @AdminId      INT,
    @Name         NVARCHAR(200),
    @Email        NVARCHAR(256),
    @PasswordHash NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;

    -- Verify the AdminId actually belongs to an Admin
    IF NOT EXISTS (SELECT 1 FROM Users WHERE UserId = @AdminId AND Role = 'Admin')
    BEGIN
        SELECT 0 AS Status, 'Invalid admin account.' AS Message,
               NULL AS UserId, NULL AS Name;
        RETURN;
    END

    -- Global email uniqueness check
    IF EXISTS (SELECT 1 FROM Users WHERE Email = @Email)
    BEGIN
        SELECT 0 AS Status, 'An account with this email already exists.' AS Message,
               NULL AS UserId, NULL AS Name;
        RETURN;
    END

    INSERT INTO Users (Name, Email, PasswordHash, Role, AdminId)
    VALUES (@Name, @Email, @PasswordHash, 'User', @AdminId);

    SELECT 1 AS Status, 'User registered successfully.' AS Message,
           SCOPE_IDENTITY() AS UserId, @Name AS Name;
END
GO

-- ── 4. sp_DeleteAdmin ──────────────────────────────────────
-- Deletes admin; ON DELETE CASCADE removes all their users automatically.
CREATE OR ALTER PROCEDURE sp_DeleteAdmin
    @AdminId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Users WHERE UserId = @AdminId AND Role = 'Admin')
    BEGIN
        SELECT 0 AS Status, 'Admin not found.' AS Message,
               NULL AS UserId, NULL AS Name;
        RETURN;
    END

    DELETE FROM Users WHERE UserId = @AdminId;

    SELECT 1 AS Status, 'Admin and all associated users deleted.' AS Message,
           @AdminId AS UserId, NULL AS Name;
END
GO

-- ── 5. sp_GetUsersByAdmin ──────────────────────────────────
CREATE OR ALTER PROCEDURE sp_GetUsersByAdmin
    @AdminId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT UserId, Name, Email, CreatedAt
    FROM Users
    WHERE AdminId = @AdminId AND Role = 'User'
    ORDER BY CreatedAt DESC;
END
GO

-- ── 6. sp_DeleteUser ───────────────────────────────────────
-- Admin can only delete their own users.
CREATE OR ALTER PROCEDURE sp_DeleteUser
    @UserId  INT,
    @AdminId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1 FROM Users
        WHERE UserId = @UserId AND AdminId = @AdminId AND Role = 'User'
    )
    BEGIN
        SELECT 0 AS Status, 'User not found or does not belong to this admin.' AS Message,
               NULL AS UserId, NULL AS Name;
        RETURN;
    END

    DELETE FROM Users WHERE UserId = @UserId;

    SELECT 1 AS Status, 'User deleted successfully.' AS Message,
           @UserId AS UserId, NULL AS Name;
END
GO

-- ── 7. sp_GetAllPolls — scope to admin's polls for users ───
-- Users only see polls created by their own admin.
-- Admins see only their own polls (pass UserId = 0 for admin, adminId for scoping).
CREATE OR ALTER PROCEDURE sp_GetAllPolls
    @UserId INT = 0
AS
BEGIN
    SET NOCOUNT ON;

    IF @UserId = 0
    BEGIN
        -- Called by admin dashboard — returns all polls (admin passes their own ID via AdminId param)
        -- For backward compat, return all polls when UserId = 0
        SELECT
            p.PollId, p.Title, p.Description, p.IsActive, p.IsResultVisible, p.CreatedAt,
            po.OptionId, po.OptionText,
            COUNT(v.VoteId) AS VoteCount,
            NULL AS UserVotedOptionId
        FROM Polls p
        LEFT JOIN PollOptions po ON po.PollId = p.PollId
        LEFT JOIN Votes v ON v.OptionId = po.OptionId
        GROUP BY p.PollId, p.Title, p.Description, p.IsActive, p.IsResultVisible, p.CreatedAt,
                 po.OptionId, po.OptionText
        ORDER BY p.CreatedAt DESC;
    END
    ELSE
    BEGIN
        -- Called by user — find their admin, return only that admin's polls
        DECLARE @AdminId INT;
        SELECT @AdminId = AdminId FROM Users WHERE UserId = @UserId AND Role = 'User';

        SELECT
            p.PollId, p.Title, p.Description, p.IsActive, p.IsResultVisible, p.CreatedAt,
            po.OptionId, po.OptionText,
            COUNT(v.VoteId) AS VoteCount,
            MAX(CASE WHEN v.UserId = @UserId THEN v.OptionId ELSE NULL END) AS UserVotedOptionId
        FROM Polls p
        LEFT JOIN PollOptions po ON po.PollId = p.PollId
        LEFT JOIN Votes v ON v.OptionId = po.OptionId
        WHERE p.AdminId = @AdminId
        GROUP BY p.PollId, p.Title, p.Description, p.IsActive, p.IsResultVisible, p.CreatedAt,
                 po.OptionId, po.OptionText
        ORDER BY p.CreatedAt DESC;
    END
END
GO

-- ── 8. sp_GetAllPollsByAdmin ───────────────────────────────
-- Admin fetches only their own polls.
CREATE OR ALTER PROCEDURE sp_GetAllPollsByAdmin
    @AdminId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.PollId, p.Title, p.Description, p.IsActive, p.IsResultVisible, p.CreatedAt,
        po.OptionId, po.OptionText,
        COUNT(v.VoteId) AS VoteCount,
        NULL AS UserVotedOptionId
    FROM Polls p
    LEFT JOIN PollOptions po ON po.PollId = p.PollId
    LEFT JOIN Votes v ON v.OptionId = po.OptionId
    WHERE p.AdminId = @AdminId
    GROUP BY p.PollId, p.Title, p.Description, p.IsActive, p.IsResultVisible, p.CreatedAt,
             po.OptionId, po.OptionText
    ORDER BY p.CreatedAt DESC;
END
GO
