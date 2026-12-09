using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace AirTicketBooking
{
    /// <summary>
    /// SQL Server LocalDB холболт, өгөгдлийн сан/хүснэгт автоматаар үүсгэх,
    /// болон Booking-той холбоотой бүх CRUD үйлдлүүд.
    /// </summary>
    public static class Database
    {
        // SQL Server Express ашиглах бол: @"Server=.\SQLEXPRESS;..." гэж солино.
        private const string Server = @"localhost";
        private const string DbName = "AirTicketDB";

        private static readonly string MasterConn =
            "Server=" + Server + ";Database=master;Integrated Security=true;TrustServerCertificate=true;Connect Timeout=30;";

        private static readonly string ConnStr =
            "Server=" + Server + ";Database=" + DbName + ";Integrated Security=true;TrustServerCertificate=true;Connect Timeout=30;";

        public static readonly string[] Classes = { "Economy", "Business", "First Class" };

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnStr);
        }

        /// <summary>Ангилал бүрийн үнийн үржвэр.</summary>
        public static decimal GetMultiplier(string flightClass)
        {
            switch (flightClass)
            {
                case "Business": return 1.8m;
                case "First Class": return 2.5m;
                default: return 1.0m;
            }
        }

        // ---------- Өгөгдлийн сан үүсгэх ----------
        private static bool _initialized;

        public static void Initialize()
        {
            if (_initialized) return;

            using (var conn = new SqlConnection(MasterConn))
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "IF DB_ID(N'" + DbName + "') IS NULL CREATE DATABASE [" + DbName + "];", conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            string[] statements =
            {
                @"IF OBJECT_ID(N'dbo.AppUser', N'U') IS NULL
                  CREATE TABLE dbo.AppUser (
                      UserId       INT IDENTITY(1,1) PRIMARY KEY,
                      Username     NVARCHAR(30) NOT NULL UNIQUE,
                      PasswordHash NVARCHAR(200) NOT NULL,
                      CreatedAt    DATETIME NOT NULL DEFAULT GETDATE()
                  );",

                @"IF OBJECT_ID(N'dbo.Passenger', N'U') IS NULL
                  CREATE TABLE dbo.Passenger (
                      PassengerId INT IDENTITY(1,1) PRIMARY KEY,
                      FullName    NVARCHAR(100) NOT NULL,
                      Age         INT NOT NULL,
                      Gender      NVARCHAR(10) NOT NULL,
                      Phone       NVARCHAR(20) NOT NULL
                  );",

                @"IF OBJECT_ID(N'dbo.Flight', N'U') IS NULL
                  CREATE TABLE dbo.Flight (
                      FlightId        NVARCHAR(10) PRIMARY KEY,
                      AirlineName     NVARCHAR(100) NOT NULL,
                      DepartureCity   NVARCHAR(50) NOT NULL,
                      DestinationCity NVARCHAR(50) NOT NULL,
                      DepartureTime   NVARCHAR(5) NOT NULL,
                      ArrivalTime     NVARCHAR(5) NOT NULL,
                      BasePrice       DECIMAL(10,2) NOT NULL,
                      AvailableSeats  INT NOT NULL
                  );",

                @"IF OBJECT_ID(N'dbo.Booking', N'U') IS NULL
                  CREATE TABLE dbo.Booking (
                      BookingId     INT IDENTITY(1,1) PRIMARY KEY,
                      PassengerId   INT NOT NULL REFERENCES dbo.Passenger(PassengerId),
                      FlightId      NVARCHAR(10) NOT NULL REFERENCES dbo.Flight(FlightId),
                      DepartureDate DATE NOT NULL,
                      ReturnDate    DATE NULL,
                      FlightClass   NVARCHAR(20) NOT NULL,
                      TicketCount   INT NOT NULL,
                      TotalPrice    DECIMAL(10,2) NOT NULL,
                      Status        NVARCHAR(20) NOT NULL DEFAULT N'Confirmed',
                      BookingDate   DATETIME NOT NULL DEFAULT GETDATE()
                  );",

                @"IF NOT EXISTS (SELECT 1 FROM dbo.Flight)
                  INSERT INTO dbo.Flight
                      (FlightId, AirlineName, DepartureCity, DestinationCity, DepartureTime, ArrivalTime, BasePrice, AvailableSeats)
                  VALUES
                      (N'MN101', N'MIAT Mongolian Airlines', N'Ulaanbaatar', N'Seoul',       N'08:30', N'12:10', 450, 60),
                      (N'MN102', N'MIAT Mongolian Airlines', N'Seoul',       N'Ulaanbaatar', N'14:00', N'16:30', 450, 55),
                      (N'MN201', N'MIAT Mongolian Airlines', N'Ulaanbaatar', N'Tokyo',       N'10:15', N'15:40', 620, 50),
                      (N'MN202', N'MIAT Mongolian Airlines', N'Tokyo',       N'Ulaanbaatar', N'17:00', N'21:30', 620, 48),
                      (N'KE301', N'Korean Air',              N'Seoul',       N'Tokyo',       N'09:00', N'11:20', 280, 80),
                      (N'TK401', N'Turkish Airlines',        N'Ulaanbaatar', N'Istanbul',    N'02:30', N'07:45', 780, 40),
                      (N'TK402', N'Turkish Airlines',        N'Istanbul',    N'Ulaanbaatar', N'10:00', N'22:30', 780, 38),
                      (N'CA501', N'Air China',               N'Ulaanbaatar', N'Beijing',     N'11:00', N'13:10', 330, 70),
                      (N'CA502', N'Air China',               N'Beijing',     N'Ulaanbaatar', N'15:00', N'17:10', 330, 66),
                      (N'SU601', N'Aeroflot',                N'Ulaanbaatar', N'Moscow',      N'06:45', N'09:05', 540, 45),
                      (N'JL701', N'Japan Airlines',          N'Tokyo',       N'Seoul',       N'13:30', N'16:00', 260, 65),
                      (N'MN301', N'MIAT Mongolian Airlines', N'Ulaanbaatar', N'Bangkok',     N'23:00', N'05:30', 590, 42);"
            };

            using (var conn = GetConnection())
            {
                conn.Open();
                foreach (string sql in statements)
                {
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            // Анхны хэрэглэгч байхгүй бол admin / 1234-ийг үүсгэнэ
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT COUNT(1) FROM dbo.AppUser", conn))
                {
                    if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                        RegisterUser("admin", "1234");
                }
            }

            _initialized = true;
        }

        // ---------- Хэрэглэгчийн account ----------
        private const int HashIterations = 100000;

        private static string HashPassword(string password)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(salt);

            byte[] hash;
            using (var kdf = new Rfc2898DeriveBytes(password, salt, HashIterations, HashAlgorithmName.SHA256))
                hash = kdf.GetBytes(32);

            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
        }

        private static bool VerifyPassword(string password, string stored)
        {
            string[] parts = stored.Split(':');
            if (parts.Length != 2) return false;

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expected = Convert.FromBase64String(parts[1]);

            byte[] actual;
            using (var kdf = new Rfc2898DeriveBytes(password, salt, HashIterations, HashAlgorithmName.SHA256))
                actual = kdf.GetBytes(32);

            if (actual.Length != expected.Length) return false;
            int diff = 0;
            for (int i = 0; i < actual.Length; i++)
                diff |= actual[i] ^ expected[i];
            return diff == 0;
        }

        public static void RegisterUser(string username, string password)
        {
            using (var conn = GetConnection())
            {
                conn.Open();

                using (var cmd = new SqlCommand("SELECT COUNT(1) FROM dbo.AppUser WHERE Username=@u", conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                        throw new InvalidOperationException("Энэ нэр аль хэдийн бүртгэлтэй байна. Өөр нэр сонгоно уу.");
                }

                try
                {
                    using (var cmd = new SqlCommand(
                        "INSERT INTO dbo.AppUser (Username, PasswordHash) VALUES (@u, @h)", conn))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@h", HashPassword(password));
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
                {
                    throw new InvalidOperationException("Энэ нэр аль хэдийн бүртгэлтэй байна. Өөр нэр сонгоно уу.");
                }
            }
        }

        public static bool ValidateLogin(string username, string password)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT PasswordHash FROM dbo.AppUser WHERE Username=@u", conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    object o = cmd.ExecuteScalar();
                    return o != null && VerifyPassword(password, o.ToString());
                }
            }
        }

        // ---------- Ерөнхий SELECT ----------
        public static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            var dt = new DataTable();
            using (var conn = GetConnection())
            using (var da = new SqlDataAdapter(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    da.SelectCommand.Parameters.AddRange(parameters);
                da.Fill(dt);
            }
            return dt;
        }

        // ---------- CREATE: захиалга үүсгэх ----------
        public static int CreateBooking(string name, int age, string gender, string phone,
            string flightId, DateTime depDate, DateTime? retDate, string flightClass, int tickets)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        decimal basePrice;
                        int seats;

                        using (var cmd = new SqlCommand(
                            "SELECT BasePrice, AvailableSeats FROM dbo.Flight WITH (UPDLOCK, ROWLOCK) WHERE FlightId=@f",
                            conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@f", flightId);
                            using (var r = cmd.ExecuteReader())
                            {
                                if (!r.Read())
                                    throw new InvalidOperationException("Нислэг олдсонгүй.");
                                basePrice = r.GetDecimal(0);
                                seats = r.GetInt32(1);
                            }
                        }

                        if (tickets > seats)
                            throw new InvalidOperationException("Зөвхөн " + seats + " суудал үлдсэн байна.");

                        decimal total = basePrice * GetMultiplier(flightClass) * tickets;

                        // Зорчигч өмнө бүртгэгдсэн эсэхийг шалгана (нэр + утас)
                        int passengerId = 0;
                        using (var cmd = new SqlCommand(
                            "SELECT TOP 1 PassengerId FROM dbo.Passenger WHERE FullName=@n AND Phone=@p", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@n", name);
                            cmd.Parameters.AddWithValue("@p", phone);
                            object o = cmd.ExecuteScalar();
                            if (o != null) passengerId = Convert.ToInt32(o);
                        }

                        if (passengerId == 0)
                        {
                            using (var cmd = new SqlCommand(
                                "INSERT INTO dbo.Passenger (FullName, Age, Gender, Phone) VALUES (@n,@a,@g,@p); " +
                                "SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@n", name);
                                cmd.Parameters.AddWithValue("@a", age);
                                cmd.Parameters.AddWithValue("@g", gender);
                                cmd.Parameters.AddWithValue("@p", phone);
                                passengerId = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                        }
                        else
                        {
                            using (var cmd = new SqlCommand(
                                "UPDATE dbo.Passenger SET Age=@a, Gender=@g WHERE PassengerId=@id", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@a", age);
                                cmd.Parameters.AddWithValue("@g", gender);
                                cmd.Parameters.AddWithValue("@id", passengerId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        int bookingId;
                        using (var cmd = new SqlCommand(
                            "INSERT INTO dbo.Booking (PassengerId, FlightId, DepartureDate, ReturnDate, FlightClass, TicketCount, TotalPrice, Status) " +
                            "VALUES (@pid, @fid, @dep, @ret, @cls, @cnt, @total, N'Confirmed'); " +
                            "SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@pid", passengerId);
                            cmd.Parameters.AddWithValue("@fid", flightId);
                            cmd.Parameters.AddWithValue("@dep", depDate.Date);
                            cmd.Parameters.AddWithValue("@ret",
                                retDate.HasValue ? (object)retDate.Value.Date : DBNull.Value);
                            cmd.Parameters.AddWithValue("@cls", flightClass);
                            cmd.Parameters.AddWithValue("@cnt", tickets);
                            cmd.Parameters.AddWithValue("@total", total);
                            bookingId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        using (var cmd = new SqlCommand(
                            "UPDATE dbo.Flight SET AvailableSeats = AvailableSeats - @cnt WHERE FlightId=@fid", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@cnt", tickets);
                            cmd.Parameters.AddWithValue("@fid", flightId);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                        return bookingId;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // ---------- UPDATE: захиалга цуцлах ----------
        public static void CancelBooking(int bookingId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        string status, flightId;
                        int count, passengerId;
                        ReadBooking(conn, tx, bookingId, out status, out flightId, out count, out passengerId);

                        if (status != "Confirmed")
                            throw new InvalidOperationException("Энэ захиалга аль хэдийн цуцлагдсан байна.");

                        using (var cmd = new SqlCommand(
                            "UPDATE dbo.Booking SET Status=N'Cancelled' WHERE BookingId=@id", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", bookingId);
                            cmd.ExecuteNonQuery();
                        }

                        RestoreSeats(conn, tx, flightId, count);
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // ---------- DELETE: захиалга устгах ----------
        public static void DeleteBooking(int bookingId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        string status, flightId;
                        int count, passengerId;
                        ReadBooking(conn, tx, bookingId, out status, out flightId, out count, out passengerId);

                        // Идэвхтэй захиалгыг устгавал суудлыг буцааж нэмнэ
                        if (status == "Confirmed")
                            RestoreSeats(conn, tx, flightId, count);

                        using (var cmd = new SqlCommand("DELETE FROM dbo.Booking WHERE BookingId=@id", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", bookingId);
                            cmd.ExecuteNonQuery();
                        }

                        // Өөр захиалгагүй болсон зорчигчийг цэвэрлэнэ
                        using (var cmd = new SqlCommand(
                            "DELETE FROM dbo.Passenger WHERE PassengerId=@pid " +
                            "AND NOT EXISTS (SELECT 1 FROM dbo.Booking WHERE PassengerId=@pid)", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@pid", passengerId);
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        private static void ReadBooking(SqlConnection conn, SqlTransaction tx, int bookingId,
            out string status, out string flightId, out int count, out int passengerId)
        {
            using (var cmd = new SqlCommand(
                "SELECT Status, FlightId, TicketCount, PassengerId FROM dbo.Booking WHERE BookingId=@id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", bookingId);
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read())
                        throw new InvalidOperationException("Захиалга олдсонгүй.");
                    status = r.GetString(0);
                    flightId = r.GetString(1);
                    count = r.GetInt32(2);
                    passengerId = r.GetInt32(3);
                }
            }
        }

        private static void RestoreSeats(SqlConnection conn, SqlTransaction tx, string flightId, int count)
        {
            using (var cmd = new SqlCommand(
                "UPDATE dbo.Flight SET AvailableSeats = AvailableSeats + @cnt WHERE FlightId=@fid", conn, tx))
            {
                cmd.Parameters.AddWithValue("@cnt", count);
                cmd.Parameters.AddWithValue("@fid", flightId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
