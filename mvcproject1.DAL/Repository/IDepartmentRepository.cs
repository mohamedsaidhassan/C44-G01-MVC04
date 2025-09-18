using mvcproject1.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mvcproject1.DAL.Repository
{
    public interface IDepartmentRepository
    {
        public int Add(Department department);
        public int Delete(Department department);
        public int Update(Department department);
        public Department? GetById(int id);

        public IEnumerable<Department> GetAll(bool trackchanges = false);

    }
}
