using BuzonMensaje.Web.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BuzonMensaje.Web.Business
{
    public class AplicacionBusiness
    {
        private readonly ContextBM.Context _context;

        public AplicacionBusiness(ContextBM.Context context)
        {
            if (_context == null)
            {
                _context = context;
            }
        }

        ~AplicacionBusiness()
        {
            _context.Dispose();
        }

        public async Task<List<APLICACION>> ObtenerAplicaciones()
        {
            return await _context.APLICACION.ToListAsync();
        }
    }
}
