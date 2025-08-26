using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MagnakomDemoApi.Models;

public class Product
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }  // MongoDB ObjectId as string

    [Required, StringLength(100)]
    public string Name { get; set; } = default!;

    [Range(0, double.MaxValue)]
    public double Price { get; set; }

    public string? Category { get; set; }
}
