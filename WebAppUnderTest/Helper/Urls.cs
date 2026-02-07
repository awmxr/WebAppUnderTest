namespace WebAppUnderTest.Helper;

public class Urls
{
    public static string BaseUrl { get; set; } = "https://localhost:7073";
    public static string GetAllProduct { get; set; } = "ProductApi/Get";
    public static string GetProductById { get; set; } = "ProductApi/GetById";
    public static string CreateProduct { get; set; } = "ProductApi/Create";
    public static string UpdateProduct { get; set; } = "ProductApi/Update";
    public static string DeleteProduct { get; set; } = "ProductApi/Delete";

}
