
INSERT INTO [MaintenanceRequestDB].[dbo].[Users] 
    ([Name], [Email], [PasswordHash], [Role], [Status], [CreatedAt])
VALUES 
    ('John Doe', 'johndoe@example.com', 'UXzEPzDuzfmvokFHGzvAYdWUcqyoBKk0CNp5gaPKefI=', 'admin', 'active', GETDATE());
