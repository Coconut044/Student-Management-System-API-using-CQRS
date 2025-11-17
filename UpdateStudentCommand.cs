using MediatR;

namespace StudentManagementSystem.Application.Commands.UpdateStudent
{
    public record UpdateStudentCommand(int Id, string Name) : IRequest<StudentManagementSystem.Models.Student?>;
}
