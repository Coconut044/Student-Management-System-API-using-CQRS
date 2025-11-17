using MediatR;
using StudentManagementSystem.Data;

namespace StudentManagementSystem.Application.Commands.DeleteStudent
{
    public class DeleteStudentHandler : IRequestHandler<DeleteStudentCommand, bool>
    {
        private readonly InMemoryDatabase _db;
        public DeleteStudentHandler(InMemoryDatabase db) => _db = db;

        public Task<bool> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
        {
            var student = _db.Students.FirstOrDefault(s => s.Id == request.Id);
            if (student == null) return Task.FromResult(false);

            _db.Students.Remove(student);
            return Task.FromResult(true);
        }
    }
}
