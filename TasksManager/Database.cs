using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace TasksManager
{
    public class Database
    {
        public string DbFile { get; private set; }       // путь к файлу базы
        private string connectionString;

        public Database(string dbFile)
        {
            DbFile = dbFile;
            connectionString = $"Data Source={DbFile};Version=3;";
        }

        public void CreateDatabase()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string sql = @"CREATE TABLE IF NOT EXISTS Notes (
                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                Title TEXT,
                                Description TEXT,
                                CreatedAt TEXT,
                                DueDate TEXT,
                                Status TEXT,
                                Priority INTEGER
                               )";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Note> LoadNotes()
        {
            List<Note> notes = new List<Note>();
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string sql = "SELECT * FROM Notes";
                using (var command = new SQLiteCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        notes.Add(new Note
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Title = reader["Title"].ToString(),
                            Description = reader["Description"].ToString(),
                            CreatedAt = reader["CreatedAt"].ToString(),
                            DueDate = reader["DueDate"].ToString(),
                            Status = reader["Status"].ToString(),
                            Priority = Convert.ToInt32(reader["Priority"])
                        });
                    }
                }
            }
            return notes;
        }

        public void AddNote(Note note)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string sql = @"INSERT INTO Notes (Title, Description, CreatedAt, DueDate, Status, Priority)
                               VALUES (@Title, @Description, @CreatedAt, @DueDate, @Status, @Priority)";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Title", note.Title);
                    command.Parameters.AddWithValue("@Description", note.Description);
                    command.Parameters.AddWithValue("@CreatedAt", note.CreatedAt);
                    command.Parameters.AddWithValue("@DueDate", note.DueDate);
                    command.Parameters.AddWithValue("@Status", note.Status);
                    command.Parameters.AddWithValue("@Priority", note.Priority);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateNote(Note note)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string sql = @"UPDATE Notes SET 
                                Title = @Title, 
                                Description = @Description,
                                DueDate = @DueDate,
                                Status = @Status,
                                Priority = @Priority
                               WHERE Id = @Id";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Title", note.Title);
                    command.Parameters.AddWithValue("@Description", note.Description);
                    command.Parameters.AddWithValue("@DueDate", note.DueDate);
                    command.Parameters.AddWithValue("@Status", note.Status);
                    command.Parameters.AddWithValue("@Priority", note.Priority);
                    command.Parameters.AddWithValue("@Id", note.Id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteNote(int id)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string sql = "DELETE FROM Notes WHERE Id = @Id";
                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
