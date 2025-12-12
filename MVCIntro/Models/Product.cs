using System.Net.Mime;
namespace MVCIntro.Models;

public class Product
{
    public string? Image {get;set;}
    public string? Name {get;set;}
    public string? Description{get;set;}
    public int Price;
    public float DiscountPrice;
    public string? Category {get;set;}
    public string? Color {get;set;}

    public Product(string? image, string? name, string? description, int price, float discountPrice, string? category, string? color)
    {
        this.Image = image;
        this.Name = name;
        this.Description = description;
        this.Price = price;
        this.DiscountPrice = discountPrice;
        this.Category = category;
        this.Color = color;
    }
}
