#nullable disable
using System;
using System.Collections.Generic;
using System.IO;
using MySqlConnector;

namespace ComputerRepairManagementSystem
{
    public class RepairTicket
    {
        public string TicketNumber { get; set; }
        public string CustomerName { get; set; }
        public string DeviceModel { get; set; }
        public string Status { get; set; }
        public decimal EstimatedCost { get; set; }
    }

    /// <summary>MySQL data access for the repair system.</summary>
    public class Database
    {
        // Override with the CRMS_DB environment variable, e.g.
        // Server=localhost;Port=3307;User ID=root;Password=secret;
        // (the database name is added automatically)
        private const string DefaultServerConnection = "Server=localhost;Port=3307;User ID=root;Password=;";

        private readonly string _serverConnection;
        private readonly string _connection;

        public Database()
        {
            string baseConn = Environment.GetEnvironmentVariable("CRMS_DB");
            if (string.IsNullOrWhiteSpace(baseConn))
            {
                baseConn = DefaultServerConnection;
            }

            var builder = new MySqlConnectionStringBuilder(baseConn);
            builder.Database = "";
            builder.AllowUserVariables = true;
            _serverConnection = builder.ConnectionString;

            builder.Database = "crms";
            _connection = builder.ConnectionString;
        }

        /// <summary>Creates the database, tables and seed data by running schema.sql.</summary>
        public void Initialize()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "schema.sql");
            string sql = File.ReadAllText(path);

            using (var conn = new MySqlConnection(_serverConnection))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool TechnicianExists(string techId)
        {
            using (var conn = new MySqlConnection(_connection))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM technicians WHERE tech_id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", techId);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        /// <summary>Returns the ticket, or null if the number does not exist.</summary>
        public RepairTicket GetTicket(string ticketNumber)
        {
            const string sql =
                "SELECT t.ticket_number, c.full_name, t.device_model, t.status, t.estimated_cost " +
                "FROM repair_tickets t JOIN customers c ON c.customer_id = t.customer_id " +
                "WHERE t.ticket_number = @num";

            using (var conn = new MySqlConnection(_connection))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@num", ticketNumber);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            return null;
                        }

                        return new RepairTicket
                        {
                            TicketNumber = reader.GetString(0),
                            CustomerName = reader.GetString(1),
                            DeviceModel = reader.GetString(2),
                            Status = reader.GetString(3),
                            EstimatedCost = reader.GetDecimal(4)
                        };
                    }
                }
            }
        }

        public List<RepairTicket> GetAllTickets()
        {
            const string sql =
                "SELECT t.ticket_number, c.full_name, t.device_model, t.status, t.estimated_cost " +
                "FROM repair_tickets t JOIN customers c ON c.customer_id = t.customer_id " +
                "ORDER BY t.created_at DESC, t.ticket_number";

            var list = new List<RepairTicket>();
            using (var conn = new MySqlConnection(_connection))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new RepairTicket
                        {
                            TicketNumber = reader.GetString(0),
                            CustomerName = reader.GetString(1),
                            DeviceModel = reader.GetString(2),
                            Status = reader.GetString(3),
                            EstimatedCost = reader.GetDecimal(4)
                        });
                    }
                }
            }
            return list;
        }

        public bool UpdateStatus(string ticketNumber, string newStatus, string techId)
        {
            const string sql =
                "UPDATE repair_tickets SET status = @status, updated_by = @tech WHERE ticket_number = @num";

            using (var conn = new MySqlConnection(_connection))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@status", newStatus);
                    cmd.Parameters.AddWithValue("@tech", techId);
                    cmd.Parameters.AddWithValue("@num", ticketNumber);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
