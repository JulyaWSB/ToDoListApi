using FluentValidation;

namespace sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.Task.Validators
{
    public class UpdateTaskDtoValidator : AbstractValidator<UpdateTaskDto>
    {
        public UpdateTaskDtoValidator()
        {
            Include(new CreateTaskDtoValidator());

            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("O ID da tarefa deve ser maior que zero.");
        }
    }
}
