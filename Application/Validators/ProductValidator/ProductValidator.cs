using Application.DTOs.ProductDto;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Validators.ProductValidator
{
    public class ProductValidator : AbstractValidator<UpdateProductDto>
    {
        public ProductValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Product Name is required.")
                .Length(3, 45).WithMessage("Product Name must be between 3 and 45 characters.");
            //.MaximumLength(200);


        }
    }

}
