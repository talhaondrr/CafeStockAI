using CafeStockAI.Infrastructure;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

internal static class SqlServerChecks
{
    public static int Run(string folder)
    {
        Directory.CreateDirectory(folder);
        try
        {
            string connection = Environment.GetEnvironmentVariable("CAFESTOCK_SQL_CONNECTION")
                ?? throw new InvalidOperationException("CAFESTOCK_SQL_CONNECTION ortam değişkenini yerel SQL Server için ayarlayın.");
            var builder = new SqlConnectionStringBuilder(connection);
            string server = builder.DataSource;
            string host = server.Split('\\')[0].Trim();
            if (!builder.IntegratedSecurity)
                throw new InvalidOperationException("SQL testi Windows kimlik doğrulaması gerektirir (Integrated Security=True).");
            if (!(host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
                || host is "." or "(local)" || host.Equals(Environment.MachineName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("SQL testi yalnız yerel sunucu adreslerini kabul eder.");

            builder.InitialCatalog = "master";
            builder.ConnectTimeout = 5;
            using var master = new SqlConnection(builder.ConnectionString);
            master.Open();
            // Hedef, bağlantıdaki mevcut veritabanı değildir; her koşuda yeni bir test DB'si oluşturulur.
            string database = "CafeStockAI_Test_" + Guid.NewGuid().ToString("N");
            using (var exists = new SqlCommand("SELECT DB_ID(@name)", master))
            {
                exists.Parameters.AddWithValue("@name", database);
                if (exists.ExecuteScalar() is not DBNull)
                    throw new InvalidOperationException("Test veritabanı zaten var; hiçbir değişiklik yapılmadı.");
            }
            builder.InitialCatalog = database;
            CafeStockDbContext Factory() => new(new DbContextOptionsBuilder<CafeStockDbContext>()
                .UseSqlServer(builder.ConnectionString).Options);
            File.WriteAllText(Path.Combine(folder, "test-database.txt"), database);
            using (var create = new SqlCommand("CREATE DATABASE [" + database + "]", master))
                create.ExecuteNonQuery();
            using (var legacy = new SqlConnection(builder.ConnectionString))
            {
                legacy.Open();
                using var createLegacy = new SqlCommand("CREATE TABLE dbo.CafeStockTestLegacy (Id int NOT NULL PRIMARY KEY, Marker int NOT NULL); INSERT dbo.CafeStockTestLegacy VALUES (1, 7319);", legacy);
                createLegacy.ExecuteNonQuery();
            }
            using (var setup = Factory())
                setup.Database.Migrate();
            PersistenceChecks.RunChecks(folder, Factory, "SQL Server üzerinde ayrı test veritabanı kullanıldı.");
            using (var check = new SqlConnection(builder.ConnectionString))
            {
                check.Open();
                using var marker = new SqlCommand("SELECT Marker FROM dbo.CafeStockTestLegacy WHERE Id = 1", check);
                if (!Equals(marker.ExecuteScalar(), 7319))
                    throw new InvalidDataException("dbo test kaydı aktarım/geri yükleme sırasında değişti.");
            }
            File.AppendAllText(Path.Combine(folder, "result.txt"), "dbo test tablosu ve kaydı korundu.\n");
            Console.WriteLine("SQL Server aktarım, yedek/geri yükleme ve dbo koruma kontrolleri geçti. Test veritabanı inceleme için bırakıldı.");
            return 0;
        }
        catch (SqlException error)
        {
            string message = "SQL Server testi tamamlanamadı. SQL hata kodları: "
                + string.Join(", ", error.Errors.Cast<SqlError>().Select(e => e.Number).Distinct())
                + ". Bağlantı veya sunucu erişimini kontrol edin; bağlantı bilgisi rapora yazılmadı.";
            File.WriteAllText(Path.Combine(folder, "result.txt"), message);
            Console.Error.WriteLine(message);
            return 1;
        }
        catch (Exception error)
        {
            string message = error is InvalidOperationException or InvalidDataException ? error.Message : error.GetType().Name;
            File.WriteAllText(Path.Combine(folder, "result.txt"), "SQL Server testi tamamlanamadı: " + message);
            Console.Error.WriteLine("SQL Server testi tamamlanamadı: " + message);
            return 1;
        }
    }
}
