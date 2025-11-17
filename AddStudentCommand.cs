using MediatR;

namespace StudentManagementSystem.Application.Commands.AddStudent
{
    public record AddStudentCommand(int Id, string Name) : IRequest<StudentManagementSystem.Models.Student>;
}
