CREATE TABLE [dbo].[TP_RestaurantLocation] (
    [RestaurantID] INT NOT NULL,
    [Latitude] DECIMAL(9,6) NOT NULL,
    [Longitude] DECIMAL(9,6) NOT NULL,
    [FormattedAddress] VARCHAR(300) NULL,
    [DateFound] DATETIME NOT NULL CONSTRAINT [TP_DF_RestaurantLocation_DateFound] DEFAULT (getdate()),
    CONSTRAINT [TP_PK_RestaurantLocation] PRIMARY KEY CLUSTERED ([RestaurantID])
);
GO

CREATE PROCEDURE TP_SaveRestaurantLocation
    @RestaurantID int,
    @Latitude decimal(9,6),
    @Longitude decimal(9,6),
    @FormattedAddress varchar(300)
AS
    IF EXISTS (SELECT 1 FROM TP_RestaurantLocation WHERE RestaurantID = @RestaurantID)
        UPDATE TP_RestaurantLocation
        SET Latitude = @Latitude, Longitude = @Longitude, FormattedAddress = @FormattedAddress, DateFound = GETDATE()
        WHERE RestaurantID = @RestaurantID
    ELSE
        INSERT INTO TP_RestaurantLocation (RestaurantID, Latitude, Longitude, FormattedAddress, DateFound)
        VALUES (@RestaurantID, @Latitude, @Longitude, @FormattedAddress, GETDATE())
GO

CREATE PROCEDURE TP_GetRestaurantLocation
    @RestaurantID int
AS
    SELECT r.RestaurantID, r.RestaurantName, r.StreetAddress, r.City, r.State, r.ZipCode,
           l.Latitude, l.Longitude, l.FormattedAddress
    FROM TP_Restaurants r
    LEFT JOIN TP_RestaurantLocation l ON r.RestaurantID = l.RestaurantID
    WHERE r.RestaurantID = @RestaurantID
GO

CREATE PROCEDURE TP_GetAllRestaurantLocations
AS
    SELECT r.RestaurantID, r.RestaurantName, c.CuisineName, r.PriceRange,
           r.StreetAddress, r.City, r.State, r.ZipCode,
           l.Latitude, l.Longitude,
           COUNT(rv.ReviewID) AS ReviewCount,
           AVG((rv.FoodRating + rv.ServiceRating + rv.AtmosphereRating) / 3.0) AS OverallRating
    FROM TP_Restaurants r
    INNER JOIN TP_Cuisines c ON r.CuisineID = c.CuisineID
    LEFT JOIN TP_RestaurantLocation l ON r.RestaurantID = l.RestaurantID
    LEFT JOIN TP_Review rv ON r.RestaurantID = rv.RestaurantID
    GROUP BY r.RestaurantID, r.RestaurantName, c.CuisineName, r.PriceRange,
             r.StreetAddress, r.City, r.State, r.ZipCode, l.Latitude, l.Longitude
GO

+