using BuzonMensaje.Web.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using Utilitarios;

namespace BuzonMensaje.Web.Business
{
    public class UsuarioBusiness
    {
        private readonly ContextBM.Context _context;

        public UsuarioBusiness(ContextBM.Context context)
        {
            if (_context == null) {
                _context = context;
            }
        }

        ~UsuarioBusiness()
        {
            _context.Dispose();
        }

        public async Task<USUARIO> ObtenerUsuario(string email, string encryptedPassword)
        {
            if (HashHelper.IsValidEmail(email))
            {
                var hashedPassword = HashHelper.HashPasswordSHA1(encryptedPassword);
                return await _context.USUARIO.FirstOrDefaultAsync(u => u.EMAIL == email && u.CLAVE == hashedPassword);
            }
            else 
            {
                return null;
            }
        }

        public async Task<bool> CrearUsuario(string username, string encryptedPassword, string email, bool interno, int idAplicacion) 
        {
            if (HashHelper.IsValidEmail(email))
            {
                USUARIO usuario = await _context.USUARIO.FirstOrDefaultAsync(u => u.EMAIL == email);

                if (usuario == null)
                {
                    usuario = new USUARIO
                    {
                        LOGIN = username,
                        CLAVE = HashHelper.HashPasswordSHA1(encryptedPassword),
                        EMAIL = email,
                        INTERNO = interno
                    };

                    await _context.USUARIO.AddAsync(usuario);

                    var aplicacion = await _context.APLICACION.FirstOrDefaultAsync(a => a.ID == idAplicacion);

                    var usuarioAplicacion = new USUARIOAPLICACION
                    {
                        USUARIO = usuario,
                        APLICACION = aplicacion
                    };

                    await _context.USUARIOAPLICACION.AddAsync(usuarioAplicacion);

                    return await _context.SaveChangesAsync() > 0;
                }
                else 
                {
                    return false;
                }
            }
            else 
            {
                return false;
            }
        }

        public async Task<bool> ModificarClaveUsuario(USUARIO usuario, string encryptedPasswordNuevo)
        {
            usuario.CLAVE = HashHelper.HashPasswordSHA1(encryptedPasswordNuevo);
            _context.USUARIO.Update(usuario);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
