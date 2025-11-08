using System;
using System.Threading.Tasks;
using MySqlConnector;

class Program
{
    static async Task Main()
    {
        var cs = Environment.GetEnvironmentVariable("MYSQL_CS");
        if (string.IsNullOrWhiteSpace(cs))
        {
            Console.WriteLine("Error: Environment variable MYSQL_CS is not set.");
            return;
        }
        await using var conn = new MySqlConnection(cs);
        await conn.OpenAsync();

        var createSql = @"
            CREATE TABLE IF NOT EXISTS `Students` (
                `StudentId` INT AUTO_INCREMENT PRIMARY KEY,
                `FirstName` VARCHAR(100) NOT NULL,
                `LastName`  VARCHAR(100) NOT NULL,
                `Email`     VARCHAR(255) UNIQUE,
                `EnrolledOn` DATE NOT NULL
            );";
        await using (var cmd = new MySqlCommand(createSql, conn))
            await cmd.ExecuteNonQueryAsync();

        var insertSql = @"
            INSERT INTO `Students` (`FirstName`,`LastName`,`Email`,`EnrolledOn`)
            VALUES (@fn,@ln,@em,@dt);";
        var rows = new (string fn,string ln,string em,DateTime dt)[] {
            ("Ada","Lovelace","ada@example.com", new DateTime(2025,9,1)),
            ("Alan","Turing","alan@example.com", new DateTime(2025,9,1)),
            ("Grace","Hopper","grace@example.com", new DateTime(2025,9,1))
        };
        foreach (var r in rows)
        {
            await using var icmd = new MySqlCommand(insertSql, conn);
            icmd.Parameters.AddWithValue("@fn", r.fn);
            icmd.Parameters.AddWithValue("@ln", r.ln);
            icmd.Parameters.AddWithValue("@em", r.em);
            icmd.Parameters.AddWithValue("@dt", r.dt);
            await icmd.ExecuteNonQueryAsync();
        }

        var selectSql = "SELECT StudentId, FirstName, LastName, Email, EnrolledOn FROM `Students` ORDER BY StudentId;";
        await using var scmd = new MySqlCommand(selectSql, conn);
        await using var reader = await scmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            Console.WriteLine($"{reader.GetInt32(0)}: {reader.GetString(1)} {reader.GetString(2)} - {reader.GetString(3)} - {reader.GetDateTime(4):yyyy-MM-dd}");
    }
}
