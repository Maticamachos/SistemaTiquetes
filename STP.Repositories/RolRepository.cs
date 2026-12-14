using System;
using System.Collections.Generic;
using System.Linq;
using STP.DataAccess;

namespace STP.Repositories
{
    public class RolRepository : RepositoryBase<STP_ROL>
    {
        public IEnumerable<STP_ROL> MyRoles()
        {
            return _context.Set<STP_ROL>().ToList();
        }

        public IEnumerable<STP_PANTALLA> GetPantallas()
        {
            return _context.Set<STP_PANTALLA>()
                .OrderBy(p => p.PANTALLA_ID)
                .ToList();
        }

        public bool CrearConPantallas(STP_ROL rol, int[] pantallaIds)
        {
            var ids = (pantallaIds ?? Array.Empty<int>()).Distinct().ToArray();

            var pantallas = _context.Set<STP_PANTALLA>()
                .Where(p => ids.Contains(p.PANTALLA_ID))
                .ToList();

            if (pantallas.Count != ids.Length)
            {
                return false;
            }

            foreach (var pantalla in pantallas)
            {
                rol.Pantallas.Add(pantalla);
            }

            Add(rol);
            return true;
        }
    }
}