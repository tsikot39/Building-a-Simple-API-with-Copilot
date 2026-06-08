# User Management API

This project is an ASP.NET Core Web API created for TechHive Solutions. The API allows users to be created, retrieved, updated, and deleted using CRUD endpoints.

## Project Features

- GET all users
- GET user by ID
- POST a new user
- PUT update an existing user
- DELETE a user by ID
- User input validation
- Standardized JSON error responses
- Request and response logging middleware
- Token-based authentication middleware
- Swagger support for API testing

## Technologies Used

- ASP.NET Core Web API
- C#
- Minimal API
- Swagger / Swashbuckle
- Microsoft Copilot for code generation, debugging, and middleware support

## Authentication

The API uses a simple token-based authentication middleware.

For protected API endpoints, include this header in Postman:

```text
Authorization: Bearer my-secret-token
```

Swagger and the root endpoint are accessible without a token to make the project easier to review.

## API Endpoints

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/api/users` | Retrieve all users |
| GET | `/api/users/{id}` | Retrieve a user by ID |
| POST | `/api/users` | Create a new user |
| PUT | `/api/users/{id}` | Update an existing user |
| DELETE | `/api/users/{id}` | Delete a user by ID |

## Sample POST Body

```json
{
  "firstName": "Michael",
  "lastName": "Brown",
  "email": "michael.brown@techhive.com",
  "department": "IT",
  "role": "System Analyst"
}
```

## Sample PUT Body

```json
{
  "id": 1,
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.updated@techhive.com",
  "department": "IT",
  "role": "Senior Support Specialist"
}
```

## Validation

The API validates that the following fields are provided:

- First name
- Last name
- Valid email address
- Department
- Role

Invalid data returns a `400 Bad Request` response with a JSON error message.

## Middleware

The project includes three middleware components:

1. **ErrorHandlingMiddleware** catches unhandled exceptions and returns a consistent JSON error response.
2. **TokenAuthenticationMiddleware** checks the `Authorization` header and returns `401 Unauthorized` for missing or invalid tokens.
3. **RequestResponseLoggingMiddleware** logs the HTTP method, request path, and response status code.

## Copilot Usage Summary

Microsoft Copilot was used to help scaffold the API, generate CRUD endpoints, identify and debug code issues, improve validation, and implement middleware for logging, authentication, and error handling.

## Testing

The API was tested using Swagger and Postman with:

- Valid requests
- Invalid user input
- Missing authentication token
- Invalid authentication token
- Non-existent user IDs

## How to Run

1. Open the project folder in Visual Studio or Visual Studio Code.
2. Restore dependencies.
3. Run the project:

```bash
dotnet run
```

4. Open Swagger in your browser using the URL shown in the terminal.
