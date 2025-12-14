
-- Users Table
SET IDENTITY_INSERT Users ON;
INSERT INTO Users (Id, Name, Email, PasswordHash, Role, Status, CreatedAt) VALUES
(1, 'John Doe', 'john.doe@example.com', 'RzKH+CmNunFjqJeQiVj3wOrnM+JdLgJ5kuou3JvtL6g=', 'resident', 'Active', '2023-01-01 10:00:00'),
(2, 'Jane Smith', 'jane.smith@example.com', 'RzKH+CmNunFjqJeQiVj3wOrnM+JdLgJ5kuou3JvtL6g=', 'resident', 'Active', '2023-01-02 11:00:00'),
(3, 'Mike Johnson', 'mike.johnson@example.com', 'RzKH+CmNunFjqJeQiVj3wOrnM+JdLgJ5kuou3JvtL6g=', 'staff', 'PendingApproval', '2023-01-03 12:00:00'),
(4, 'Emily Davis', 'emily.davis@example.com', 'RzKH+CmNunFjqJeQiVj3wOrnM+JdLgJ5kuou3JvtL6g=', 'staff', 'Active', '2023-01-04 13:00:00'),
(5, 'Sai Rithvik', 'admin@example.com', 'RzKH+CmNunFjqJeQiVj3wOrnM+JdLgJ5kuou3JvtL6g=', 'admin', 'Active', '2023-01-05 14:00:00');
SET IDENTITY_INSERT Users OFF;


-- Categories Table
SET IDENTITY_INSERT Categories ON;
INSERT INTO Categories (Id, Name, CreatedAt) VALUES
(1, 'Plumbing', '2023-01-01 10:00:00'),
(2, 'Electrical', '2023-01-02 11:00:00'),
(3, 'HVAC', '2023-01-03 12:00:00');
SET IDENTITY_INSERT Categories OFF;

SET IDENTITY_INSERT Categories ON;

INSERT INTO Categories (Id, Name, CreatedAt) VALUES
(4, 'Carpentry', GETDATE()),
(5, 'Painting', GETDATE()),
(6, 'Roofing', GETDATE()),
(7, 'Flooring', GETDATE()),
(8, 'Landscaping', GETDATE()),
(9, 'Pest Control', GETDATE()),
(10, 'Fire Safety', GETDATE()),
(11, 'Security Systems', GETDATE()),
(12, 'Elevator Maintenance', GETDATE()),
(13, 'Lighting', GETDATE()),
(14, 'Window and Door Maintenance', GETDATE()),
(15, 'Appliance Repair', GETDATE());

SET IDENTITY_INSERT Categories OFF;



-- MaintenanceRequests Table
SET IDENTITY_INSERT MaintenanceRequests ON;
INSERT INTO MaintenanceRequests (Id, ResidentId, CategoryId, Title, Description, ApartmentNumber, Status, CreatedAt, UpdatedAt, AssignedTo) VALUES
(1, 1, 1, 'Leaky Faucet', 'The faucet in the kitchen is leaking.', 'A-101', 'Pending', '2023-01-01 10:00:00', '2023-01-01 10:00:00', 4),
(2, 2, 2, 'Power Outage', 'There is no power in the living room.', 'B-202', 'InProgress', '2023-01-02 11:00:00', '2023-01-03 12:00:00', 4),
(3, 1, 3, 'AC Not Working', 'The air conditioning is not working.', 'A-101', 'Completed', '2023-01-03 12:00:00', '2023-01-04 13:00:00', 4),
(4, 2, 1, 'Clogged Drain', 'The drain in the bathroom is clogged.', 'B-202', 'Completed', '2023-01-04 13:00:00', '2023-01-05 14:00:00', 4);
SET IDENTITY_INSERT MaintenanceRequests OFF;


-- WorkNotes Table
SET IDENTITY_INSERT WorkNotes ON;
INSERT INTO WorkNotes (Id, RequestId, StaffId, Note, CreatedAt) VALUES
(1, 2, 4, 'Checked the circuit breaker and found a tripped switch.', '2023-01-03 12:00:00'),
(2, 3, 4, 'Replaced the faulty AC unit.', '2023-01-04 13:00:00');
SET IDENTITY_INSERT WorkNotes OFF;


-- Feedback Table
SET IDENTITY_INSERT Feedbacks ON;
INSERT INTO Feedbacks (Id, RequestId, ResidentId, Rating, Comment, CreatedAt) VALUES
(1, 3, 1, 5, 'Great service! The AC is working perfectly now.', '2023-01-05 14:00:00');
SET IDENTITY_INSERT Feedbacks OFF;

