using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InnovatorsHub.Migrations
{
    public partial class FixLikesSaves_CreateFksNoAction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1) Remove duplicate Likes (if any)
            migrationBuilder.Sql(@"
                IF OBJECT_ID(N'dbo.Likes', N'U') IS NOT NULL
                BEGIN
                    WITH Dups AS (
                        SELECT Id, ROW_NUMBER() OVER (PARTITION BY IdeaId, InvestorId ORDER BY Id) rn
                        FROM dbo.Likes
                    )
                    DELETE FROM dbo.Likes WHERE Id IN (SELECT Id FROM Dups WHERE rn > 1);
                END
            ");

            // 2) Remove duplicate Saves (if any)
            migrationBuilder.Sql(@"
                IF OBJECT_ID(N'dbo.Saves', N'U') IS NOT NULL
                BEGIN
                    WITH Dups AS (
                        SELECT Id, ROW_NUMBER() OVER (PARTITION BY IdeaId, InvestorId ORDER BY Id) rn
                        FROM dbo.Saves
                    )
                    DELETE FROM dbo.Saves WHERE Id IN (SELECT Id FROM Dups WHERE rn > 1);
                END
            ");

            // 3) Create Likes table if does not exist (and set FKs properly)
            migrationBuilder.Sql(@"
                IF OBJECT_ID(N'dbo.Likes', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Likes (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        IdeaId INT NOT NULL,
                        InvestorId INT NOT NULL
                    );

                    ALTER TABLE dbo.Likes
                        ADD CONSTRAINT FK_Likes_Ideas_IdeaId FOREIGN KEY (IdeaId)
                        REFERENCES dbo.Ideas(Id) ON DELETE CASCADE;

                    ALTER TABLE dbo.Likes
                        ADD CONSTRAINT FK_Likes_Users_InvestorId FOREIGN KEY (InvestorId)
                        REFERENCES dbo.Users(Id) ON DELETE NO ACTION;
                END
                ELSE
                BEGIN
                    -- If Likes exists, ensure FK on InvestorId is NO ACTION
                    DECLARE @fk nvarchar(128);
                    SELECT @fk = fk.name
                    FROM sys.foreign_keys fk
                    JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
                    JOIN sys.columns c ON fkc.parent_object_id = c.object_id AND fkc.parent_column_id = c.column_id
                    WHERE fk.parent_object_id = OBJECT_ID('dbo.Likes') AND c.name = 'InvestorId';

                    IF @fk IS NOT NULL
                    BEGIN
                        EXEC('ALTER TABLE dbo.Likes DROP CONSTRAINT [' + @fk + ']');
                    END

                    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Likes_Users_InvestorId')
                    BEGIN
                        ALTER TABLE dbo.Likes
                        ADD CONSTRAINT FK_Likes_Users_InvestorId FOREIGN KEY (InvestorId)
                        REFERENCES dbo.Users(Id) ON DELETE NO ACTION;
                    END
                END
            ");

            // 4) Create Saves table if does not exist (and set FKs properly)
            migrationBuilder.Sql(@"
                IF OBJECT_ID(N'dbo.Saves', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Saves (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        IdeaId INT NOT NULL,
                        InvestorId INT NOT NULL
                    );

                    ALTER TABLE dbo.Saves
                        ADD CONSTRAINT FK_Saves_Ideas_IdeaId FOREIGN KEY (IdeaId)
                        REFERENCES dbo.Ideas(Id) ON DELETE CASCADE;

                    ALTER TABLE dbo.Saves
                        ADD CONSTRAINT FK_Saves_Users_InvestorId FOREIGN KEY (InvestorId)
                        REFERENCES dbo.Users(Id) ON DELETE NO ACTION;
                END
                ELSE
                BEGIN
                    DECLARE @fk2 nvarchar(128);
                    SELECT @fk2 = fk.name
                    FROM sys.foreign_keys fk
                    JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
                    JOIN sys.columns c ON fkc.parent_object_id = c.object_id AND fkc.parent_column_id = c.column_id
                    WHERE fk.parent_object_id = OBJECT_ID('dbo.Saves') AND c.name = 'InvestorId';

                    IF @fk2 IS NOT NULL
                    BEGIN
                        EXEC('ALTER TABLE dbo.Saves DROP CONSTRAINT [' + @fk2 + ']');
                    END

                    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Saves_Users_InvestorId')
                    BEGIN
                        ALTER TABLE dbo.Saves
                        ADD CONSTRAINT FK_Saves_Users_InvestorId FOREIGN KEY (InvestorId)
                        REFERENCES dbo.Users(Id) ON DELETE NO ACTION;
                    END
                END
            ");

            // 5) Create unique composite indexes (IdeaId, InvestorId) if not present
            migrationBuilder.Sql(@"
                IF OBJECT_ID(N'dbo.Likes', N'U') IS NOT NULL
                    AND NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name = 'IX_Likes_IdeaId_InvestorId' AND object_id = OBJECT_ID('dbo.Likes'))
                BEGIN
                    CREATE UNIQUE INDEX IX_Likes_IdeaId_InvestorId ON dbo.Likes (IdeaId, InvestorId);
                END

                IF OBJECT_ID(N'dbo.Saves', N'U') IS NOT NULL
                    AND NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name = 'IX_Saves_IdeaId_InvestorId' AND object_id = OBJECT_ID('dbo.Saves'))
                BEGIN
                    CREATE UNIQUE INDEX IX_Saves_IdeaId_InvestorId ON dbo.Saves (IdeaId, InvestorId);
                END
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop composite indexes, drop FKs we added (if present). Keep conservative to avoid data loss.
            migrationBuilder.Sql(@"
                IF EXISTS(SELECT 1 FROM sys.indexes WHERE name = 'IX_Likes_IdeaId_InvestorId' AND object_id = OBJECT_ID('dbo.Likes'))
                BEGIN
                    DROP INDEX IX_Likes_IdeaId_InvestorId ON dbo.Likes;
                END

                IF EXISTS(SELECT 1 FROM sys.indexes WHERE name = 'IX_Saves_IdeaId_InvestorId' AND object_id = OBJECT_ID('dbo.Saves'))
                BEGIN
                    DROP INDEX IX_Saves_IdeaId_InvestorId ON dbo.Saves;
                END

                IF EXISTS(SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Likes_Users_InvestorId')
                BEGIN
                    ALTER TABLE dbo.Likes DROP CONSTRAINT FK_Likes_Users_InvestorId;
                END

                IF EXISTS(SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Saves_Users_InvestorId')
                BEGIN
                    ALTER TABLE dbo.Saves DROP CONSTRAINT FK_Saves_Users_InvestorId;
                END
            ");
        }
    }
}
