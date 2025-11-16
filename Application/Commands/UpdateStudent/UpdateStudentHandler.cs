using Assignment1CQRS.Application.Queries.GetAllStudents;
using Assignment1CQRS.Data;
using Assignment1CQRS.Models;
using MediatR;


namespace Assignment1CQRS.Application.Commands.UpdateStudent
{
    public class UpdateStudentHandler:IRequestHandler<UpdateStudentCommand,int>
    {
        private readonly AppDbContext _context;
        public UpdateStudentHandler(AppDbContext context) {
            _context = context;
        }
        public async Task<int> Handle(UpdateStudentCommand request,CancellationToken cancellationToken)
        {
            var student=await _context.Students.FindAsync(request.Id,cancellationToken);
            if (student == null)
            {
                return 0;
            }
            student.Name = request.Name;
            student.address = request.address;
            student.age = request.age;

            await _context.SaveChangesAsync();
            return student.Id;

        }
    }
}
