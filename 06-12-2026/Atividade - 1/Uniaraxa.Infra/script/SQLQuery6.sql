CREATE DATABASE kauanny_049884
GO

USE kauanny_049884


CREATE TABLE dbo.Student (
    Id     int           IDENTITY(1,1)  NOT NULL,
    Name   nvarchar(150)                NOT NULL,
    Email  nvarchar(150)                NOT NULL,
    CONSTRAINT PK_Student       PRIMARY KEY (Id),
    CONSTRAINT UQ_Student_Email UNIQUE (Email)
);
GO

select * from dbo.Student

insert into dbo.student 
(name,email)
values('humberto2', 'h2@gmail.com.br') 

CREATE TABLE dbo.Teacher (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Name         VARCHAR(150) NOT NULL,
    Email        VARCHAR(150) NOT NULL,
    UrlLattes    VARCHAR(300) NULL,
    DataAdmissao DATE         NOT NULL
); 
GO 

select * from dbo.Teacher 

insert into dbo.teacher 
(name,email)
values('humberto2', 'h2@gmail.com.br')