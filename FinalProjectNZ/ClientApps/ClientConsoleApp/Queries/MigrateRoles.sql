--SET XACT_ABORT ON;

--BEGIN TRY

--    BEGIN TRANSACTION;

--    CREATE TABLE dbo.TrainerTbl
--    (
--        Id INT PRIMARY KEY,

--        FOREIGN KEY (Id)
--            REFERENCES dbo.PersonTbl(Id)
--    );

--    CREATE TABLE dbo.TraineeTbl
--    (
--        Id INT PRIMARY KEY,

--        TrainerId INT NULL,

--        FOREIGN KEY (Id)
--            REFERENCES dbo.PersonTbl(Id),

--        FOREIGN KEY (TrainerId)
--            REFERENCES dbo.TrainerTbl(Id)
--    );

--    INSERT INTO dbo.TrainerTbl (Id)
--    SELECT Id
--    FROM dbo.UsersTbl
--    WHERE Role = 'Trainer';

--    INSERT INTO dbo.TraineeTbl (Id, TrainerId)
--    SELECT Id, TrainerId
--    FROM dbo.UsersTbl
--    WHERE Role = 'Trainee';

--    COMMIT TRANSACTION;

--    PRINT 'Migration completed successfully';

--END TRY
--BEGIN CATCH

--    IF @@TRANCOUNT > 0
--        ROLLBACK TRANSACTION;

--    PRINT ERROR_MESSAGE();

--END CATCH;
SELECT * FROM TrainerTbl;

SELECT * FROM TraineeTbl;

SELECT * FROM PersonTbl;