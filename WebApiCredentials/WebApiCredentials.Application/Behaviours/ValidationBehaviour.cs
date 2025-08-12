//using FluentValidation;
//using MediatR;
//using WatchDog;
//using WebApiCredentials.Infrastructure.Persistences.Interfaces;

//namespace WebApiCredentials.Application.Behaviours
//{
//    //Esto es un canalizador que nos va a permitir manejar las excepciones de las reglas de negocio en la capa de aplicación. Y así evitar que entre a nuestra lógica de negocio 
//    public class ValidationBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
//    {
//        private readonly IEnumerable<IValidator<TRequest>> _validators;
//        private readonly IUnitOfWork _unitOfWork;

//        public ValidationBehaviour(IEnumerable<IValidator<TRequest>> validators, IUnitOfWork unitOfWork)
//        {
//            _validators = validators;
//            _unitOfWork = unitOfWork;
//        }

//        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
//        {           
//            if (_validators.Any())
//            {
//                var context = new ValidationContext<TRequest>(request);

//                //Busca todas las valaidaciones de la aplicación y ejecutarlas en el tubo en el medio. Si hay errores se detiene el flujo
//                var validationResults = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));

//                var failures = validationResults.SelectMany(r => r.Errors).Where(f => f != null).ToList();//Se recolectan los errores

//                if (failures.Count != 0)
//                {
//                    WatchLogger.Log(failures[0].ErrorMessage);                  
//                    throw new ValidationException(failures);
//                }
//            }
//            return await next();
//        }
//    }
//}
