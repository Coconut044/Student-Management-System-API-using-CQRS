using MediatR;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Application.Commands.UpdateStudent
{
    public class UpdateStudentHandler : IRequestHandler<UpdateStudentCommand, Student?>
    {
        private readonly InMemoryDatabase _db;
        public UpdateStudentHandler(InMemoryDatabase db) => _db = db;

        public Task<Student?> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = _db.Students.FirstOrDefault(s => s.Id == request.Id);
            if (student != null)
                student.Name = request.Name;

            return Task.FromResult(student);
        }
    }
}
