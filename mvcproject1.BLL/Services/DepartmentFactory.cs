using mvcproject1.DAL.Entities;
using mvcproject1.DAL.Repository;

namespace mvcproject1.BLL.DataTransferObjects;
public static class DepartmentFactory
{
    public static DepartmentResponse ToResponse(this Department department) => new()
    {
        Id = department.Id,
        Name = department.Name,
        Description = department.Description,
        CreatedAt = DateOnly.FromDateTime(department.createdOn),
        Code = department.code
    };
    public static DepartmentDetailsResponse ToDetailsResponse(this Department department) => new()
    {
        Id = department.Id,
        Name = department.Name,
        Description = department.Description,
        CreatedOn = department.createdOn,
        IsDeleted = department.IsDeleted,
        Code = department.code,
        LastModifiedBy = department.LastModified,
        LastModifiedOn = department.LastModifiedOn,
    };
    public static Department ToEntity(this DepartmentRequest departmentRequest) => new()
    {
        Name = departmentRequest.Name,
        Description = departmentRequest.Description,
        code = departmentRequest.Code,
      
    };
    public static Department ToEntity(this DepartmentUpdateRequest departmentRequest) => new()
    {
        Id = departmentRequest.Id,
        Name = departmentRequest.Name,
        Description = departmentRequest.Description,
        code = departmentRequest.Code,
        
    };
    public static DepartmentUpdateRequest ToUpdateRequest(this DepartmentDetailsResponse departmentRequest) => new()
    {
        Id = departmentRequest.Id,
        Name = departmentRequest.Name,
        Description = departmentRequest.Description,
        Code = departmentRequest.Code,
        CreatedAt = departmentRequest.CreatedAt,
    };
    public static DepartmentRequest ToRequest(this DepartmentUpdateRequest departmentRequest) => new()
    {
        Name = departmentRequest.Name,
        Description = departmentRequest.Description,
        Code = departmentRequest.Code
    };
}
