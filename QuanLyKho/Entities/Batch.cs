using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;
using QuanLyKho.Data;
namespace QuanLyKho.Entities
{
    [Table("Batches")]
    [Index(nameof(BatchNumber), IsUnique = true, Name = "IX_Batches_BatchNumber")]
    public class Batch : BaseEntity
    {
        [Required]
        [ForeignKey("Product")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Số lô không được để trống")]
        [MaxLength(50, ErrorMessage = "Số lô không quá 50 ký tự")]
        public string BatchNumber { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? SupplierBatchNumber { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Ngày sản xuất")]
        public DateTime? ManufacturingDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Ngày hết hạn")]
        public DateTime? ExpiryDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime ReceivedDate { get; set; }

        [ForeignKey("Supplier")]
        public int? SupplierId { get; set; }

        [MaxLength(50)]
        public string QualityStatus { get; set; } = "Good";

        [MaxLength(500)]
        public string? Notes { get; set; }

        // Navigation properties
        public virtual Product? Product { get; set; }
        public virtual Supplier? Supplier { get; set; }
        public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
    }


public static class BatchEndpoints
{
	public static void MapBatchEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Batch").WithTags(nameof(Batch));

        group.MapGet("/", async (WarehouseDbContext db) =>
        {
            return await db.Batches.ToListAsync();
        })
        .WithName("GetAllBatches")
        .WithOpenApi();

        group.MapGet("/{id}", async Task<Results<Ok<Batch>, NotFound>> (int id, WarehouseDbContext db) =>
        {
            return await db.Batches.AsNoTracking()
                .FirstOrDefaultAsync(model => model.Id == id)
                is Batch model
                    ? TypedResults.Ok(model)
                    : TypedResults.NotFound();
        })
        .WithName("GetBatchById")
        .WithOpenApi();

        group.MapPut("/{id}", async Task<Results<Ok, NotFound>> (int id, Batch batch, WarehouseDbContext db) =>
        {
            var affected = await db.Batches
                .Where(model => model.Id == id)
                .ExecuteUpdateAsync(setters => setters
                  .SetProperty(m => m.ProductId, batch.ProductId)
                  .SetProperty(m => m.BatchNumber, batch.BatchNumber)
                  .SetProperty(m => m.SupplierBatchNumber, batch.SupplierBatchNumber)
                  .SetProperty(m => m.ManufacturingDate, batch.ManufacturingDate)
                  .SetProperty(m => m.ExpiryDate, batch.ExpiryDate)
                  .SetProperty(m => m.ReceivedDate, batch.ReceivedDate)
                  .SetProperty(m => m.SupplierId, batch.SupplierId)
                  .SetProperty(m => m.QualityStatus, batch.QualityStatus)
                  .SetProperty(m => m.Notes, batch.Notes)
                  .SetProperty(m => m.Id, batch.Id)
                  .SetProperty(m => m.CreatedAt, batch.CreatedAt)
                  .SetProperty(m => m.CreatedBy, batch.CreatedBy)
                  .SetProperty(m => m.UpdatedAt, batch.UpdatedAt)
                  .SetProperty(m => m.UpdatedBy, batch.UpdatedBy)
                  .SetProperty(m => m.IsDeleted, batch.IsDeleted)
                  .SetProperty(m => m.DeletedAt, batch.DeletedAt)
                  );
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("UpdateBatch")
        .WithOpenApi();

        group.MapPost("/", async (Batch batch, WarehouseDbContext db) =>
        {
            db.Batches.Add(batch);
            await db.SaveChangesAsync();
            return TypedResults.Created($"/api/Batch/{batch.Id}",batch);
        })
        .WithName("CreateBatch")
        .WithOpenApi();

        group.MapDelete("/{id}", async Task<Results<Ok, NotFound>> (int id, WarehouseDbContext db) =>
        {
            var affected = await db.Batches
                .Where(model => model.Id == id)
                .ExecuteDeleteAsync();
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("DeleteBatch")
        .WithOpenApi();
    }
}}