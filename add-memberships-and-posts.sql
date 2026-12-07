PRAGMA foreign_keys=ON;
BEGIN TRANSACTION;
CREATE TABLE GroupMemberships (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    GroupId INTEGER NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    FOREIGN KEY (GroupId) REFERENCES Groups(Id) ON DELETE CASCADE
);

CREATE TABLE Posts (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER,
    Content TEXT NOT NULL,
    Date TEXT NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);

INSERT INTO GroupMemberships (UserId, GroupId) VALUES
    (1, 1), (2, 1), (3, 2),
    (4, 2), (5, 1);

INSERT INTO Posts (UserId, Content, Date) VALUES
    (1, 'Hello, world!', '2025-02-28'),
    (2, 'Welcome to the Admin group!', '2025-02-28'),
    (3, 'Looking forward to new challenges.', '2025-02-28');
COMMIT;