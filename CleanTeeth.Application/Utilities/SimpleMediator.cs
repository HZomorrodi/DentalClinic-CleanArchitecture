using CleanTeeth.Application.Exceptions;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace CleanTeeth.Application.Utilities
{
    //public class SimpleMediator(IServiceProvider serviceProvider) : IMediator
    //{
    //    private readonly IServiceProvider serviceProvider = serviceProvider;

    //    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
    //    {
    //        await ApplyValidations(request);
    //        Type handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
    //        var handler = serviceProvider.GetService(handlerType) ?? throw new MediatorException($"Handler was not found for {request.GetType().Name}");
    //        MethodInfo? method = handlerType.GetMethod("Handle")!;
    //        return await (Task<TResponse>)method.Invoke(handler, [request])!;
    //    }
    //    public async Task Send(IRequest request)
    //    {
    //        await ApplyValidations(request);
    //        Type handlerType = typeof(IRequestHandler<>).MakeGenericType(request.GetType());
    //        var handler = serviceProvider.GetService(handlerType) ?? throw new MediatorException($"Handler was not found for {request.GetType().Name}");
    //        MethodInfo? method = handlerType.GetMethod("Handle")!;
    //        await (Task)method.Invoke(handler, [request])!;
    //    }
    //    private async Task ApplyValidations(object request)
    //    {
    //        //Type validatorType = typeof(IValidator<>).MakeGenericType(request.GetType());
    //        //var validator = serviceProvider.GetService(validatorType) ?? throw new MediatorException($"Handler was not found for {request.GetType().Name}");
    //        //MethodInfo? method = validatorType.GetMethod("ValidateAsync")!;
    //        //Task taskToValidate = (Task)method.Invoke(validator, [request])!;
    //        //await taskToValidate;
    //        //var result = taskToValidate.GetType().GetProperty("Result");
    //        //var validationResult =(validationResult) result!.GetValue(taskToValidate);
    //        //if (!validationResult.IsValid)
    //        //{
    //        //    throw new CustomValidationException(validationResult);
    //        //}
    //    }
    //}
}
