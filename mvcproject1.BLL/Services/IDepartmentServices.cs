using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using mvcproject1.BLL.DataTransferObjects;
namespace mvcproject1.BLL.Services
{
    public interface IDepartmentServices
    {
      public  DepartmentDetailsResponse GetById(int id);
      public  IEnumerable<DepartmentResponse> GetAll();

       public int Update(DepartmentUpdateRequest request);

       public bool Delete(int id);

       public   int Add(DepartmentRequest request);


    }
}
