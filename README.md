# ProductApi - JWT Authentication + SQL Server + CRUD + Swagger

## Requirements
- .NET 8 SDK
- SQL Server / SQL Server Express / LocalDB

## 1. Configure SQL Server
Edit `appsettings.json` and change `DefaultConnection` if needed.

Default:
`Server=localhost;Database=ProductDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true`

The application creates the database/tables automatically with `EnsureCreated()`. Alternatively run `Database/ProductDb.sql` in SSMS.

## 2. Run
```powershell
dotnet restore
dotnet run
```
Open the Swagger URL shown in the console.

## 3. Authentication
### Register
`POST /api/auth/register`
```json
{"username":"admin","password":"Admin@123"}
```

### Login
`POST /api/auth/login`
```json
{"username":"admin","password":"Admin@123"}
```
Copy the returned token.

### Swagger Authorize
Click **Authorize**, enter:
`Bearer YOUR_TOKEN`
Then call the Product APIs.

All `/api/products` endpoints require a valid JWT. Without a token or with an invalid/expired token, the API returns `401 Unauthorized`.

## Security note
Change the JWT `Key` before production. Use environment variables or a secrets manager for real deployments. Passwords are hashed with ASP.NET Core PasswordHasher.
