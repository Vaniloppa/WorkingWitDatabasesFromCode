using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;
using System.IO.Packaging;
using static WorkingWitDatabasesFromCode.Models;


namespace WorkingWitDatabasesFromCode
{
    internal class Program
    {
        private static string connectionString;
        static void Main(string[] args)
        {
            connectionString = ConfigurationManager.ConnectionStrings["MyDatabase"].ConnectionString;
            string provider = ConfigurationManager.AppSettings["DataProvider"];
            if (provider == "ADO")
            {
                Console.WriteLine($"Текущая технология: {provider}");
                GetNPCsBySeason_ADO("Summer");
                CreateFarmer_ADO();
            }
            else
            {
                Console.WriteLine($"Текущая технология: {provider}");
                GetNPCsBySeason_EF("Summer");
            }
            Console.ReadKey();
        }

        static void CreateFarmer_ADO()
        {
            Guid farmerId = Guid.NewGuid();
            string name = "Valera";
            string gender = "Male";
            string favoritAnimal = "Cat";
            string farmType = "Beach";
            int gold = 1000;

            string sql = "INSERT INTO Farmers (farmerId, name, gender, favoritAnimal, farmType, gold) VALUES (@farmerId, @name, @gender, @favoritAnimal, @farmType, @gold)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@farmerId", farmerId);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@gender", gender);
                    cmd.Parameters.AddWithValue("@favoritAnimal", favoritAnimal);
                    cmd.Parameters.AddWithValue("@farmType", farmType);
                    cmd.Parameters.AddWithValue("@gold", gold);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        static void GetNPCsBySeason_ADO(string season)
        {
            string sql = @"
            SELECT name, birthdayDay, birthdaySeason
            FROM NPC 
            WHERE birthdaySeason = @season
            ORDER BY birthdayDay";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    connection.Open();
                    cmd.Parameters.AddWithValue("@season", season);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                        Console.WriteLine($"===NPC с днем рождения {season} ===\n");
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string name = reader.GetString(reader.GetOrdinal("name"));
                            int day = reader.GetInt32(reader.GetOrdinal("birthdayDay"));
                            Console.WriteLine($"{name} - {day}");
                        }
                    }
                }
            }
        }
        static void CreateFarmer_EF()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var newFarmer = new Farmer
                    {
                        farmerId = Guid.NewGuid(),
                        name = "EF_Farmer",
                        gender = "Male",
                        favoritAnimal = "Cat",
                        farmType = "Mixed",
                        gold = 500
                    };

                    context.Farmers.Add(newFarmer);
                    context.SaveChanges(); 

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка EF: {ex.Message}");
            }
        }
        static void GetNPCsBySeason_EF(string season)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var npcs = context.NPCs
                        .Where(n => n.birthdaySeason == season)
                        .OrderBy(n => n.birthdayDay)
                        .ToList();

                    Console.WriteLine($"=== NPC с днем рождения {season} (EF) ===\n");

                    foreach (var npc in npcs)
                    {
                        Console.WriteLine($"{npc.name} - {npc.birthdayDay}");
                    }
                }
            }
            catch (Exception ex)
    {
        Console.WriteLine($"Ошибка EF: {ex.Message}");
    }
        }
        static void UpdateFarmer_ADO()
        {
            string sql = "UPDATE Farmers SET gold = @gold WHERE name = @name";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@gold", 2000);
                cmd.Parameters.AddWithValue("@name", "Valera");
                connection.Open();
                cmd.ExecuteNonQuery();
                Console.WriteLine("Золото обновлено (ADO)");
            }
        }
        static void DeleteFarmer_ADO()
        {
            string sql = "DELETE FROM Farmers WHERE name = @name";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@name", "Valera");
                connection.Open();
                cmd.ExecuteNonQuery();
                Console.WriteLine("Фермер удален (ADO)");
            }
        }
    }

}
