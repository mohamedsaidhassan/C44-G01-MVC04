using Microsoft.EntityFrameworkCore;
using mvcproject1.DAL.Context;
using mvcproject1.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mvcproject1.DAL.Repository
{
    public class DepartmentRepository: IDepartmentRepository
    {
        private CompanyDbContext _companydbcontext;
   

        public  DepartmentRepository(CompanyDbContext companydbcontext)
        {
            _companydbcontext = companydbcontext;
           
        }


        public int Add(Department department)
        {
            _companydbcontext.Departments.Add(department);
            return _companydbcontext.SaveChanges();
        }

        public int Delete(Department department)
        {
           _companydbcontext.Departments.Remove(department);
            return _companydbcontext.SaveChanges();
        }

        public IEnumerable<Department> GetAll(bool trackchanges = false)
        {
            return trackchanges ? _companydbcontext.Departments.ToList() 
                : _companydbcontext.Departments.AsNoTracking().ToList();
        }

        public Department? GetById(int id)
        {
            return _companydbcontext.Departments.Find(id);
        }

        public int Update(Department department)
        {
            _companydbcontext.Departments.Update(department);
            return _companydbcontext.SaveChanges();
        }
    }
}
