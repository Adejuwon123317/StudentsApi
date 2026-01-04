using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentsApi.Data;
using StudentsApi.DTOs;
using StudentsApi.Entity;
using StudentsApi.Extensions;

namespace StudentsApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly SchoolDbContext _context;
        private readonly IValidator<StudentCreateDTO> _createValidator;
        private readonly IValidator<StudentPutDTO> _putValidator;
        public StudentsController(SchoolDbContext context, IValidator<StudentCreateDTO> createValidator, IValidator<StudentPutDTO> putValidator)
        {
            _context = context;
            _createValidator = createValidator;
            _putValidator = putValidator;
        }
        //Get: /api/Students/Dto list
        [HttpGet]
        public async Task<IActionResult> GetStudents()
        {
            var students = await _context.students.ToListAsync();
            var studentReadDtoList = students
                .Select(x => new StudentReadDTO 
                { 
                    FirstName = x.FirstName, 
                    LastName = x.LastName, 
                    MatricNumber = x.MatricNumber
                })
                .ToList();
            return Ok(studentReadDtoList);
        }
        //Post:/api/students
        [HttpPost]
        public async Task<IActionResult> CreateStudent(StudentCreateDTO createDTO)
        {
            //Firstly Validation 
            ValidationResult validationResult = await _createValidator.ValidateAsync(createDTO);

            //Check the validation 
            if (!validationResult.IsValid)
            {
                validationResult.AddToModelState(ModelState);
                return BadRequest(ModelState);
            }
            var student = new Student
            {
                FirstName = createDTO.FirstName,
                LastName = createDTO.LastName,
                MatricNumber = createDTO.MatricNumber,
                //DOB = createDTO.DOB

            };
            _context.students.Add(student);
            
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetStudent", new { id = student.Id }, student);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudent(int id)
        {
            var student = await _context.students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            _context.students.Remove(student);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, StudentPutDTO putDTO)
        {
            //Firstly Validation 
            ValidationResult validationResult = await _putValidator.ValidateAsync(putDTO);

            //Check the validation 
            if (!validationResult.IsValid)
            {
                validationResult.AddToModelState(ModelState);
                return BadRequest(ModelState);
            }
            var student = new Student
            {
                Id = putDTO.Id,
                FirstName = putDTO.FirstName,
                LastName = putDTO.LastName,
                MatricNumber = putDTO.MatricNumber,
            };
            if (id != student.Id)
            {
                return BadRequest();
            }
            _context.Entry(student).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)

            {
                if (!_context.students.Any(x => x.Id == id))
                {
                    return NotFound();
                }
                throw;

            }
            return NoContent();
        }
    }
}
