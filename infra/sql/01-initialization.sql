create table Categories
(
    CategoryId int identity
        constraint Categories_pk
            primary key,
    Name       nvarchar(max) not null
)
go

create table Groups
(
    GroupId     int identity
        constraint Groups_pk
            primary key,
    Name        nvarchar(max) not null,
    Description nvarchar(max),
    DateCreated datetime,
    IsPublic    bit default 0,
    UserId      int           not null
)
go

create table LinkItems
(
    LinkItemId  int identity
        constraint LinkItems_pk
            primary key,
    Name        nvarchar(max) not null,
    Description nvarchar(max),
    SourceLink  nvarchar(max) not null,
    LastUpdated datetime,
    GroupId     int           not null
        constraint LinkItems_Groups_GroupId_fk
            references Groups,
    DateCreated datetime
)
go

create table Users
(
    UserId      int identity
        constraint Users_pk
            primary key,
    FullName    nvarchar(max) not null,
    Email       nvarchar(max) not null,
    Phrase      nvarchar(max) not null,
    DateCreated datetime
)
go

create table Settings
(
    SettingsId int identity
        constraint Settings_pk
            primary key,
    FromEmail  nvarchar(max) not null,
    UserId     int           not null
        constraint Settings_Users_UserId_fk
            references Users
)
go


