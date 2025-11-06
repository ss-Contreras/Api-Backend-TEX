// Models/User.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcommerceTEX_APIv01.Models
{
    /// <summary>
    /// Representa un usuario de la aplicación.
    /// Se emplea soft-delete (IsDeleted) para no eliminar físicamente registros.
    /// PasswordHash se almacena en formato seguro (hash), no guardar contraseñas en texto plano.
    /// </summary>
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        // Datos esenciales
        [Required]
        [MaxLength(150)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(150)]
        public string SecondName { get; set; }

        [MaxLength(150)]
        public string LastName { get; set; }

        [MaxLength(150)]
        public string SecondLastName { get; set; }

        [MaxLength(600)]
        public string FullName { get; set; }

        /// <summary>
        /// Email único por usuario; se recomienda crear índice único en la migración.
        /// </summary>
        [Required]
        [MaxLength(254)]
        [EmailAddress]
        public string Email { get; set; }

        /// <summary>
        /// Nombre de usuario opcional; si se usa, también deberá ser único.
        /// </summary>
        [MaxLength(100)]
        public string UserName { get; set; }

        /// <summary>
        /// Hash de la contraseña (no almacenar password en texto plano).
        /// Utilizar IPasswordHasher&lt;User&gt; para generarlo y validarlo.
        /// </summary>
        [Required]
        public string PasswordHash { get; set; }

        /// <summary>
        /// URL relativa o absoluta de la imagen de perfil.
        /// </summary>
        public string ProfileImageUrl { get; set; }

        /// <summary>
        /// Rol principal del usuario. Para roles más complejos considerar tabla Roles/Claims.
        /// </summary>
        [Required]
        public UserRole Role { get; set; } = UserRole.Client;

        /// <summary>
        /// Bandera para soft-delete. No eliminar físicamente para auditoría.
        /// </summary>
        public bool IsDeleted { get; set; } = false;

        /// <summary>
        /// Usuario activo/inactivo (bloqueo manual).
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Último inicio de sesión.
        /// </summary>
        public DateTime? LastLoginAt { get; set; }

        /// <summary>
        /// Control de auditoría.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Token de concurrencia prevenir condiciones race en actualizaciones.
        /// </summary>
        [Timestamp]
        public byte[] RowVersion { get; set; }

        // Relaciones futuras (ejemplo): pedidos, direcciones, etc.
        // public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }

    /// <summary>
    /// Roles simples para usuarios.
    /// </summary>
    public enum UserRole
    {
        Admin = 1,
        Client = 2
    }
}
