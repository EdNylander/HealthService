Step 1: Database Design
CREATE TABLE UrlMonitorTarget (
    Id INT IDENTITY PRIMARY KEY,
    Name VARCHAR(100) NULL,
    Url VARCHAR(500) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    IntervalMinutes INT NOT NULL DEFAULT 5,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE UrlMonitorResult (
    Id INT IDENTITY PRIMARY KEY,
    UrlMonitorTargetId INT NOT NULL,
    HttpStatusCode INT NULL,
    ResponseTimeMs INT NULL,
    IsHealthy BIT NOT NULL,
    ErrorMessage VARCHAR(1000) NULL,
    CheckedDate DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_UrlMonitorResult_Target
        FOREIGN KEY (UrlMonitorTargetId)
        REFERENCES UrlMonitorTarget(Id)
);

INSERT INTO UrlMonitorTarget (Name, Url, IsActive, IntervalMinutes)
VALUES 
('Google', 'https://www.google.com', 1, 5),
('Microsoft', 'https://www.microsoft.com', 1, 5),
('Bad URL', 'https://bad-test-url-1234.com', 1, 5);

Step 2: Entity Models

Step 3: DbContext

Step 4: Service Layer

        Get URLs
        Call URL
        Measure response time
        Determine health
        Save results

Step 5: Dependency Injection
        builder.Services.AddScoped<UrlMonitorService>(); Auomatically Create servies 

Step 6: Controller

        UrlMonitorController

Step 7: 
       A web UI that lets users see healthy and unhealthy URLs.
       History View:



        Database → stores data
        DbContext → data access
        Service → business logic
        Controller → request handling
        Views → presentation
        Browser → user interaction