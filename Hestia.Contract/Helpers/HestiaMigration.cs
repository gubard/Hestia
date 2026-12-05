using System.Collections.Frozen;
using Nestor.Db.Models;

namespace Hestia.Contract.Helpers;

public static class HestiaMigration
{
    public static readonly FrozenDictionary<string, SqlQuery> Migrations;

    static HestiaMigration()
    {
        Migrations = new Dictionary<string, SqlQuery>
        {
            {
                "0000_00_00_02_01",
                @"
CREATE TABLE IF NOT EXISTS ToDos (
    Id TEXT PRIMARY KEY NOT NULL,
    Name TEXT NOT NULL CHECK(length(Name) <= 255),
    NormalizeName TEXT NOT NULL CHECK(length(NormalizeName) <= 255),
    OrderIndex INTEGER NOT NULL,
    Description TEXT NOT NULL CHECK(length(Description) <= 10000),
    CreatedDateTime TEXT NOT NULL,
    Type INTEGER NOT NULL,
    IsBookmark INTEGER NOT NULL CHECK(IsBookmark IN (0, 1)),
    IsFavorite INTEGER NOT NULL CHECK(IsFavorite IN (0, 1)),
    DueDate TEXT NOT NULL,
    IsCompleted INTEGER NOT NULL CHECK(IsCompleted IN (0, 1)),
    TypeOfPeriodicity INTEGER NOT NULL,
    WeeklyDays TEXT NOT NULL,
    MonthlyDays TEXT NOT NULL,
    AnnuallyDays TEXT NOT NULL,
    LastCompleted TEXT,
    DaysOffset INTEGER NOT NULL,
    MonthsOffset INTEGER NOT NULL,
    WeeksOffset INTEGER NOT NULL,
    YearsOffset INTEGER NOT NULL,
    ChildrenCompletionType INTEGER NOT NULL,
    CurrentCircleOrderIndex INTEGER NOT NULL,
    Link TEXT NOT NULL CHECK(length(Link) <= 1000),
    IsRequiredCompleteInDueDate INTEGER NOT NULL CHECK(IsRequiredCompleteInDueDate IN (0, 1)),
    DescriptionType INTEGER NOT NULL,
    Icon TEXT NOT NULL,
    Color TEXT NOT NULL,
    RemindDaysBefore INTEGER NOT NULL,
    ReferenceId TEXT,
    ParentId TEXT,
    -- Optional: Foreign key constraint for self-referencing ParentId
    FOREIGN KEY (ParentId) REFERENCES ToDos (Id)
);
"
            },
            { "0000_00_00_02_02", "UPDATE ToDos SET NormalizeName = UPPER(Name);" },
            {
                "0000_00_00_02_03",
                @"
CREATE TABLE IF NOT EXISTS ToDos_New (
    Id TEXT PRIMARY KEY NOT NULL,
    Name TEXT NOT NULL CHECK(length(Name) <= 255),
    NormalizeName TEXT NOT NULL CHECK(length(NormalizeName) <= 255),
    OrderIndex INTEGER NOT NULL,
    Description TEXT NOT NULL CHECK(length(Description) <= 10000),
    CreatedDateTime TEXT NOT NULL,
    Type INTEGER NOT NULL,
    IsBookmark INTEGER NOT NULL CHECK(IsBookmark IN (0, 1)),
    IsFavorite INTEGER NOT NULL CHECK(IsFavorite IN (0, 1)),
    DueDate TEXT NOT NULL,
    IsCompleted INTEGER NOT NULL CHECK(IsCompleted IN (0, 1)),
    TypeOfPeriodicity INTEGER NOT NULL,
    WeeklyDays TEXT NOT NULL,
    MonthlyDays TEXT NOT NULL,
    AnnuallyDays TEXT NOT NULL,
    LastCompleted TEXT,
    DaysOffset INTEGER NOT NULL,
    MonthsOffset INTEGER NOT NULL,
    WeeksOffset INTEGER NOT NULL,
    YearsOffset INTEGER NOT NULL,
    ChildrenCompletionType INTEGER NOT NULL,
    CurrentCircleOrderIndex INTEGER NOT NULL,
    Link TEXT NOT NULL CHECK(length(Link) <= 1000),
    IsRequiredCompleteInDueDate INTEGER NOT NULL CHECK(IsRequiredCompleteInDueDate IN (0, 1)),
    DescriptionType INTEGER NOT NULL,
    Icon TEXT NOT NULL,
    Color TEXT NOT NULL,
    RemindDaysBefore INTEGER NOT NULL,
    ReferenceId TEXT,
    ParentId TEXT
);
"
            },
            { "0000_00_00_02_04", "INSERT INTO ToDos_New SELECT * FROM ToDos;" },
            { "0000_00_00_02_05", "DROP TABLE ToDos;" },
            { "0000_00_00_02_06", "ALTER TABLE ToDos_New RENAME TO ToDos;" },
            {
                "0000_00_00_02_07",
                @"
CREATE TABLE IF NOT EXISTS ToDos_New (
    Id TEXT PRIMARY KEY NOT NULL,
    Name TEXT NOT NULL CHECK(length(Name) <= 255),
    NormalizeName TEXT NOT NULL CHECK(length(NormalizeName) <= 255),
    OrderIndex INTEGER NOT NULL,
    Description TEXT NOT NULL CHECK(length(Description) <= 10000),
    CreatedDateTime TEXT NOT NULL,
    Type INTEGER NOT NULL,
    IsBookmark INTEGER NOT NULL CHECK(IsBookmark IN (0, 1)),
    IsFavorite INTEGER NOT NULL CHECK(IsFavorite IN (0, 1)),
    DueDate INTEGER NOT NULL,
    IsCompleted INTEGER NOT NULL CHECK(IsCompleted IN (0, 1)),
    TypeOfPeriodicity INTEGER NOT NULL,
    WeeklyDays TEXT NOT NULL,
    MonthlyDays TEXT NOT NULL,
    AnnuallyDays TEXT NOT NULL,
    LastCompleted TEXT,
    DaysOffset INTEGER NOT NULL,
    MonthsOffset INTEGER NOT NULL,
    WeeksOffset INTEGER NOT NULL,
    YearsOffset INTEGER NOT NULL,
    ChildrenCompletionType INTEGER NOT NULL,
    CurrentCircleOrderIndex INTEGER NOT NULL,
    Link TEXT NOT NULL CHECK(length(Link) <= 1000),
    IsRequiredCompleteInDueDate INTEGER NOT NULL CHECK(IsRequiredCompleteInDueDate IN (0, 1)),
    DescriptionType INTEGER NOT NULL,
    Icon TEXT NOT NULL,
    Color TEXT NOT NULL,
    RemindDaysBefore INTEGER NOT NULL,
    ReferenceId TEXT,
    ParentId TEXT
);
"
            },
            {
                "0000_00_00_02_08",
                "INSERT INTO ToDos_New SELECT Id, Name, NormalizeName, OrderIndex, Description, CreatedDateTime, Type, IsBookmark, IsFavorite, CAST(julianday(DueDate) - julianday('0001-01-01') AS INTEGER)  AS DueDate, IsCompleted, TypeOfPeriodicity, WeeklyDays, MonthlyDays, AnnuallyDays, LastCompleted, DaysOffset, MonthsOffset, WeeksOffset, YearsOffset, ChildrenCompletionType, CurrentCircleOrderIndex, Link, IsRequiredCompleteInDueDate, DescriptionType, Icon, Color, RemindDaysBefore, ReferenceId, ParentId  FROM ToDos;"
            },
            { "0000_00_00_02_09", "DROP TABLE ToDos;" },
            { "0000_00_00_02_10", "ALTER TABLE ToDos_New RENAME TO ToDos;" },
        }.ToFrozenDictionary();
    }
}
