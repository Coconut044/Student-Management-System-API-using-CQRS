using MediatR;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Application.Queries.GetAllStudents
{
    public class GetAllStudentsHandler : IRequestHandler<GetAllStudentsQuery, IEnumerable<Student>>
    {
        private readonly InMemoryDatabase _db;
        public GetAllStudentsHandler(InMemoryDatabase db) => _db = db;

        public Task<IEnumerable<Student>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
        {
            return Task.FromResult(_db.Students.AsEnumerable());
        }
    }
}
