using Application.Cart.Dtos.Responses;
using Domain.Results;
using MediatR;
using System;

namespace Application.Cart.Commands.AddItemToCart
{
    public record AddItemToCartCommand(Guid CourseId) : IRequest<Result<CartDto>>;
}
