CREATE TABLE Authors (
    ID INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(100) NOT NULL
);

CREATE TABLE Books (
    ID INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(200) NOT NULL,
    AuthorID INT NOT NULL,
    PublicationYear INT NOT NULL,
    CONSTRAINT FK_Books_Authors FOREIGN KEY (AuthorID)
        REFERENCES Authors(ID)
        ON DELETE CASCADE
);

INSERT INTO Authors (Name) VALUES
('Robert C. Martin'),
('Jeffrey Richter');

INSERT INTO Books (Title, AuthorID, PublicationYear) VALUES
('Clean Code', 1, 2008),
('The Clean Coder', 2, 2011),
('CLR via C#', 3, 2012);

UPDATE Books
SET PublicationYear = 2013
WHERE ID = 2;

DELETE FROM Books
WHERE ID = 3;

SELECT 
    b.Title,
    a.Name AS AuthorName,
    b.PublicationYear
FROM Books b
INNER JOIN Authors a ON b.AuthorID = a.ID
WHERE b.PublicationYear > 2010;