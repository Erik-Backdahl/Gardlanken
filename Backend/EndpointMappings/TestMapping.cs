public static class TestMappings
{
    public static void ConfigureEndpoints(this WebApplication app)
    {
        app.MapGet("/seed-data", async (Mockdata mockdata) =>
        {
            try
            {
                await mockdata.CreateMockData();
                return Results.Ok("Data Created");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Results.InternalServerError("Failed to seed data, see server logs");
            }
        });
        app.MapGet("/delete-all-data", async (Mockdata mockdata) =>
        {
            try
            {
                await mockdata.ClearDatabase();
                return Results.Ok("Data DELETED");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return Results.InternalServerError("Failed to DELETE data, see server logs");
            }
        });
    }

}