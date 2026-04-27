-- Sample Train Data for Testing

-- Insert a train from Mumbai to Pune
INSERT INTO Trainss (TrainName, Source, Destination, DepartureTime, ArrivalTime, RunningDays, BaseFarePerKm)
VALUES ('Deccan Express', 'Mumbai', 'Pune', '06:00:00', '09:30:00', 'Daily', 2.5);

DECLARE @TrainId1 INT = SCOPE_IDENTITY();

-- Add routes for Mumbai to Pune train
INSERT INTO Routes (TrainId, StationName, ArrivalTime, DepartureTime, StopOrder)
VALUES 
(@TrainId1, 'Mumbai', '00:00:00', '06:00:00', 1),
(@TrainId1, 'Lonavala', '07:30:00', '07:35:00', 2),
(@TrainId1, 'Pune', '09:30:00', '00:00:00', 3);

-- Add coaches for Mumbai to Pune train
INSERT INTO Coaches (TrainId, CoachType, SeatCount, PriceMultiplier)
VALUES 
(@TrainId1, 'AC', 50, 2.5),
(@TrainId1, '2A', 60, 2.0),
(@TrainId1, '3A', 70, 1.5),
(@TrainId1, 'Sleeper', 80, 1.0),
(@TrainId1, 'General', 100, 0.5);

-- Insert another train from Mumbai to Delhi
INSERT INTO Trainss (TrainName, Source, Destination, DepartureTime, ArrivalTime, RunningDays, BaseFarePerKm)
VALUES ('Rajdhani Express', 'Mumbai', 'Delhi', '16:00:00', '08:30:00', 'Daily', 3.0);

DECLARE @TrainId2 INT = SCOPE_IDENTITY();

-- Add routes for Mumbai to Delhi train
INSERT INTO Routes (TrainId, StationName, ArrivalTime, DepartureTime, StopOrder)
VALUES 
(@TrainId2, 'Mumbai', '00:00:00', '16:00:00', 1),
(@TrainId2, 'Surat', '20:00:00', '20:10:00', 2),
(@TrainId2, 'Vadodara', '22:00:00', '22:10:00', 3),
(@TrainId2, 'Ahmedabad', '00:30:00', '00:40:00', 4),
(@TrainId2, 'Jaipur', '05:00:00', '05:15:00', 5),
(@TrainId2, 'Delhi', '08:30:00', '00:00:00', 6);

-- Add coaches for Mumbai to Delhi train
INSERT INTO Coaches (TrainId, CoachType, SeatCount, PriceMultiplier)
VALUES 
(@TrainId2, 'AC', 60, 3.0),
(@TrainId2, '2A', 70, 2.5),
(@TrainId2, '3A', 80, 2.0);

-- Insert train from Delhi to Mumbai
INSERT INTO Trainss (TrainName, Source, Destination, DepartureTime, ArrivalTime, RunningDays, BaseFarePerKm)
VALUES ('August Kranti Rajdhani', 'Delhi', 'Mumbai', '17:00:00', '09:30:00', 'Daily', 3.0);

DECLARE @TrainId3 INT = SCOPE_IDENTITY();

-- Add routes
INSERT INTO Routes (TrainId, StationName, ArrivalTime, DepartureTime, StopOrder)
VALUES 
(@TrainId3, 'Delhi', '00:00:00', '17:00:00', 1),
(@TrainId3, 'Jaipur', '21:00:00', '21:15:00', 2),
(@TrainId3, 'Ahmedabad', '02:30:00', '02:45:00', 3),
(@TrainId3, 'Vadodara', '04:30:00', '04:40:00', 4),
(@TrainId3, 'Surat', '06:30:00', '06:40:00', 5),
(@TrainId3, 'Mumbai', '09:30:00', '00:00:00', 6);

-- Add coaches
INSERT INTO Coaches (TrainId, CoachType, SeatCount, PriceMultiplier)
VALUES 
(@TrainId3, 'AC', 60, 3.0),
(@TrainId3, '2A', 70, 2.5),
(@TrainId3, '3A', 80, 2.0),
(@TrainId3, 'Sleeper', 90, 1.5);

PRINT 'Sample train data inserted successfully!';
