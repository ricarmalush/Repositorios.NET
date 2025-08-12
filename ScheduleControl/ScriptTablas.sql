Use DBTimeControl;
go
------
----------------------------------------------------------------------------------
-- Crear la tabla Holidays--
----------------------------

CREATE TABLE Holidays (
    HolidayId INT PRIMARY KEY,
    HolidayDate DATE,
    HolidayName NVARCHAR(200)
);
----------------------------------------------------------------------------------
-- Crear la tabla AnnualLeaveBalances--
---------------------------------------

--Esta tabla registra el saldo anual de días de vacaciones disponibles empleado.
CREATE TABLE AnnualLeaveBalances (
    AnnualLeaveBalanceId INT PRIMARY KEY,
    UserId INT,
    Anyo INT,
    DaysAvailable INT
);
----------------------------------------------------------------------------------
-- Crear la tabla Vacaciones--
------------------------------

CREATE TABLE Vacation (
    VacationId INT PRIMARY KEY,
    UserId INT,
    DaysEnjoned INT,
	PendingDays INT,
	StartDate DATE,
    EndDate DATE,
	Status NVARCHAR(50) -- Pending, Approved, Rejected
);
----------------------------------------------------------------------------------

--Esta tabla crea hasta cuatro notificaciones que se pueden reprogramar cualquier mensaje
----------------------------------------------------------------------------------
-- Crear la tabla Notifications--
---------------------------------

CREATE TABLE Notifications (
    NotificationId INT PRIMARY KEY,
    UserId INT,
	Hour1 TIME,
	Hour2 TIME,
	Hour3 TIME,
	Hour4 TIME,
	Notify bit,--Condiciona si le envia o no el mensaje de notificación
    Message NVARCHAR(500),
    SendDate DATETIME
);
----------------------------------------------------------------------------------
-- Crear la tabla PushNotifications--
-------------------------------------

CREATE TABLE SendPush (
    SendPushId INT PRIMARY KEY,
	UserId INT,
    NotificationId INT FOREIGN KEY REFERENCES Notifications(NotificationId),
    Device NVARCHAR(100),
	SendDate DATETIME,
	SendMessage NVARCHAR
);
----------------------------------------------------------------------------------
-- Crear la tabla AttendanceRecords--
-------------------------------------

--Esta tabla registra la asistencia diaria de los empleados
CREATE TABLE AttendanceRecords (
    AttendanceRecordId INT PRIMARY KEY,
    UserId INT,
    Date DATE,
    ClockIn DATETIME,
    ClockOut DATETIME,
	Latitude NVARCHAR(100),
	Longitude NVARCHAR(100),
	Status NVARCHAR(100),
    Cause NVARCHAR(200),
);
----------------------------------------------------------------------------------
-- Esta tabla registra la asistencia ingresada manualmente por la empresa
CREATE TABLE ManualAttendanceRecords (
    ManualAttendanceRecordId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT,
    Date DATE,
    ClockIn DATETIME,
    ClockOut DATETIME,
    Latitude NVARCHAR(100),
    Longitude NVARCHAR(100),
    Reason NVARCHAR(200),
    EnteredBy NVARCHAR(100) DEFAULT 'Empresa', -- Indica que el fichaje fue ingresado por la empresa
);
----------------------------------------------------------------------------------
-- Crear la tabla OvertimeRecords--
-----------------------------------

--Esta tabla registra las horas extras trabajadas por los empleados.
CREATE TABLE OvertimeRecords (
    OvertimeRecordId INT PRIMARY KEY,
    UserId INT,
    Date DATE,
    Hours DECIMAL(5, 2),
    Reason NVARCHAR(500)
);
----------------------------------------------------------------------------------
-- Crear la tabla HorarioEmpresa--
----------------------------------

CREATE TABLE CompanyHour (
    CompanyHourId INT PRIMARY KEY,
    UserId INT,
    DayOfWeek TINYINT, -- 0=Sunday, 1=Monday, ..., 6=Saturday
    StartTime TIME,
    EndTime TIME,
);
----------------------------------------------------------------------------------
