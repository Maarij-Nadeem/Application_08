using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient; // Clean modern data provider layer
using Application_08.Models;

namespace Application_08.Services
{
    public class ToDoService
    {
        private readonly string _connectionString;

        public ToDoService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        // 1. SELECT Query - Database se saare tasks read karna
        public async Task<List<TaskItem>> GetAllTasksAsync()
        {
            var tasks = new List<TaskItem>();
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("SELECT Id, Title, IsCompleted, CreatedAt FROM ToDoTasks ORDER BY CreatedAt DESC", connection);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                tasks.Add(new TaskItem
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    IsCompleted = reader.GetBoolean(2),
                    CreatedAt = reader.GetDateTime(3)
                });
            }
            return tasks;
        }

        // 2. INSERT Query - Naya task write karna
        public async Task AddTaskAsync(string title)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("INSERT INTO ToDoTasks (Title, IsCompleted) VALUES (@Title, 0)", connection);
            command.Parameters.AddWithValue("@Title", title);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }

        // 3. UPDATE Query - Task check/uncheck status badalna
        public async Task UpdateTaskStatusAsync(int id, bool isCompleted)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("UPDATE ToDoTasks SET IsCompleted = @IsCompleted WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@IsCompleted", isCompleted);
            command.Parameters.AddWithValue("@Id", id);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }

        // 4. DELETE Query - Task ko database se urana
        public async Task DeleteTaskAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("DELETE FROM ToDoTasks WHERE Id = @Id", connection);
            command.Parameters.AddWithValue("@Id", id);

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }
    }
}