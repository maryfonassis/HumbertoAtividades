using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Infra.Repositories
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly string _connectionString;

        public TeacherRepository(string connectionString) 
        {
            _connectionString = connectionString;
        }


        public async Task<List<Teacher>> GetAllAsync()
        {
            var list = new List<Teacher>();
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            using var cmd = new SqlCommand(
                "SELECT Id, Name, Email, UrlLattes, DataAdmissao FROM dbo.Teacher", conn);
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                list.Add(Map(reader));

            return list;
        }

        public async Task<Teacher?> GetByIdAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            using var cmd = new SqlCommand(
                "SELECT Id, Name, Email, UrlLattes, DataAdmissao FROM dbo.Teacher WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = await cmd.ExecuteReaderAsync();
            return await reader.ReadAsync() ? Map(reader) : null;
        }

        public async Task<Teacher> AddAsync(Teacher t)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            using var cmd = new SqlCommand(@"
            INSERT INTO dbo.Teacher (Name, Email, UrlLattes, DataAdmissao)
            OUTPUT INSERTED.Id
            VALUES (@Name, @Email, @UrlLattes, @DataAdmissao)", conn);
            cmd.Parameters.AddWithValue("@Name", t.Name);
            cmd.Parameters.AddWithValue("@Email", t.Email);
            cmd.Parameters.AddWithValue("@UrlLattes", (object?)t.UrlLattes ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DataAdmissao", t.DataAdmissao);

            t.Id = (int)(await cmd.ExecuteScalarAsync())!;
            return t;
        }

        public async Task<bool> UpdateAsync(Teacher t)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            using var cmd = new SqlCommand(@"
            UPDATE dbo.Teacher
               SET Name = @Name, Email = @Email,
                   UrlLattes = @UrlLattes, DataAdmissao = @DataAdmissao
             WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", t.Id);
            cmd.Parameters.AddWithValue("@Name", t.Name);
            cmd.Parameters.AddWithValue("@Email", t.Email);
            cmd.Parameters.AddWithValue("@UrlLattes", (object?)t.UrlLattes ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DataAdmissao", t.DataAdmissao);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            using var cmd = new SqlCommand("DELETE FROM dbo.Teacher WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        private static Teacher Map(SqlDataReader r) => new()
        {
            Id = r.GetInt32(0),
            Name = r.GetString(1),
            Email = r.GetString(2),
            UrlLattes = r.IsDBNull(3) ? string.Empty : r.GetString(3),
            DataAdmissao = r.GetDateTime(4)
        };

    }

}
