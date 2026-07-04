using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using BookStore.Data;

#nullable disable

namespace BookStore.Migrations
{
    [DbContext(typeof(BookStoreContext))]
    partial class BookStoreContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "9.0.0")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("BookStore.Models.Author", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<string>("Name").IsRequired().HasColumnType("nvarchar(max)");
                b.HasKey("Id");
                b.ToTable("Authors");
            });

            modelBuilder.Entity("BookStore.Models.Category", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<string>("Name").IsRequired().HasColumnType("nvarchar(max)");
                b.HasKey("Id");
                b.ToTable("Categories");
            });

            modelBuilder.Entity("BookStore.Models.Customer", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<string>("Email").IsRequired().HasColumnType("nvarchar(450)");
                b.Property<string>("Name").IsRequired().HasColumnType("nvarchar(max)");
                b.HasKey("Id");
                b.HasIndex("Email").IsUnique();
                b.ToTable("Customers");
            });

            modelBuilder.Entity("BookStore.Models.Book", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<int>("AuthorId").HasColumnType("int");
                b.Property<int>("CategoryId").HasColumnType("int");
                b.Property<decimal>("Price").HasColumnType("decimal(18,2)");
                b.Property<string>("Title").IsRequired().HasColumnType("nvarchar(max)");
                b.HasKey("Id");
                b.HasIndex("AuthorId");
                b.HasIndex("CategoryId");
                b.ToTable("Books", t => t.HasCheckConstraint("CK_Book_Price", "[Price] >= 0"));
            });

            modelBuilder.Entity("BookStore.Models.Purchase", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));
                b.Property<int>("BookId").HasColumnType("int");
                b.Property<int>("CustomerId").HasColumnType("int");
                b.Property<DateTime>("Date").HasColumnType("datetime2");
                b.Property<decimal>("PriceAtPurchase").HasColumnType("decimal(18,2)");
                b.HasKey("Id");
                b.HasIndex("BookId");
                b.HasIndex("CustomerId");
                b.ToTable("Purchases");
            });

            modelBuilder.Entity("BookStore.Models.Book", b =>
            {
                b.HasOne("BookStore.Models.Author", "Author")
                    .WithMany("Books")
                    .HasForeignKey("AuthorId")
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();

                b.HasOne("BookStore.Models.Category", "Category")
                    .WithMany("Books")
                    .HasForeignKey("CategoryId")
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();

                b.Navigation("Author");
                b.Navigation("Category");
            });

            modelBuilder.Entity("BookStore.Models.Purchase", b =>
            {
                b.HasOne("BookStore.Models.Book", "Book")
                    .WithMany("Purchases")
                    .HasForeignKey("BookId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.HasOne("BookStore.Models.Customer", "Customer")
                    .WithMany("Purchases")
                    .HasForeignKey("CustomerId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.Navigation("Book");
                b.Navigation("Customer");
            });

            modelBuilder.Entity("BookStore.Models.Author", b => b.Navigation("Books"));
            modelBuilder.Entity("BookStore.Models.Category", b => b.Navigation("Books"));
            modelBuilder.Entity("BookStore.Models.Book", b => b.Navigation("Purchases"));
            modelBuilder.Entity("BookStore.Models.Customer", b => b.Navigation("Purchases"));
#pragma warning restore 612, 618
        }
    }
}
