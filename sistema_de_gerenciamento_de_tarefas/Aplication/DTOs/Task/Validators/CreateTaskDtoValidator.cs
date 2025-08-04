using FluentValidation;

namespace sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.Task.Validators
{
    public class CreateTaskDtoValidator : AbstractValidator<CreateTaskDto>
    {
        public CreateTaskDtoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("O título é obrigatório.")
                .MaximumLength(100).WithMessage("O título deve ter no máximo 100 caracteres.");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("A descrição deve ter no máximo 500 caracteres.");

            RuleFor(x => x.ExpiredAt)
                .Must(date => date.Date >= DateTime.Now.Date)
                .WithMessage("A data de expiração deve não pode ser menor que a data atual.");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("O status deve ser um valor válido do enum TaskStatus.");

            RuleFor(x => x.Priority)
                .IsInEnum().WithMessage("A prioridade deve ser um valor válido do enum TaskPriority.");
        }
    }
}
