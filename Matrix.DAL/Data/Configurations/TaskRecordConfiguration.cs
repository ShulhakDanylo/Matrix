using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Matrix.DAL.Entities;

namespace Matrix.DAL.Data.Configurations;

public class TaskRecordConfiguration : IEntityTypeConfiguration<TaskRecord>
{
    public void Configure(EntityTypeBuilder<TaskRecord> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.Status)
            .IsRequired();

        builder.Property(x => x.Description);

        builder.Property(x => x.CoefficientsJson)
            .IsRequired();

        builder.Property(x => x.ConstantsJson)
            .IsRequired();

        builder.Property(x => x.ResultJson);

        builder.Property(x => x.ErrorMessage);
        
        builder.Property(x => x.CreatedAt)
            .ValueGeneratedOnAdd()
            .IsRequired();

        builder.Property(x => x.CompletedAt);
        
        builder.Property(x => x.UserId)
            .IsRequired();

        builder.Property(x => x.PortName);
            
        builder.HasOne(x => x.User)
            .WithMany(x => x.TaskRecords)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}