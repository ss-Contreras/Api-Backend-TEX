using EcommerceTEX_APIv01.Data;
using EcommerceTEX_APIv01.DTOs;
using EcommerceTEX_APIv01.Interfaces;
using EcommerceTEX_APIv01.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using EcommerceTEX_APIv01.Models.Dtos;

namespace EcommerceTEX_APIv01.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserRepository(ApplicationDbContext context, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<IEnumerable<UserReadDTO>> GetAllUsersAsync()
        {
            var users = new List<UserReadDTO>();
            var connection = _context.Database.GetDbConnection();

            try
            {
                if (connection.State != ConnectionState.Open)
                    await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "sp_GetAllUsers";
                    command.CommandType = CommandType.StoredProcedure;

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var dto = new UserReadDTO
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                                SecondName = reader.GetString(reader.GetOrdinal("SecondName")),
                                LastName = reader.IsDBNull(reader.GetOrdinal("LastName")) ? null : reader.GetString(reader.GetOrdinal("LastName")),
                                SecondLastName = reader.IsDBNull(reader.GetOrdinal("SecondLastName")) ? null : reader.GetString(reader.GetOrdinal("SecondLastName")),
                                FullName = reader.IsDBNull(reader.GetOrdinal("FullName")) ? null : reader.GetString(reader.GetOrdinal("FullName")),
                                Email = reader.GetString(reader.GetOrdinal("Email")),
                                UserName = reader.IsDBNull(reader.GetOrdinal("UserName")) ? null : reader.GetString(reader.GetOrdinal("UserName")),
                                ProfileImageUrl = reader.IsDBNull(reader.GetOrdinal("ProfileImageUrl")) ? null : reader.GetString(reader.GetOrdinal("ProfileImageUrl")),
                                Role = (UserRole)reader.GetInt32(reader.GetOrdinal("Role")),
                                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                IsDeleted = reader.GetBoolean(reader.GetOrdinal("IsDeleted")),
                                LastLoginAt = reader.IsDBNull(reader.GetOrdinal("LastLoginAt")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("LastLoginAt")),
                                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                                UpdatedAt = (DateTime)(reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("UpdatedAt")))
                            };

                            users.Add(dto);
                        }
                    }
                }
            }
            finally
            {
                await connection.CloseAsync();
            }

            return users;
        }

        public async Task<UserReadDTO> GetUserByIdAsync(int id)
        {
            UserReadDTO user = null;
            var connection = _context.Database.GetDbConnection();

            try
            {
                if (connection.State != ConnectionState.Open)
                    await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "sp_GetUserById";
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = id });

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            user = new UserReadDTO
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                                SecondName = reader.GetString(reader.GetOrdinal("SecondName")),
                                LastName = reader.IsDBNull(reader.GetOrdinal("LastName")) ? null : reader.GetString(reader.GetOrdinal("LastName")),
                                SecondLastName = reader.IsDBNull(reader.GetOrdinal("SecondLastName")) ? null : reader.GetString(reader.GetOrdinal("SecondLastName")),
                                FullName = reader.IsDBNull(reader.GetOrdinal("FullName")) ? null : reader.GetString(reader.GetOrdinal("FullName")),
                                Email = reader.GetString(reader.GetOrdinal("Email")),
                                UserName = reader.IsDBNull(reader.GetOrdinal("UserName")) ? null : reader.GetString(reader.GetOrdinal("UserName")),
                                ProfileImageUrl = reader.IsDBNull(reader.GetOrdinal("ProfileImageUrl")) ? null : reader.GetString(reader.GetOrdinal("ProfileImageUrl")),
                                Role = (UserRole)reader.GetInt32(reader.GetOrdinal("Role")),
                                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                IsDeleted = reader.GetBoolean(reader.GetOrdinal("IsDeleted")),
                                LastLoginAt = reader.IsDBNull(reader.GetOrdinal("LastLoginAt")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("LastLoginAt")),
                                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                                UpdatedAt = (DateTime)(reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("UpdatedAt")))
                            };
                        }
                    }
                }
            }
            finally
            {
                await connection.CloseAsync();
            }

            return user;
        }

        public async Task<int> CreateUserAsync(UserCreateDTO userDto)
        {
            int newUserId = 0;
            var connection = _context.Database.GetDbConnection();

            try
            {
                if (connection.State != ConnectionState.Open)
                    await connection.OpenAsync();

                // Hashear la contraseña con IPasswordHasher<User>
                var tempUser = new User(); // solo para el hasher, no se guarda
                var hashed = _passwordHasher.HashPassword(tempUser, userDto.Password);

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "sp_CreateUser";
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 150) { Value = userDto.FirstName });
                    command.Parameters.Add(new SqlParameter("@SecondName", SqlDbType.NVarChar, 150) { Value = userDto.SecondName });
                    command.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 150) { Value = (object)userDto.LastName ?? DBNull.Value });
                    command.Parameters.Add(new SqlParameter("@SecondLastName", SqlDbType.NVarChar, 150) { Value = (object)userDto.SecondLastName ?? DBNull.Value });
                    command.Parameters.Add(new SqlParameter("@FullName", SqlDbType.NVarChar, 600) { Value = (object)userDto.FullName ?? DBNull.Value });
                    command.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 254) { Value = userDto.Email });
                    command.Parameters.Add(new SqlParameter("@UserName", SqlDbType.NVarChar, 100) { Value = (object)userDto.UserName ?? DBNull.Value });
                    command.Parameters.Add(new SqlParameter("@PasswordHash", SqlDbType.NVarChar, -1) { Value = hashed });
                    command.Parameters.Add(new SqlParameter("@ProfileImageUrl", SqlDbType.NVarChar, -1) { Value = (object)userDto.ProfileImageUrl ?? DBNull.Value });
                    command.Parameters.Add(new SqlParameter("@Role", SqlDbType.Int) { Value = (int)userDto.Role });
                    // Output
                    var outId = new SqlParameter("@NewId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(outId);

                    await command.ExecuteNonQueryAsync();

                    if (outId.Value != DBNull.Value)
                        newUserId = Convert.ToInt32(outId.Value);
                }
            }
            finally
            {
                await connection.CloseAsync();
            }

            return newUserId;
        }

        public async Task<bool> UpdateUserAsync(int id, UserUpdateDTO userDto)
        {
            int rowsAffected = 0;
            var connection = _context.Database.GetDbConnection();

            try
            {
                if (connection.State != ConnectionState.Open)
                    await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "sp_UpdateUser";
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = id });
                    command.Parameters.Add(new SqlParameter("@FirstName", SqlDbType.NVarChar, 150) { Value = userDto.FirstName });
                    command.Parameters.Add(new SqlParameter("@SecondName", SqlDbType.NVarChar, 150) { Value = userDto.SecondName });
                    command.Parameters.Add(new SqlParameter("@LastName", SqlDbType.NVarChar, 150) { Value = (object)userDto.LastName ?? DBNull.Value });
                    command.Parameters.Add(new SqlParameter("@SecondLastName", SqlDbType.NVarChar, 150) { Value = (object)userDto.SecondLastName ?? DBNull.Value });
                    command.Parameters.Add(new SqlParameter("@FullName", SqlDbType.NVarChar, 600) { Value = (object)userDto.FullName ?? DBNull.Value });
                    command.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 254) { Value = userDto.Email });
                    command.Parameters.Add(new SqlParameter("@UserName", SqlDbType.NVarChar, 100) { Value = (object)userDto.UserName ?? DBNull.Value });
                    command.Parameters.Add(new SqlParameter("@ProfileImageUrl", SqlDbType.NVarChar, -1) { Value = (object)userDto.ProfileImageUrl ?? DBNull.Value });
                    command.Parameters.Add(new SqlParameter("@Role", SqlDbType.Int) { Value = (int)userDto.Role });
                    command.Parameters.Add(new SqlParameter("@IsActive", SqlDbType.Bit) { Value = userDto.IsActive });

                    rowsAffected = await command.ExecuteNonQueryAsync();
                }
            }
            finally
            {
                await connection.CloseAsync();
            }

            return rowsAffected > 0;
        }

        public async Task<bool> SoftDeleteUserAsync(int id)
        {
            int rowsAffected = 0;
            var connection = _context.Database.GetDbConnection();

            try
            {
                if (connection.State != ConnectionState.Open)
                    await connection.OpenAsync();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "sp_SoftDeleteUser";
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = id });

                    rowsAffected = await command.ExecuteNonQueryAsync();
                }
            }
            finally
            {
                await connection.CloseAsync();
            }

            return rowsAffected > 0;
        }

        /// <summary>
        /// Login: obtenemos el usuario por email o username (SP devuelve la fila),
        /// verificamos el password hash en .NET y actualizamos LastLoginAt si es correcto.
        /// Esto evita comparar contraseñas en SQL.
        /// </summary>
        public async Task<UserLoginResponseDTO> LoginUserAsync(UserLoginDTO loginDto)
        {
            UserLoginResponseDTO response = null;
            User dbUser = null;
            var connection = _context.Database.GetDbConnection();

            try
            {
                if (connection.State != ConnectionState.Open)
                    await connection.OpenAsync();

                // Obtener usuario por email o username
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "sp_GetUserByEmailOrUserName";
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@Identifier", SqlDbType.NVarChar, 254) { Value = loginDto.EmailOrUserName });

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            dbUser = new User
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                                SecondName = reader.GetString(reader.GetOrdinal("SecondName")),
                                LastName = reader.IsDBNull(reader.GetOrdinal("LastName")) ? null : reader.GetString(reader.GetOrdinal("LastName")),
                                SecondLastName = reader.IsDBNull(reader.GetOrdinal("SecondLastName")) ? null : reader.GetString(reader.GetOrdinal("SecondLastName")),
                                FullName = reader.IsDBNull(reader.GetOrdinal("FullName")) ? null : reader.GetString(reader.GetOrdinal("FullName")),
                                Email = reader.GetString(reader.GetOrdinal("Email")),
                                UserName = reader.IsDBNull(reader.GetOrdinal("UserName")) ? null : reader.GetString(reader.GetOrdinal("UserName")),
                                PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                                ProfileImageUrl = reader.IsDBNull(reader.GetOrdinal("ProfileImageUrl")) ? null : reader.GetString(reader.GetOrdinal("ProfileImageUrl")),
                                Role = (UserRole)reader.GetInt32(reader.GetOrdinal("Role")),
                                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                IsDeleted = reader.GetBoolean(reader.GetOrdinal("IsDeleted")),
                                LastLoginAt = reader.IsDBNull(reader.GetOrdinal("LastLoginAt")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("LastLoginAt")),
                                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                                UpdatedAt = (DateTime)(reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("UpdatedAt")))
                            };
                        }
                    }
                }

                if (dbUser == null) return null;

                // Verificar password con IPasswordHasher
                var verify = _passwordHasher.VerifyHashedPassword(dbUser, dbUser.PasswordHash, loginDto.Password);
                if (verify != PasswordVerificationResult.Success && verify != PasswordVerificationResult.SuccessRehashNeeded)
                    return null;

                // Actualizar LastLoginAt mediante SP
                using (var updateCmd = connection.CreateCommand())
                {
                    updateCmd.CommandText = "sp_UpdateLastLogin";
                    updateCmd.CommandType = CommandType.StoredProcedure;
                    updateCmd.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = dbUser.Id });
                    updateCmd.Parameters.Add(new SqlParameter("@LastLoginAt", SqlDbType.DateTime) { Value = DateTime.UtcNow });

                    await updateCmd.ExecuteNonQueryAsync();
                }

                response = new UserLoginResponseDTO
                {
                    Id = dbUser.Id,
                    FullName = dbUser.FullName,
                    Email = dbUser.Email,
                    ProfileImageUrl = dbUser.ProfileImageUrl,
                    Role = dbUser.Role,
                    Token = null // Aquí inyecta/llama tu servicio de JWT si lo tienes
                };

                return response;
            }
            finally
            {
                await connection.CloseAsync();
            }
        }
    }
}
