USE Performance;
GO

CREATE TABLE VesselPageVessels (
    VesselId INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    IMO NVARCHAR(20) NOT NULL,
    CallSign NVARCHAR(20) NOT NULL,
    MMSI NVARCHAR(20) NOT NULL
);
GO

CREATE PROCEDURE sp_VesselPage_GetAllVessels
AS
BEGIN
    SELECT * FROM VesselPageVessels;
END
GO

CREATE PROCEDURE sp_VesselPage_GetVesselById
    @VesselId INT
AS
BEGIN
    SELECT * FROM VesselPageVessels WHERE VesselId = @VesselId;
END
GO

CREATE PROCEDURE sp_VesselPage_AddVessel
    @Name NVARCHAR(100), @IMO NVARCHAR(20), @CallSign NVARCHAR(20), @MMSI NVARCHAR(20)
AS
BEGIN
    INSERT INTO VesselPageVessels (Name, IMO, CallSign, MMSI)
    VALUES (@Name, @IMO, @CallSign, @MMSI);
END
GO

CREATE PROCEDURE sp_VesselPage_UpdateVessel
    @VesselId INT, @Name NVARCHAR(100), @IMO NVARCHAR(20), @CallSign NVARCHAR(20), @MMSI NVARCHAR(20)
AS
BEGIN
    UPDATE VesselPageVessels
    SET Name = @Name, IMO = @IMO, CallSign = @CallSign, MMSI = @MMSI
    WHERE VesselId = @VesselId;
END
GO

CREATE PROCEDURE sp_VesselPage_DeleteVessel
    @VesselId INT
AS
BEGIN
    DELETE FROM VesselPageVessels WHERE VesselId = @VesselId;
END
GO

INSERT INTO VesselPageVessels (Name, IMO, CallSign, MMSI)
VALUES ('ADAM LNG', '9501186', 'V7GR3', '538005753');