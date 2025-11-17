using MediatR;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Application.Commands.AddStudent
{
    public class AddStudentHandler : IRequestHandler<AddStudentCommand, Student>
    {
        private readonly InMemoryDatabase _db;
        public AddStudentHandler(InMemoryDatabase db) => _db = db;

        public Task<Student> Handle(AddStudentCommand request, CancellationToken cancellationToken)
        {
            var student = new Student { Id = request.Id, Name = request.Name };
            _db.Students.Add(student);
            return Task.FromResult(student);
        }
    }
}
