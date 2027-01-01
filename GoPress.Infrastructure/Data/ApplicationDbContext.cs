using GoPress.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoPress.Infrastructure.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options ) :base(options)
        {
            
        }

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<CustomerProfile> CustomerProfiles { get; set; }
        public DbSet<DeliveryBoyProfile> DeliveryBoyProfiles { get; set; }
        public DbSet<ShopOwnerProfile> ShopOwnerProfiles { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<ClothType> ClothTypes { get; set; }

        public DbSet<ShopOwnerClothPrice> ShopOwnerClothPrices { get; set; }    

        public DbSet<SupportMessage> SupportMessages { get; set; }
        public DbSet <SupportTicket> SupportTickets { get; set; }


        public DbSet<OrderDeliveryotp> OrderDeliveryotps { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User -> CustomerProfile
            modelBuilder.Entity<CustomerProfile>()
                .HasOne(x => x.User)
                .WithOne(x => x.CustomerProfile)
                .HasForeignKey<CustomerProfile>(x => x.UserId);

            // User -> DeliveryBoyProfile
            modelBuilder.Entity<DeliveryBoyProfile>()
                .HasOne(x => x.User)
                .WithOne(x => x.DeliveryBoyProfile)
                .HasForeignKey<DeliveryBoyProfile>(x => x.UserId);

            // User -> ShopOwnerProfile
            modelBuilder.Entity<ShopOwnerProfile>()
                .HasOne(x => x.User)
                .WithOne(x => x.ShopOwnerProfile)
                .HasForeignKey<ShopOwnerProfile>(x => x.UserId);

            // User -> RefreshTokens
            modelBuilder.Entity<RefreshToken>()
                .HasOne(x => x.User)
                .WithMany(x => x.RefreshTokens)
                .HasForeignKey(x => x.UserId);

            // CUSTOMER -> ORDERS
            modelBuilder.Entity<Order>()
                .HasOne(x => x.Customer)
                .WithMany(x => x.CustomerOrders)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // SHOP OWNER -> ORDERS
            modelBuilder.Entity<Order>()
                .HasOne(x => x.ShopOwner)
                .WithMany(x => x.ShopOwnerOrders)
                .HasForeignKey(x => x.ShopOwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            // DELIVERY BOY -> ORDERS
            modelBuilder.Entity<Order>()
                .HasOne(x => x.DeliveryBoy)
                .WithMany(x => x.DeliveryBoyOrders)
                .HasForeignKey(x => x.DeliveryBoyId)
                .OnDelete(DeleteBehavior.Restrict);

            // ORDER -> ORDER ITEMS
            modelBuilder.Entity<OrderItem>()
                .HasOne(x => x.Order)
                .WithMany(x => x.OrderItems)
                .HasForeignKey(x => x.OrderId);

            //CLOTHTYPE -> ORDERITEM
            modelBuilder.Entity<OrderItem>()
                .HasOne(x => x.ClothType)
                .WithMany()
                .HasForeignKey(x => x.ClothTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // ShopOwner -> Cloth Prices

            modelBuilder.Entity<ShopOwnerClothPrice>()
                .HasOne(x => x.ShopOwner)
                .WithMany(x => x.ShopOwnerClothPrices)
                .HasForeignKey(x => x.ShopOwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            // ClothType -> ShopOwner Prices

            modelBuilder.Entity<ShopOwnerClothPrice>()
                .HasOne(x => x.ClothType)
                .WithMany(x => x.ShopOwnerClothPrices)
                .HasForeignKey(x => x.ClothTypeId)
                .OnDelete(DeleteBehavior.Restrict);


            //to fixt isdeleted proper
            modelBuilder.Entity<ClothType>()
                .Property(x => x.IsDeleted)
                .HasDefaultValue(false);

            modelBuilder.Entity<ClothType>()
                .Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");


            //No store type was specified for decimal property
            modelBuilder.Entity<Order>()
                .Property(x => x.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(x => x.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(x => x.TotalPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ShopOwnerClothPrice>()
                .Property(x => x.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ShopOwnerProfile>()
                .Property(x => x.MinimumOrderAmount)
                .HasPrecision(18, 2);

            // ==========================
            // INDEXES
            // ==========================

            // User login lookup
            modelBuilder.Entity<ApplicationUser>()
                .HasIndex(x => x.Email)
                .IsUnique();

            // Refresh token lookup
            modelBuilder.Entity<RefreshToken>()
                .HasIndex(x => x.Token)
                .IsUnique();

            // Orders by customer        
            modelBuilder.Entity<Order>()
                .HasIndex(x => x.CustomerId);

            // Orders by shop owner
            modelBuilder.Entity<Order>()
                .HasIndex(x => x.ShopOwnerId);

            // Orders by delivery boy
            modelBuilder.Entity<Order>()
                .HasIndex(x => x.DeliveryBoyId);

            // Order items by order
            modelBuilder.Entity<OrderItem>()
                .HasIndex(x => x.OrderId);

            // cloth type name 
            modelBuilder.Entity<ClothType>()
                .HasIndex(x => x.Name)
                .IsUnique();

            // shopowner and cloth type  /prevenht from /Shirt ₹10/ Shirt ₹20 / by same shop owner
            modelBuilder.Entity<ShopOwnerClothPrice>()
                .HasIndex(x => new
              {
                  x.ShopOwnerId,
                  x.ClothTypeId
             })
              .IsUnique();


            // ==========================
            // SUPPORT TICKET RELATIONSHIPS
            // ==========================

            // Order -> SupportTickets (One-to-Many)
            modelBuilder.Entity<SupportTicket>()
                .HasOne(x => x.Order)
                .WithMany(x => x.SupportTickets)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Restrict);


            // Admin -> Assigned SupportTickets (One-to-Many)
            modelBuilder.Entity<SupportTicket>()
                .HasOne(x => x.AssignedAdmin)
                .WithMany(x => x.AssignedSupportTickets)
                .HasForeignKey(x => x.AssignedAdminId)
                .OnDelete(DeleteBehavior.Restrict);

            // ==========================
            // SUPPORT MESSAGE RELATIONSHIPS
            // ==========================

            // SupportTicket -> SupportMessages (One-to-Many)
            modelBuilder.Entity<SupportMessage>()
                .HasOne(x => x.SupportTicket)
                .WithMany(x => x.Messages)
                .HasForeignKey(x => x.SupportTicketId)
                .OnDelete(DeleteBehavior.Cascade);


            // ApplicationUser -> SupportMessages (One-to-Many)
            modelBuilder.Entity<SupportMessage>()
                .HasOne(x => x.Sender)
                .WithMany(x => x.SupportMessages)
                .HasForeignKey(x => x.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            // ==========================
            // SUPPORT INDEXES
            // ==========================

            // Unique Ticket Number
            modelBuilder.Entity<SupportTicket>()
                .HasIndex(x => x.TicketNumber)
                .IsUnique();

            // Tickets by Order
            modelBuilder.Entity<SupportTicket>()
                .HasIndex(x => x.OrderId);

            // Tickets by Status
            modelBuilder.Entity<SupportTicket>()
                .HasIndex(x => x.Status);

            // Tickets assigned to Admin
            modelBuilder.Entity<SupportTicket>()
                .HasIndex(x => x.AssignedAdminId);

            // Messages by Support Ticket
            modelBuilder.Entity<SupportMessage>()
                .HasIndex(x => x.SupportTicketId);

            // Messages by Sender
            modelBuilder.Entity<SupportMessage>()
                .HasIndex(x => x.SenderId);


            //SMS OTP Relationships
            modelBuilder.Entity<OrderDeliveryotp>()
                .HasOne(x => x.Order)
                .WithMany(x => x.DeliveryOtps)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
