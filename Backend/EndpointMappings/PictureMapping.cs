using Backend.Services.IServices;

public class PictureMapping
{
    public static void ConfigureEndpoints(WebApplication app)
    {
        app.MapPost("/upload/profile-picture/{userGuid}", async (
            string userGuid,
            IFormFile file,
            IPictureService pictureService) =>
        {
            if (file == null || file.Length == 0)
                return Results.BadRequest("No file uploaded");

            var uploadsFolder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "pictures",
                "profilePictures");

            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{userGuid}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            try
            {
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                await pictureService.UploadProfilePictureAsync(userGuid, fileName);

                return Results.Ok(new
                {
                    message = "Upload successful",
                    path = fileName
                });
            }
            catch (Exception ex)
            {
                if (File.Exists(filePath))
                    File.Delete(filePath);

                return Results.Problem(ex.Message);
            }
        }).DisableAntiforgery()
        .Accepts<IFormFile>("multipart/form-data");

        app.MapDelete("/remove/profile-picture/{userGuid}", async (
            string userGuid,
            IPictureService pictureService) =>
        {
            await pictureService.RemoveProfilePictureAsync(userGuid);

            return Results.Ok("Profile picture removed");
        });

        // USER BACKGROUND PICTURE

        app.MapPost("/upload/user-background-picture/{userGuid}", async (
            string userGuid,
            IFormFile file,
            IPictureService pictureService) =>
        {
            if (file == null || file.Length == 0)
                return Results.BadRequest("No file uploaded");

            var uploadsFolder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "pictures",
                "userBackgroundPictures");

            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{userGuid}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            try
            {
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                await pictureService.UploadUserBackgroundPictureAsync(userGuid, fileName);

                return Results.Ok(new
                {
                    message = "Upload successful",
                    path = fileName
                });
            }
            catch (Exception ex)
            {
                if (File.Exists(filePath))
                    File.Delete(filePath);

                return Results.Problem(ex.Message);
            }
        }).DisableAntiforgery()
        .Accepts<IFormFile>("multipart/form-data");

        app.MapDelete("/remove/user-background-picture/{userGuid}", async (
            string userGuid,
            IPictureService pictureService) =>
        {
            await pictureService.RemoveUserBackgroundPictureAsync(userGuid);

            return Results.Ok("User background picture removed");
        });

        // REKO RING BACKGROUND PICTURE

        app.MapPost("/upload/reko-ring-background-picture/{rekoRingGuid}", async (
            string rekoRingGuid,
            IFormFile file,
            IPictureService pictureService) =>
        {
            if (file == null || file.Length == 0)
                return Results.BadRequest("No file uploaded");

            var uploadsFolder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "pictures",
                "rekoRingBackgroundPictures");

            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{rekoRingGuid}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            try
            {
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                await pictureService.UploadRekoRingBackgroundPictureAsync(rekoRingGuid, fileName);

                return Results.Ok(new
                {
                    message = "Upload successful",
                    path = fileName
                });
            }
            catch (Exception ex)
            {
                if (File.Exists(filePath))
                    File.Delete(filePath);

                return Results.Problem(ex.Message);
            }
        }).DisableAntiforgery()
        .Accepts<IFormFile>("multipart/form-data");

        app.MapDelete("/remove/reko-ring-background-picture/{rekoRingGuid}", async (
            string rekoRingGuid,
            IPictureService pictureService) =>
        {
            await pictureService.RemoveRekoRingBackgroundPictureAsync(rekoRingGuid);

            return Results.Ok("RekoRing background picture removed");
        });

        // PRODUCT PICTURE

        app.MapPost("/upload/product-picture/{productGuid}", async (
            string productGuid,
            IFormFile file,
            IPictureService pictureService) =>
        {
            if (file == null || file.Length == 0)
                return Results.BadRequest("No file uploaded");

            var uploadsFolder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "pictures",
                "productPictures");

            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{productGuid}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            try
            {
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                await pictureService.UploadProductPictureAsync(productGuid, fileName);

                return Results.Ok(new
                {
                    message = "Upload successful",
                    path = fileName
                });
            }
            catch (Exception ex)
            {
                if (File.Exists(filePath))
                    File.Delete(filePath);

                return Results.Problem(ex.Message);
            }
        }).DisableAntiforgery()
        .Accepts<IFormFile>("multipart/form-data");

        app.MapDelete("/remove/product-picture/{productGuid}", async (
            string productGuid,
            IPictureService pictureService) =>
        {
            await pictureService.RemoveProductPictureAsync(productGuid);

            return Results.Ok("Product picture removed");
        });
    }
}