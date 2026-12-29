CREATE DATABASE IF NOT EXISTS StudentManagement
  CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE StudentManagement;

CREATE TABLE IF NOT EXISTS Departments (
    DepartmentId INT NOT NULL AUTO_INCREMENT,
    DepartmentName VARCHAR(100) NOT NULL,
    PRIMARY KEY (DepartmentId),
    UNIQUE KEY UQ_Departments_Name (DepartmentName)
);

CREATE TABLE IF NOT EXISTS Students (
    StudentId INT NOT NULL AUTO_INCREMENT,
    FirstName VARCHAR(60) NOT NULL,
    LastName VARCHAR(60) NOT NULL,
    Email VARCHAR(150) NOT NULL,
    Phone VARCHAR(30) NULL,
    DateOfBirth DATE NOT NULL,
    DepartmentId INT NOT NULL,
    EnrollmentDate DATE NOT NULL DEFAULT (CURRENT_DATE),
    CreatedAt TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (StudentId),
    UNIQUE KEY UQ_Students_Email (Email),
    CONSTRAINT FK_Students_Departments FOREIGN KEY (DepartmentId) REFERENCES Departments (DepartmentId)
);

INSERT IGNORE INTO Departments (DepartmentName) VALUES
    ('Computer Science'), ('Business'), ('Engineering'), ('Arts and Humanities');

DROP PROCEDURE IF EXISTS Department_List;
DROP PROCEDURE IF EXISTS Student_Search;
DROP PROCEDURE IF EXISTS Student_Add;
DROP PROCEDURE IF EXISTS Student_Update;
DROP PROCEDURE IF EXISTS Student_Delete;

DELIMITER //
CREATE PROCEDURE Department_List()
BEGIN
    SELECT DepartmentId, DepartmentName FROM Departments ORDER BY DepartmentName;
END//

CREATE PROCEDURE Student_Search(IN p_Search VARCHAR(120))
BEGIN
    SELECT s.StudentId, s.FirstName, s.LastName, s.Email, s.Phone,
           s.DateOfBirth, s.DepartmentId, d.DepartmentName, s.EnrollmentDate
    FROM Students s JOIN Departments d ON d.DepartmentId = s.DepartmentId
    WHERE p_Search = '' OR s.FirstName LIKE CONCAT('%', p_Search, '%')
       OR s.LastName LIKE CONCAT('%', p_Search, '%')
       OR s.Email LIKE CONCAT('%', p_Search, '%')
       OR d.DepartmentName LIKE CONCAT('%', p_Search, '%')
    ORDER BY s.LastName, s.FirstName;
END//

CREATE PROCEDURE Student_Add(
    IN p_FirstName VARCHAR(60), IN p_LastName VARCHAR(60), IN p_Email VARCHAR(150),
    IN p_Phone VARCHAR(30), IN p_DateOfBirth DATE, IN p_DepartmentId INT, IN p_EnrollmentDate DATE)
BEGIN
    INSERT INTO Students (FirstName, LastName, Email, Phone, DateOfBirth, DepartmentId, EnrollmentDate)
    VALUES (p_FirstName, p_LastName, p_Email, NULLIF(p_Phone, ''), p_DateOfBirth, p_DepartmentId, p_EnrollmentDate);
END//

CREATE PROCEDURE Student_Update(
    IN p_StudentId INT, IN p_FirstName VARCHAR(60), IN p_LastName VARCHAR(60), IN p_Email VARCHAR(150),
    IN p_Phone VARCHAR(30), IN p_DateOfBirth DATE, IN p_DepartmentId INT, IN p_EnrollmentDate DATE)
BEGIN
    UPDATE Students SET FirstName=p_FirstName, LastName=p_LastName, Email=p_Email,
        Phone=NULLIF(p_Phone, ''), DateOfBirth=p_DateOfBirth,
        DepartmentId=p_DepartmentId, EnrollmentDate=p_EnrollmentDate
    WHERE StudentId=p_StudentId;
END//

CREATE PROCEDURE Student_Delete(IN p_StudentId INT)
BEGIN
    DELETE FROM Students WHERE StudentId=p_StudentId;
END//
DELIMITER ;
