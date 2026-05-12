using PhotoStudioApi.Data;
using PhotoStudioApi.Models;

var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

db.Database.EnsureCreated();

if (!db.StudioRooms.Any())
{
    db.StudioRooms.AddRange(
        new StudioRoom
        {
            Name = "White Room",
            Description = "Светлый зал с большими окнами и минималистичным интерьером",
            PricePerHour = 2500,
            Area = 60,
            Capacity = 8,
            InteriorStyle = "Minimal",
            IsAvailable = true
        },
        new StudioRoom
        {
            Name = "Loft Room",
            Description = "Зал в стиле лофт с фактурными стенами и профессиональным светом",
            PricePerHour = 3000,
            Area = 75,
            Capacity = 12,
            InteriorStyle = "Loft",
            IsAvailable = true
        },
        new StudioRoom
        {
            Name = "Classic Room",
            Description = "Классический зал для портретных и семейных съёмок",
            PricePerHour = 2200,
            Area = 55,
            Capacity = 6,
            InteriorStyle = "Classic",
            IsAvailable = true
        }
    );

    db.SaveChanges();
}