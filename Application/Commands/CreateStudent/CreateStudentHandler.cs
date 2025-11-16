using Assignment1CQRS.Application.Queries.GetAllStudents;
using Assignment1CQRS.Data;
using Assignment1CQRS.Models;
using MediatR;


namespace Assignment1CQRS.Application.Commands.CreateStudent
{
    public class CreateStudentHandler:IRequestHandler<CreateStudentCommand,int>
    {
        private readonly AppDbContext _context;

        public CreateStudentHandler(AppDbContext context) {
            _context = context;
        }

        public async Task<int> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = new Student { Id = request.Id, Name = request.Name, address = request.address, age = request.age };
            _context.Students.Add(student);
            await _context.SaveChangesAsync(cancellationToken);
            return student.Id;
        }
    }
}
