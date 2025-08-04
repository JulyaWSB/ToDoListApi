using FluentValidation;

namespace sistema_de_gerenciamento_de_tarefas.Aplication.DTOs.User.Validators
{
    public class UpdateUserDtoValidator : AbstractValidator<UpdateUserDto>
    {
        public UpdateUserDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("O nome é obrigatório.")
                .MaximumLength(100).WithMessage("O nome não pode ter mais que 100 caracteres.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("O sobrenome é obrigatório.")
                .MaximumLength(100).WithMessage("O sobrenome não pode ter mais que 100 caracteres.");
        }
    }
}
