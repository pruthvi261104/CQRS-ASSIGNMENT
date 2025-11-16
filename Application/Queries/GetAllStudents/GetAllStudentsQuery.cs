using Assignment1CQRS.Models;
using MediatR;



namespace Assignment1CQRS.Application.Queries.GetAllStudents
{
    public record GetAllStudentsQuery():IRequest<IEnumerable<Student>>;
}
