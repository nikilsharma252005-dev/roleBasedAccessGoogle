CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    IsAdmin BIT NOT NULL DEFAULT 0
);

CREATE TABLE Dashboards (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    DashboardName NVARCHAR(100) NOT NULL,
    DashboardUrl NVARCHAR(MAX) NOT NULL
);

CREATE TABLE UserDashboardPermissions (
    UserId INT NOT NULL,
    DashboardId INT NOT NULL,
    PRIMARY KEY (UserId, DashboardId),
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    FOREIGN KEY (DashboardId) REFERENCES Dashboards(Id) ON DELETE CASCADE
);

CREATE INDEX IX_UserDashboardPermissions_UserId
ON UserDashboardPermissions(UserId);

CREATE INDEX IX_UserDashboardPermissions_DashboardId
ON UserDashboardPermissions(DashboardId);
