using AutoMapper;
using DTOMapperDemo.DTOs;
using DTOMapperDemo.Models;

namespace DTOMapperDemo.Services
{
    public class EmployeeService
    {
        private readonly IMapper _mapper;

        public EmployeeService(IMapper mapper)
        {
            _mapper = mapper;
        }

        //MANUAL MAPPING
        public EmployeeDto GetEmployeeManual()
        {

            Employee empData = GetEmployeeData();

            EmployeeDto dto = new EmployeeDto()
            {
                Name = empData.Name,

                Email = empData.Email,

                DepartmentName = empData.Department.DepartmentName

            };
            return dto;
        }

        //AUTOMAPPER

        public EmployeeDto GetEmployeeAutoMapper()
        {
            Employee empData = GetEmployeeData();
            EmployeeDto dto = _mapper.Map<EmployeeDto>(empData);
            return dto;
        }


        //STATIC EMPLOYEE DATA
        private Employee GetEmployeeData()
        {
            return new Employee()
            {
                Id = 1,
                Name = "Nikhil",
                Salary = 50000,
                Email = "nikhil@gmail.com",
                Department = new Department()
                {
                    Id = 101,
                    DepartmentName = "IT"
                }
            };
        }
    }
}
