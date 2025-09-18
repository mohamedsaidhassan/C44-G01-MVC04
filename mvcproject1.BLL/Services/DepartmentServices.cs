using mvcproject1.BLL.DataTransferObjects;
using mvcproject1.DAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mvcproject1.BLL.Services 
{

    public class DepartmentServices : IDepartmentServices
    {
        public IDepartmentRepository _departmentRepository;

        public DepartmentServices(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public int Add(DepartmentRequest request)
        {
            var department = request.ToEntity();

            return _departmentRepository.Add(department);
        }

        public bool Delete(int id)
        {
            var department = _departmentRepository.GetById(id);

            if (department is null)
            {
                return false;
            }
            else
            {
                _departmentRepository.Delete(department);
                return true;
            }
        }

        public IEnumerable<DepartmentResponse> GetAll()
        {
            return _departmentRepository.GetAll().Select(x=>x.ToResponse());
        }

        public DepartmentDetailsResponse GetById(int id)
        {
            return _departmentRepository.GetById(id)?.ToDetailsResponse();
        }

        public int Update(DepartmentUpdateRequest request)
        {
            return _departmentRepository.Update(request.ToEntity());
        }
    }
}
