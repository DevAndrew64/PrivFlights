using FluentValidation;
using TravelRequests.Application.DTOs.TravelRequest;

namespace TravelRequests.Application.Validators;

public class CreateTravelRequestValidator : AbstractValidator<CreateTravelRequestDto>
{
    public CreateTravelRequestValidator()
    {
        RuleFor(x => x.OriginCity)
            .NotEmpty().WithMessage("La ciudad de origen es requerida")
            .MaximumLength(100).WithMessage("La ciudad de origen no puede exceder los 100 caracteres");

        RuleFor(x => x.DestinationCity)
            .NotEmpty().WithMessage("La ciudad de destino es requerida")
            .MaximumLength(100).WithMessage("La ciudad de destino no puede exceder los 100 caracteres");

        RuleFor(x => x.DepartureDate)
            .NotEmpty().WithMessage("La fecha de ida es requerida")
            .GreaterThanOrEqualTo(DateTime.Today).WithMessage("La fecha de ida no puede ser en el pasado");

        RuleFor(x => x.ReturnDate)
            .NotEmpty().WithMessage("La fecha de regreso es requerida")
            .GreaterThan(x => x.DepartureDate).WithMessage("La fecha de regreso debe ser posterior a la fecha de ida");

        RuleFor(x => x.Justification)
            .NotEmpty().WithMessage("La justificación es requerida")
            .MinimumLength(10).WithMessage("La justificación debe tener al menos 10 caracteres")
            .MaximumLength(500).WithMessage("La justificación no puede exceder los 500 caracteres");

        RuleFor(x => x)
            .Must(x => !x.OriginCity.Equals(x.DestinationCity, StringComparison.OrdinalIgnoreCase))
            .WithMessage("La ciudad de origen no puede ser igual a la de destino");
    }
}