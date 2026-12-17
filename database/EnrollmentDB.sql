-- Run this once in SQL Server Management Studio or the VS Code SQL Server extension.
CREATE DATABASE EnrollmentDB;
GO
USE EnrollmentDB;
GO

CREATE TABLE Students (
    StudentNumber VARCHAR(20)  NOT NULL PRIMARY KEY,
    FirstName     NVARCHAR(50) NOT NULL,
    MiddleName    NVARCHAR(50) NULL,
    LastName      NVARCHAR(50) NOT NULL,
    Program       VARCHAR(20)  NOT NULL,
    YearLevel     INT          NOT NULL,
    Section       VARCHAR(10)  NOT NULL
);

CREATE TABLE Subjects (
    SubjectCode  VARCHAR(20)   NOT NULL PRIMARY KEY,
    SubjectTitle NVARCHAR(100) NOT NULL,
    Units        INT           NOT NULL
);

CREATE TABLE Enrollments (
    StudentNumber VARCHAR(20) NOT NULL REFERENCES Students(StudentNumber),
    SubjectCode   VARCHAR(20) NOT NULL REFERENCES Subjects(SubjectCode),
    PRIMARY KEY (StudentNumber, SubjectCode)
);

-- Sample subjects: replace the codes and units with your real ones.
INSERT INTO Subjects (SubjectCode, SubjectTitle, Units) VALUES
    ('SUBJ101', 'Introduction to Computing', 3),
    ('SUBJ102', 'Basic Computer Hardware Servicing', 3),
    ('SUBJ103', 'PATHFIT 1', 2),
    ('SUBJ104', 'Advanced Programming', 3);
GO
