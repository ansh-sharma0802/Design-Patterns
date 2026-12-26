namespace Behavioral
{
    class Request
    {
        public string user;
        public string userRole;
        public int requestCount;
        public string payload;

        public Request(string user, string userRole, int requestCount, string payload)
        {
            this.user = user;
            this.userRole = userRole;
            this.requestCount = requestCount;
            this.payload = payload;
        }
    }


    interface IRequestHandler
    {
        void SetNext(IRequestHandler next);
        void Handle(Request request);
    }

    abstract class BaseHandler : IRequestHandler
    {
        protected IRequestHandler next;

        public void SetNext(IRequestHandler next)
        {
            this.next = next;
        }

        protected void Forward(Request request)
        {
            if (next != null)
            {
                next.Handle(request);
            }
        }

        public abstract void Handle(Request request);
    }

    class AuthHandler : BaseHandler
    {
        public override void Handle(Request request)
        {
            if (request.user is null)
            {
                Console.WriteLine("AuthHandler: User not authenticated.");
                return;
            }

            Console.WriteLine("AuthHandler: Authenticated.");
            Forward(request);
        }
    }

    class AuthorizationHandler : BaseHandler
    {
        public override void Handle(Request request)
        {
            if (!"ADMIN".Equals(request.userRole))
            {
                Console.WriteLine("AuthorizationHandler: Access denied.");
                return;
            }
            Console.WriteLine("AuthorizationHandler: Authorized.");
            Forward(request);
        }
    }

    class RateLimitHandler : BaseHandler
    {
        public override void Handle(Request request)
        {
            if (request.requestCount >= 100)
            {
                Console.WriteLine("RateLimitHandler: Rate limit exceeded.");
                return;
            }
            Console.WriteLine("RateLimitHandler: Within rate limit.");
            Forward(request);
        }
    }

    class ValidationHandler : BaseHandler
    {
        public override void Handle(Request request)
        {
            if (request.payload == null || request.payload.Trim() == "")
            {
                Console.WriteLine("ValidationHandler: Invalid payload.");
                return;
            }
            Console.WriteLine("ValidationHandler: Payload valid.");
            Forward(request);
        }
    }

    class BusinessLogicHandler : BaseHandler
    {
        public override void Handle(Request request)
        {
            Console.WriteLine($"BusinessLogicHandler: Processing request for {request.user}...");
        }
    }

    class ChainOfResponsibility
    {
        //public static void Main()
        //{
        //    // Create handlers
        //    IRequestHandler auth = new AuthHandler();
        //    IRequestHandler authorization = new AuthorizationHandler();
        //    IRequestHandler rateLimit = new RateLimitHandler();
        //    IRequestHandler validation = new ValidationHandler();
        //    IRequestHandler businessLogic = new BusinessLogicHandler();

        //    // Build the chain
        //    auth.SetNext(authorization);
        //    authorization.SetNext(rateLimit);
        //    rateLimit.SetNext(validation);
        //    validation.SetNext(businessLogic);

        //    // Send a request through the chain
        //    Request request = new("john", "ADMIN", 10, "{ \"data\": \"valid\" }");
        //    auth.Handle(request);

        //    Console.WriteLine("--- Trying an invalid request ---");
        //    Request badRequest = new(null, "USER", 150, "");
        //    auth.Handle(badRequest);
        //}
    }
}
