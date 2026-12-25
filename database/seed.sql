IF NOT EXISTS (SELECT 1 FROM Doctors)
BEGIN
INSERT INTO Doctors (Name, Specialty) VALUES
(N'Test Doctor 1', N'Dentist'), (N'Test Doctor 2', N'Pediatrics'), (N'Test Doctor 3', N'Cardiology'), (N'Test Doctor 4', N'Dermatology');
INSERT INTO Patients (Name, Age) VALUES
(N'Youssef Elalfy', 20), (N'Test Patient 1', 34), (N'Test Patient 2', 8), (N'Test Patient 3', 57);
INSERT INTO Appointments (Date, Notes, DoctorId, PatientId) VALUES
('2026-01-10T10:00:00', N'Teeth cleaning', 1, 1),
('2026-01-10T12:30:00', N'Vaccination follow-up', 2, 3),
('2026-01-11T09:00:00', N'Heart check-up', 3, 4),
('2026-01-12T14:00:00', N'Skin allergy', 4, 2);
END
