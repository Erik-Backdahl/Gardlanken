public class Authentication 
{
    public static async Task<IResult> CreateNewUser(HttpContext httpContext, Maaker.Data.MaakerDbContext dbContext)
    {
        return Results.InternalServerError();
    }
}