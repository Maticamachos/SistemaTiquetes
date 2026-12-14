using System.Collections.Generic;
using STP.DataAccess;
using STP.Repositories;

namespace STP.Services
{
    public class RolManager
    {
        private readonly RolRepository _repository;

        public RolManager()
        {
            _repository = new RolRepository();
        }

        public IEnumerable<STP_ROL> GetAllRolesFromDataModel()
        {
            return _repository.GetAll();
        }

        public STP_ROL GetRolFromID(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(STP_ROL rol)
        {
            _repository.Add(rol);
        }

        public IEnumerable<STP_PANTALLA> GetPantallas()
        {
            return _repository.GetPantallas();
        }

        public bool CrearConPantallas(STP_ROL rol, int[] pantallaIds)
        {
            return _repository.CrearConPantallas(rol, pantallaIds);
        }

        public void Update(STP_ROL rol)
        {
            _repository.Update(rol);
        }

        public void Delete(int id)
        {
            _repository.Delete(id);
        }
    }
}