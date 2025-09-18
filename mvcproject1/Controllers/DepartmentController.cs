using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using mvcproject1.BLL.DataTransferObjects;
using mvcproject1.BLL.Services;

namespace mvcproject1.PL.Controllers
{
    public class DepartmentController : Controller
    {
        public IDepartmentServices _DepartmentService;
        ILogger<DepartmentController> _Logger;
        IWebHostEnvironment env;

        public DepartmentController(IDepartmentServices departmentServices, ILogger<DepartmentController> Logger, IWebHostEnvironment enver)
        {       
            _DepartmentService = departmentServices;
            _Logger = Logger;
            env = enver;
        }

        [HttpGet]
        public IActionResult Dep_Index()
        {
            var departments = _DepartmentService.GetAll();
            return View(departments);
        }


        #region

        public IActionResult Create()
        {
            return View();
        }

        public IActionResult RealCreate(DepartmentRequest request)
        {
            if(!ModelState.IsValid)
            {
                return View(request);
            }

            try
            { 
                var result = _DepartmentService.Add(request);
                if (result > 0)
                    return RedirectToAction(nameof(Dep_Index));
                ModelState.AddModelError(String.Empty, " some thing went in hamada");
            }
            catch (Exception ex) 
            { 
                if(env.IsDevelopment())
                    ModelState.AddModelError(string.Empty,ex.Message);
                else
                    _Logger.LogError(ex.Message);
            
            }
            return View(request);
            
        }

        #endregion

        #region

        public IActionResult Details(int? id)
        {

            if (!id.HasValue)
                return BadRequest();
            var department = _DepartmentService.GetById(id.Value);

            if (department == null)
                return NotFound();

            return View(department);
        }
        #endregion


        #region Edit
        [HttpGet]
        public IActionResult Edit(int? id)
        {

            if (!id.HasValue)
                return BadRequest();
            var department = _DepartmentService.GetById(id.Value);

            if (department == null)
                return NotFound();

            return View(department.ToUpdateRequest());
        }


        [HttpPost]

        public IActionResult Edit([FromRoute] int? id,DepartmentUpdateRequest request)
        {
            if(!id.HasValue)
                return BadRequest();
            if(id.Value !=request.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                return View(request);
            }

            try
            {
                var result = _DepartmentService.Update(request);
                if (result > 0)
                    return RedirectToAction(nameof(Dep_Index));
                ModelState.AddModelError(String.Empty, " some thing went in hamada");
            }
            catch (Exception ex)
            {
                if (env.IsDevelopment())
                    ModelState.AddModelError(string.Empty, ex.Message);
                else
                    _Logger.LogError(ex.Message);

            }
            return View(request);
        }
        #endregion


        #region   Delete

        [HttpGet]
        public IActionResult Delete(int? id)
        {

            if (!id.HasValue)
                return BadRequest();
            var department = _DepartmentService.GetById(id.Value);

            if (department == null)
                return NotFound();

            return View(department);
        }




        [HttpPost,ActionName("Delete")]

        public IActionResult ConfirmDelete(int? id)
        {

            if (!id.HasValue)
                return BadRequest();
            var department = _DepartmentService.GetById(id.Value);
            try
            {
                var isDeleted = _DepartmentService.Delete(id.Value);
                if (isDeleted)
                    return RedirectToAction(nameof(Dep_Index));
                ModelState.AddModelError(String.Empty, " some thing went in hamada");
            }
            catch (Exception ex)
            {
                if (env.IsDevelopment())
                    ModelState.AddModelError(string.Empty, ex.Message);
                else
                    _Logger.LogError(ex.Message);

            }

            return View(department);
        }
        #endregion
    }
}
