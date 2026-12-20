# Rules for the API

- Always define a request model and a response model; each request should have its own corresponding validator.
- Use the repository pattern and the service pattern.
- Request models go in `Model/Request`.
- Response models go in `Model/Response`.
- Validators go in `Model/Validator`.
- Custom middleware goes in `Middleware`.
- Custom filters go in `Filter`.
- Repository implementations go in `Repositories/Implementations`; repository interfaces in `Repositories/Contracts`.
- Service implementations go in `Service/Implementations`; service interfaces in `Service/Contracts`.
