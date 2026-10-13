# Bloggie --- ASP.NET Core MVC Blog Application

Bloggie is a blog management web application built while learning
ASP.NET Core MVC. It provides blog-post and tag management, user
authentication, role-based authorization, image uploads, and a
reader-facing blog experience.

## Features

-   **Blog posts:** Create, view, edit, and delete blog posts.
-   **Tag management:** Create and manage tags, and associate tags with
    blog posts.
-   **Authentication:** User sign-in and sign-out using ASP.NET Core
    Identity.
-   **Role-based authorization:** Separate access for `SuperAdmin`,
    `Admin`, and `User` roles.
-   **Image uploads:** Upload featured images through Cloudinary; the
    application stores the image URL rather than the image file in the
    database.
-   **Rich-text content:** Support for formatted blog content using a
    WYSIWYG editor.
-   **Likes:** Blog-post like functionality through an API endpoint.
-   **Responsive UI:** Bootstrap-based layout for desktop and mobile
    screens.
-   **Validation and feedback:** Server-side form handling and
    user-facing notifications.

## Technology Stack

-   C#
-   ASP.NET Core MVC
-   Entity Framework Core
-   ASP.NET Core Identity
-   SQL Server *(update this if your project uses another database
    provider)*
-   Razor Views
-   Bootstrap 5
-   JavaScript
-   Cloudinary
-   Froala Editor *(if retained in your current implementation)*

## Project Structure

The exact structure may vary as the project evolves. Typical ASP.NET
Core MVC folders include:

``` text
blogs/
├── Controllers/       # MVC controllers and API endpoints
├── Data/              # DbContext and database configuration
├── Models/            # Domain models and view models
├── Repositories/      # Repository interfaces and implementations
├── Views/             # Razor views
├── wwwroot/           # CSS, JavaScript, and static assets
├── appsettings.json   # Application configuration
└── Program.cs          # Application startup and service registration
```

## Getting Started

### Prerequisites

Install the following tools:

-   Visual Studio 2022 or a compatible IDE
-   The .NET SDK version targeted by the project
-   SQL Server and SQL Server Management Studio, if using SQL Server
-   A Cloudinary account for image uploads

### 1. Clone the repository

``` bash
git clone <YOUR_REPOSITORY_URL>
cd blogs
```

### 2. Configure the database

Update the connection string in `appsettings.json` or, preferably, in
user secrets/environment variables.

Example configuration:

``` json
{
  "ConnectionStrings": {
    "AuthDbContext": "YOUR_DATABASE_CONNECTION_STRING"
  }
}
```

Use the actual connection-string key configured by your application. Do
not commit real passwords or production connection strings.

### 3. Configure Cloudinary

Add your Cloudinary credentials through user secrets or environment
variables. For local development, you can use the .NET Secret Manager:

``` bash
dotnet user-secrets init
dotnet user-secrets set "Cloudinary:CloudName" "YOUR_CLOUD_NAME"
dotnet user-secrets set "Cloudinary:ApiKey" "YOUR_API_KEY"
dotnet user-secrets set "Cloudinary:ApiSecret" "YOUR_API_SECRET"
```

Make sure these keys match the configuration names read by your
`RemoteImageRepository`. Never commit API secrets to source control.

### 4. Apply Entity Framework Core migrations

From the project directory, run the migration command using the actual
context name in your project. For example, if the context is
`AuthDbContext`:

``` powershell
Update-Database -Context AuthDbContext
```

Alternatively, using the .NET CLI:

``` bash
dotnet ef database update --context AuthDbContext
```

If the project does not already contain migrations, create one first:

``` bash
dotnet ef migrations add InitialCreate --context AuthDbContext
```

### 5. Run the application

``` bash
dotnet restore
dotnet build
dotnet run
```

You can also open the solution in Visual Studio and run it using the
configured launch profile.

## Roles and Authorization

The application uses ASP.NET Core Identity roles to control access:

-   **SuperAdmin:** Reserved for top-level administration.
-   **Admin:** Access to administrative features such as tag management.
-   **User:** Standard authenticated user access.

Ensure the required roles and any initial administrator account are
seeded or created through your application's setup process.

## Image Uploads

The image upload API is available at `/api/images`. The client expects a
response containing a `link` field, for example:

``` json
{
  "link": "https://example.com/path/to/image.jpg"
}
```

The URL above is illustrative only. The real URL is returned by the
configured image provider.

## Blog Post Likes

The application includes a blog-post like endpoint at:

``` text
POST /api/BlogPostLike/like
```

The request payload and authentication requirements should match the API
implementation in the repository.

## Security Notes

-   Keep database credentials and Cloudinary secrets out of Git.
-   Use HTTPS outside local development.
-   Protect administrative actions with authorization attributes and
    role checks.
-   Validate incoming form and API data on the server.
-   Review upload restrictions and API authorization before deploying.

## Learning Objectives

This project provides practical experience with:

-   The Model--View--Controller (MVC) pattern
-   Entity Framework Core and database migrations
-   CRUD operations and data relationships
-   ASP.NET Core Identity and role-based authorization
-   View models and model validation
-   Dependency injection and repository-based data access
-   Bootstrap layouts and responsive design
-   Integrating a third-party image-hosting service
-   Creating API endpoints and calling them from JavaScript

## Course Reference

Created as a learning project associated with the Udemy course:

[ASP.NET MVC Complete Guide using .NET
Core](https://www.udemy.com/course/aspnet-mvc-course-aspnet-core/)

## License

Add a license file if you intend to distribute or reuse this project
publicly.
