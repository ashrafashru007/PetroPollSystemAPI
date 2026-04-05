-- ============================================================
-- Migration: Friday Suggestion — Multi-Topic Fix
-- Run against PollSystemDB
-- ============================================================

-- ── 1. Ensure friday_suggestions table supports multiple topics per admin ──
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'FridaySuggestions')
BEGIN
    CREATE TABLE FridaySuggestions (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        AdminId     INT NOT NULL,
        Topic       NVARCHAR(500) NOT NULL,
        Description NVARCHAR(1000) NULL,
        IsActive    BIT NOT NULL DEFAULT 1,
        CreatedAt   DATETIME NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_FS_Admin FOREIGN KEY (AdminId) REFERENCES Users(Id) ON DELETE CASCADE
    );
END
GO

-- ── 2. Ensure friday_suggestion_entries has unique constraint per user per topic ──
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'FridaySuggestionEntries')
BEGIN
    CREATE TABLE FridaySuggestionEntries (
        Id                  INT IDENTITY(1,1) PRIMARY KEY,
        FridaySuggestionId  INT NOT NULL,
        UserId              INT NOT NULL,
        SuggestionText      NVARCHAR(500) NOT NULL,
        SubmittedAt         DATETIME NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT FK_FSE_Topic FOREIGN KEY (FridaySuggestionId) REFERENCES FridaySuggestions(Id) ON DELETE CASCADE,
        CONSTRAINT FK_FSE_User  FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE NO ACTION,
        CONSTRAINT UQ_FSE_UserTopic UNIQUE (FridaySuggestionId, UserId)
    );
END
ELSE
BEGIN
    -- Add unique constraint if table exists but constraint is missing
    IF NOT EXISTS (
        SELECT 1 FROM sys.key_constraints
        WHERE name = 'UQ_FSE_UserTopic' AND parent_object_id = OBJECT_ID('FridaySuggestionEntries')
    )
    BEGIN
        ALTER TABLE FridaySuggestionEntries
            ADD CONSTRAINT UQ_FSE_UserTopic UNIQUE (FridaySuggestionId, UserId);
    END
END
GO

-- ── 3. sp_CreateFridaySuggestion — no restriction on active count ──────────
CREATE OR ALTER PROCEDURE sp_CreateFridaySuggestion
    @AdminId     INT,
    @Topic       NVARCHAR(500),
    @Description NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Users WHERE Id = @AdminId AND Role = 'Admin')
    BEGIN
        SELECT -1 AS Status, 'Invalid admin.' AS Message, NULL AS Id;
        RETURN;
    END

    INSERT INTO FridaySuggestions (AdminId, Topic, Description, IsActive)
    VALUES (@AdminId, @Topic, @Description, 1);

    SELECT 1 AS Status, 'Friday Suggestion topic posted.' AS Message, SCOPE_IDENTITY() AS Id;
END
GO

-- ── 4. sp_GetFridaySuggestionsByAdmin — returns ALL topics with anonymous entries ──
CREATE OR ALTER PROCEDURE sp_GetFridaySuggestionsByAdmin
    @AdminId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        fs.Id,
        fs.AdminId,
        fs.Topic,
        fs.Description,
        fs.IsActive,
        fs.CreatedAt,
        fse.Id          AS EntryId,
        fse.SuggestionText,
        fse.SubmittedAt
    FROM FridaySuggestions fs
    LEFT JOIN FridaySuggestionEntries fse ON fse.FridaySuggestionId = fs.Id
    WHERE fs.AdminId = @AdminId
    ORDER BY fs.CreatedAt DESC, fse.SubmittedAt ASC;
END
GO

-- ── 5. sp_SetFridaySuggestionStatus — toggle active/inactive ────────────────
CREATE OR ALTER PROCEDURE sp_SetFridaySuggestionStatus
    @Id       INT,
    @AdminId  INT,
    @IsActive BIT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM FridaySuggestions WHERE Id = @Id AND AdminId = @AdminId)
    BEGIN
        SELECT 0 AS Status, 'Topic not found.' AS Message, NULL AS Id;
        RETURN;
    END

    UPDATE FridaySuggestions SET IsActive = @IsActive WHERE Id = @Id AND AdminId = @AdminId;

    SELECT 1 AS Status,
           CASE WHEN @IsActive = 1 THEN 'Topic set to Active.' ELSE 'Topic set to Inactive.' END AS Message,
           @Id AS Id;
END
GO

-- ── 6. sp_DeleteFridaySuggestion — delete topic + cascade entries ────────────
CREATE OR ALTER PROCEDURE sp_DeleteFridaySuggestion
    @Id      INT,
    @AdminId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM FridaySuggestions WHERE Id = @Id AND AdminId = @AdminId)
    BEGIN
        SELECT 0 AS Status, 'Topic not found.' AS Message, NULL AS Id;
        RETURN;
    END

    DELETE FROM FridaySuggestions WHERE Id = @Id AND AdminId = @AdminId;

    SELECT 1 AS Status, 'Topic deleted.' AS Message, @Id AS Id;
END
GO

-- ── 7. sp_GetActiveFridaySuggestionsForUser — all active topics for user's admin ──
CREATE OR ALTER PROCEDURE sp_GetActiveFridaySuggestionsForUser
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @AdminId INT;
    SELECT @AdminId = AdminId FROM Users WHERE Id = @UserId AND Role = 'User';

    IF @AdminId IS NULL
    BEGIN
        SELECT 0 AS Id, NULL AS Topic, NULL AS Description, 0 AS IsActive, NULL AS CreatedAt WHERE 1=0;
        RETURN;
    END

    SELECT
        fs.Id,
        fs.Topic,
        fs.Description,
        fs.IsActive,
        fs.CreatedAt
    FROM FridaySuggestions fs
    WHERE fs.AdminId = @AdminId AND fs.IsActive = 1
    ORDER BY fs.CreatedAt DESC;
END
GO

-- ── 8. sp_SubmitFridaySuggestion — one submission per user per topic ─────────
CREATE OR ALTER PROCEDURE sp_SubmitFridaySuggestion
    @FridaySuggestionId INT,
    @UserId             INT,
    @SuggestionText     NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;

    -- Topic must exist and be active
    IF NOT EXISTS (SELECT 1 FROM FridaySuggestions WHERE Id = @FridaySuggestionId AND IsActive = 1)
    BEGIN
        SELECT 0 AS Status, 'This topic is no longer active.' AS Message, NULL AS Id;
        RETURN;
    END

    -- Enforce one submission per user per topic
    IF EXISTS (SELECT 1 FROM FridaySuggestionEntries WHERE FridaySuggestionId = @FridaySuggestionId AND UserId = @UserId)
    BEGIN
        SELECT 0 AS Status, 'You have already submitted your suggestion for this topic.' AS Message, NULL AS Id;
        RETURN;
    END

    INSERT INTO FridaySuggestionEntries (FridaySuggestionId, UserId, SuggestionText)
    VALUES (@FridaySuggestionId, @UserId, @SuggestionText);

    SELECT 1 AS Status, 'Suggestion submitted successfully.' AS Message, SCOPE_IDENTITY() AS Id;
END
GO

-- ── 9. sp_GetMyFridaySuggestion — user's own submission for a topic ──────────
CREATE OR ALTER PROCEDURE sp_GetMyFridaySuggestion
    @FridaySuggestionId INT,
    @UserId             INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT SuggestionText, SubmittedAt
    FROM FridaySuggestionEntries
    WHERE FridaySuggestionId = @FridaySuggestionId AND UserId = @UserId;
END
GO
