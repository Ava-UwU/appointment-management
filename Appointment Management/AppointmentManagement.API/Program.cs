var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();

// enum map:
/*
 * builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        connectionString,
        npgsqlOptions =>
            npgsqlOptions.MapEnum<AppointmentStatus>("appointment_status")
    )
);

// Tell EF Core which version the client originally received.
    dbContext.Entry(organization)
        .Property(o => o.RowVersion)
        .OriginalValue = request.RowVersion;

428 Precondition Required to reject request with no row version

 */
