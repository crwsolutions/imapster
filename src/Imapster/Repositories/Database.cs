using Imapster.Services;
using Microsoft.Data.Sqlite;

namespace Imapster.Repositories;

internal static class Database
{
    internal static string DbPath { get; private set; } = default!;

    internal static void Initialize()
    {
        DbPath = Path.Combine(FileSystem.AppDataDirectory, "imapster_data.db");
        Debug.WriteLine("SQLite: " + DbPath);
        //File.Delete(DbPath);
        if (!File.Exists(DbPath))
        {
            CreateDatabase();
        }
        else
        {
            Migrate();
        }
    }

    private static void Migrate()
    {
        using var connection = new SqliteConnection($"Data Source={DbPath}");
        connection.Open();

        // Check if AttachmentArchivePath column exists in Accounts table
        var checkColumn = new SqliteCommand(
            "SELECT name FROM pragma_table_info('Accounts') WHERE name='AttachmentArchivePath'",
            connection);
        var exists = (checkColumn.ExecuteScalar() as string) != null;

        if (!exists)
        {
            using var alterCmd = new SqliteCommand(
                "ALTER TABLE Accounts ADD COLUMN AttachmentArchivePath NVARCHAR(500) NULL",
                connection);
            alterCmd.ExecuteNonQuery();
            Debug.WriteLine("Migration: Added AttachmentArchivePath column to Accounts table");
        }

        // Add Cc/Bcc and sender-auth columns to the Emails table if missing
        foreach (var (column, definition) in new[]
        {
            ("CcAddress", "NVARCHAR(255) NULL"),
            ("BccAddress", "NVARCHAR(255) NULL"),
            ("ReturnPath", "NVARCHAR(500) NULL"),
            ("MessageId", "NVARCHAR(500) NULL"),
            ("EnvelopeTo", "NVARCHAR(255) NULL"),
            ("DeliveredTo", "NVARCHAR(255) NULL"),
            ("DkimDomain", "NVARCHAR(255) NULL"),
            ("SpfResult", "NVARCHAR(255) NULL"),
            ("OriginIp", "NVARCHAR(64) NULL"),
            ("OriginHost", "NVARCHAR(255) NULL"),
        })
        {
            var emailCheck = new SqliteCommand(
                $"SELECT name FROM pragma_table_info('Emails') WHERE name='{column}'",
                connection);
            if ((emailCheck.ExecuteScalar() as string) is null)
            {
                using var alterEmail = new SqliteCommand(
                    $"ALTER TABLE Emails ADD COLUMN {column} {definition}",
                    connection);
                alterEmail.ExecuteNonQuery();
                Debug.WriteLine($"Migration: Added {column} column to Emails table");
            }
        }
    }

    private static void CreateDatabase()
    {
        using var connection = new SqliteConnection($"Data Source={DbPath}");
        connection.Open();

        // Create Accounts table with auto-incrementing Id
        using var command1 = new SqliteCommand(
            """
            CREATE TABLE Accounts (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name NVARCHAR(255) NOT NULL,
            Server NVARCHAR(255) NOT NULL,
            Port INTEGER NOT NULL,
            UseSsl BOOLEAN NOT NULL,
            Username NVARCHAR(255) NOT NULL,
            Password NVARCHAR(255) NOT NULL
            );
            """, connection);
        command1.ExecuteNonQuery();

        // Create Folders table with foreign key to Accounts
        using var command2 = new SqliteCommand(
            """
            CREATE TABLE Folders (
            AccountId INTEGER NOT NULL,
            Id NVARCHAR(255) NOT NULL,
            Name NVARCHAR(255) NOT NULL,
            UnreadCount INTEGER NOT NULL,
            IsTrash BOOLEAN NOT NULL,
            PRIMARY KEY (AccountId, Id),
            FOREIGN KEY (AccountId) REFERENCES Accounts(Id)
            );
            """, connection);
        command2.ExecuteNonQuery();

        // Create Emails table with composite primary key (AccountId, FolderId, Id) and uint Id
        using var command3 = new SqliteCommand(
            """
            CREATE TABLE Emails (
            AccountId INTEGER NOT NULL,
            FolderId NVARCHAR(255) NOT NULL,
            Id INTEGER NOT NULL,
            FromAddress NVARCHAR(255) NOT NULL,
            ToAddress NVARCHAR(255) NOT NULL,
            CcAddress NVARCHAR(255) NULL,
            BccAddress NVARCHAR(255) NULL,
            ReturnPath NVARCHAR(500) NULL,
            MessageId NVARCHAR(500) NULL,
            EnvelopeTo NVARCHAR(255) NULL,
            DeliveredTo NVARCHAR(255) NULL,
            DkimDomain NVARCHAR(255) NULL,
            SpfResult NVARCHAR(255) NULL,
            OriginIp NVARCHAR(64) NULL,
            OriginHost NVARCHAR(255) NULL,
            Date DATETIME NOT NULL,
            Subject NVARCHAR(255) NOT NULL,
            Body TEXT NOT NULL,
            IsRead BOOLEAN NOT NULL,
            Attachments TEXT NULL,
            Size INTEGER NULL,
            AiSummary TEXT NULL,
            AiCategory NVARCHAR(255) NULL,
            AiDelete BOOLEAN NULL,
            AiDeleteMotivation TEXT NULL,
            PRIMARY KEY (AccountId, FolderId, Id),
            FOREIGN KEY (AccountId, FolderId) REFERENCES Folders(AccountId, Id),
            FOREIGN KEY (AccountId) REFERENCES Accounts(Id)
            );
            """, connection);
        command3.ExecuteNonQuery();

        // Create PromptTemplates table with fixed IDs (1 = VerwijderRegels, 2 = BehoudenRegels)
        using var command4 = new SqliteCommand(
            """
            CREATE TABLE PromptTemplates (
            Id INTEGER PRIMARY KEY,
            Prompt TEXT NOT NULL
            );
            """, connection);
        command4.ExecuteNonQuery();

        // Insert default rules with fixed IDs using constants from EmailAiService
        var verwijderRegels = EmailAiService.DefaultVerwijderRegels;
        var behoudenRegels = EmailAiService.DefaultBehoudenRegels;

        using var command5 = new SqliteCommand(
            $$"""
            INSERT INTO PromptTemplates (Id, Prompt) VALUES 
                (1, @Verwijder),
                (2, @Behouden);
            """, connection);
        command5.Parameters.AddWithValue("@Verwijder", verwijderRegels);
        command5.Parameters.AddWithValue("@Behouden", behoudenRegels);
        command5.ExecuteNonQuery();
    }
}
