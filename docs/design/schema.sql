PRAGMA foreign_keys = ON;

CREATE TABLE Categories (
    Id INTEGER PRIMARY KEY,
    Name TEXT NOT NULL CHECK (length(trim(Name)) > 0),
    NameKey TEXT NOT NULL,
    Type INTEGER NOT NULL CHECK (Type IN (0, 1)),
    IsPredefined INTEGER NOT NULL CHECK (IsPredefined IN (0, 1)),
    UNIQUE (NameKey, Type)
);

CREATE TABLE Transactions (
    Id INTEGER PRIMARY KEY,
    CategoryId INTEGER NOT NULL,
    AmountCents INTEGER NOT NULL CHECK (AmountCents > 0),
    Date TEXT NOT NULL,
    Description TEXT,
    FOREIGN KEY (CategoryId)
        REFERENCES Categories(Id) ON DELETE RESTRICT
);

CREATE TABLE Budgets (
    Id INTEGER PRIMARY KEY,
    CategoryId INTEGER,
    Month TEXT NOT NULL,
    LimitCents INTEGER NOT NULL CHECK (LimitCents > 0),
    FOREIGN KEY (CategoryId)
        REFERENCES Categories(Id) ON DELETE RESTRICT
);

CREATE INDEX IX_Transactions_Date
    ON Transactions(Date);

CREATE INDEX IX_Transactions_CategoryId
    ON Transactions(CategoryId);

CREATE UNIQUE INDEX UX_Budgets_Category_Month
    ON Budgets(CategoryId, Month)
    WHERE CategoryId IS NOT NULL;

CREATE UNIQUE INDEX UX_Budgets_Total_Month
    ON Budgets(Month)
    WHERE CategoryId IS NULL;
