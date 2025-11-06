using EcommerceTEX_APIv01.Data;
using EcommerceTEX_APIv01.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;

namespace EcommerceTEX_APIv01.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            var categories = new List<Category>();
            var connection = _context.Database.GetDbConnection();

            try
            {
                if (connection.State != ConnectionState.Open)
                    await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "sp_GetAllCategories";
                    command.CommandType = CommandType.StoredProcedure;

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            categories.Add(new Category
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                Name = reader.GetString(reader.GetOrdinal("Name")),
                                Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                                                ? null
                                                : reader.GetString(reader.GetOrdinal("Description"))
                                // Los otros campos (CreatedAt, UpdatedAt, IsActive) no se retornan en el SP.
                            });
                        }
                    }
                }
            }
            finally
            {
                await connection.CloseAsync();
            }

            return categories;
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            Category? category = null;
            var connection = _context.Database.GetDbConnection();

            try
            {
                if (connection.State != ConnectionState.Open)
                    await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "sp_GetCategoryById";
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@Id", id));

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            category = new Category
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                Name = reader.GetString(reader.GetOrdinal("Name")),
                                Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                                                ? null
                                                : reader.GetString(reader.GetOrdinal("Description"))
                            };
                        }
                    }
                }
            }
            finally
            {
                await connection.CloseAsync();
            }

            return category;
        }

        public async Task CreateAsync(Category category)
        {
            // Se usará ADO.NET para ejecutar el SP y capturar el nuevo ID.
            var connection = _context.Database.GetDbConnection();

            try
            {
                if (connection.State != ConnectionState.Open)
                    await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "sp_CreateCategory";
                    command.CommandType = CommandType.StoredProcedure;

                    // Parámetros de entrada
                    var paramName = new SqlParameter("@Name", SqlDbType.NVarChar, 200)
                    {
                        Value = category.Name
                    };
                    var paramDescription = new SqlParameter("@Description", SqlDbType.NVarChar, 1000)
                    {
                        Value = category.Description ?? (object)DBNull.Value
                    };

                    command.Parameters.Add(paramName);
                    command.Parameters.Add(paramDescription);

                    // Ejecuta el SP y lee el nuevo Id retornado.
                    object result = await command.ExecuteScalarAsync();
                    if (result != null && int.TryParse(result.ToString(), out int newId))
                    {
                        category.Id = newId;
                    }
                }
            }
            finally
            {
                await connection.CloseAsync();
            }
        }

        public async Task UpdateAsync(Category category)
        {
            // Para actualizar se usa ExecuteNonQuery, ya que no se necesita leer datos de retorno.
            var connection = _context.Database.GetDbConnection();

            try
            {
                if (connection.State != ConnectionState.Open)
                    await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "sp_UpdateCategory";
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@Id", category.Id));
                    // Según el SP, el parámetro @Name es de NVARCHAR(100)
                    command.Parameters.Add(new SqlParameter("@Name", category.Name));
                    // El SP espera @Description de tipo NVARCHAR(MAX)
                    command.Parameters.Add(new SqlParameter("@Description", category.Description ?? (object)DBNull.Value));

                    await command.ExecuteNonQueryAsync();
                }
            }
            finally
            {
                await connection.CloseAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            // Para eliminar se usa ExecuteNonQuery.
            var connection = _context.Database.GetDbConnection();

            try
            {
                if (connection.State != ConnectionState.Open)
                    await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "sp_DeleteCategory";
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@Id", id));

                    await command.ExecuteNonQueryAsync();
                }
            }
            finally
            {
                await connection.CloseAsync();
            }
        }
    }
}
