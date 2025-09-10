using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;

namespace login_prueba1.Models
{
    public class UsuarioRepository :DbContext
    {
        public UsuarioRepository() : base("name=LoginDbContext") { }

        public DbSet<Usuario> Usuarios { get; set; }
    }
}