using FastXBusBooking.Models;
using Microsoft.EntityFrameworkCore;

namespace FastXBusBooking.Contexts
{
    public class FastXDbContext : DbContext
    {
        public FastXDbContext(DbContextOptions<FastXDbContext> options)
            : base(options)
        {
        }

        // Master Tables
        public DbSet<UserRoleMaster> UserRoleMasters { get; set; }
        public DbSet<BusTypeMaster> BusTypeMasters { get; set; }
        public DbSet<AmenityMaster> AmenityMasters { get; set; }
        public DbSet<LocationMaster> LocationMasters { get; set; }
        public DbSet<PaymentMethodMaster> PaymentMethodMasters { get; set; }
        public DbSet<BookingStatusMaster> BookingStatusMasters { get; set; }
        public DbSet<PaymentStatusMaster> PaymentStatusMasters { get; set; }

        // Core Tables
        public DbSet<User> Users { get; set; }
        public DbSet<BusOperator> BusOperators { get; set; }
        public DbSet<Bus> Buses { get; set; }
        public DbSet<BusAmenity> BusAmenities { get; set; }
        public DbSet<BusRoute> BusRoutes { get; set; }
        public DbSet<Schedule> Schedules { get; set; }
        public DbSet<Seat> Seats { get; set; }

        // Transaction Tables
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<BookingDetail> BookingDetails { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<BookingCancellation> BookingCancellations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Primary Keys
            modelBuilder.Entity<UserRoleMaster>().HasKey(e => e.RoleId);
            modelBuilder.Entity<BusTypeMaster>().HasKey(e => e.BusTypeId);
            modelBuilder.Entity<AmenityMaster>().HasKey(e => e.AmenityId);
            modelBuilder.Entity<LocationMaster>().HasKey(e => e.LocationId);
            modelBuilder.Entity<PaymentMethodMaster>().HasKey(e => e.PaymentMethodId);
            modelBuilder.Entity<BookingStatusMaster>().HasKey(e => e.StatusId);
            modelBuilder.Entity<PaymentStatusMaster>().HasKey(e => e.PaymentStatusId);
            modelBuilder.Entity<User>().HasKey(e => e.UserId);
            modelBuilder.Entity<BusOperator>().HasKey(e => e.OperatorId);
            modelBuilder.Entity<Bus>().HasKey(e => e.BusId);
            modelBuilder.Entity<BusAmenity>().HasKey(e => e.BusAmenityId);
            modelBuilder.Entity<BusRoute>().HasKey(e => e.RouteId);
            modelBuilder.Entity<Schedule>().HasKey(e => e.ScheduleId);
            modelBuilder.Entity<Seat>().HasKey(e => e.SeatId);
            modelBuilder.Entity<Booking>().HasKey(e => e.BookingId);
            modelBuilder.Entity<BookingDetail>().HasKey(e => e.BookingDetailId);
            modelBuilder.Entity<Payment>().HasKey(e => e.PaymentId);
            modelBuilder.Entity<BookingCancellation>().HasKey(e => e.CancellationId);

            //modelBuilder.Entity<BusOperator>()
            //.HasOne(bo => bo.User)
            //.WithMany()
            //.HasForeignKey(bo => bo.UserId)
            //.OnDelete(DeleteBehavior.Restrict);
          

            modelBuilder.Entity<Booking>()
    .HasOne(b => b.Payment)
    .WithOne(p => p.Booking)
    .HasForeignKey<Payment>(p => p.BookingId)
    .IsRequired();

            // Booking
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.User)
                .WithMany()
                .HasForeignKey(b => b.UserId);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Schedule)
                .WithMany()
                .HasForeignKey(b => b.ScheduleId);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.BookingStatus)
                .WithMany()
                .HasForeignKey(b => b.BookingStatusId);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.PaymentStatus)
                .WithMany()
                .HasForeignKey(b => b.PaymentStatusId);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.PaymentMethod)
                .WithMany()
                .HasForeignKey(b => b.PaymentMethodId);

            // BookingDetail
            modelBuilder.Entity<BookingDetail>()
             .HasOne(bd => bd.Booking)
             .WithMany(b => b.BookingDetails)
             .HasForeignKey(bd => bd.BookingId)
             .OnDelete(DeleteBehavior.Restrict);
            

            modelBuilder.Entity<BookingDetail>()
                .HasOne(bd => bd.Seat)
                .WithMany()
                .HasForeignKey(bd => bd.SeatId);

            // Payment
            //modelBuilder.Entity<Payment>()
            //.HasOne(p => p.Booking)
            //.WithMany()
            //.HasForeignKey(p => p.BookingId)
            //.OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.PaymentMethod)
                .WithMany()
                .HasForeignKey(p => p.PaymentMethodId);

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.PaymentStatus)
                .WithMany()
                .HasForeignKey(p => p.PaymentStatusId);

            // BookingCancellation
            modelBuilder.Entity<BookingCancellation>()
            .HasOne(c => c.Booking)
            .WithMany()
            .HasForeignKey(c => c.BookingId)
            .OnDelete(DeleteBehavior.Restrict);

            // Schedule
            modelBuilder.Entity<Schedule>()
                .HasOne(s => s.Bus)
                .WithMany()
                .HasForeignKey(s => s.BusId);

            modelBuilder.Entity<Schedule>()
                .HasOne(s => s.Route)
                .WithMany()
                .HasForeignKey(s => s.RouteId);

            // BusRoute
            modelBuilder.Entity<BusRoute>()
                .HasOne(r => r.Origin)
                .WithMany()
                .HasForeignKey(r => r.OriginId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BusRoute>()
                .HasOne(r => r.Destination)
                .WithMany()
                .HasForeignKey(r => r.DestinationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Bus
            modelBuilder.Entity<Bus>()
                .HasOne(b => b.Operator)
                .WithMany()
                .HasForeignKey(b => b.OperatorId);

            modelBuilder.Entity<Bus>()
                .HasOne(b => b.BusType)
                .WithMany()
                .HasForeignKey(b => b.BusTypeId);

            // Seat
            modelBuilder.Entity<Seat>()
                .HasOne(s => s.Bus)
                .WithMany()
                .HasForeignKey(s => s.BusId);

            // BusAmenity
            modelBuilder.Entity<BusAmenity>()
                .HasOne(ba => ba.Bus)
                .WithMany()
                .HasForeignKey(ba => ba.BusId);

            modelBuilder.Entity<BusAmenity>()
                .HasOne(ba => ba.Amenity)
                .WithMany()
                .HasForeignKey(ba => ba.AmenityId);

            //values seeding for the master tables
            modelBuilder.Entity<UserRoleMaster>().HasData(
            new UserRoleMaster { RoleId = 1, RoleName = "Admin" },
            new UserRoleMaster { RoleId = 2, RoleName = "BusOperator" },
            new UserRoleMaster { RoleId = 3, RoleName = "Customer" }
);

            // Bus Types
            modelBuilder.Entity<BusTypeMaster>().HasData(
                new BusTypeMaster { BusTypeId = 1, TypeName = "Seater" },
                new BusTypeMaster { BusTypeId = 2, TypeName = "Sleeper" },
                new BusTypeMaster { BusTypeId = 3, TypeName = "AC Seater" },
                new BusTypeMaster { BusTypeId = 4, TypeName = "AC Sleeper" }
            );

            // Amenities
            modelBuilder.Entity<AmenityMaster>().HasData(
                new AmenityMaster { AmenityId = 1, AmenityName = "WiFi", IsActive = true },
                new AmenityMaster { AmenityId = 2, AmenityName = "Charging Point", IsActive = true },
                new AmenityMaster { AmenityId = 3, AmenityName = "Blanket", IsActive = true },
                new AmenityMaster { AmenityId = 4, AmenityName = "Water Bottle", IsActive = true },
                new AmenityMaster { AmenityId = 5, AmenityName = "Pillow", IsActive = true },
                new AmenityMaster { AmenityId = 6, AmenityName = "TV/Entertainment", IsActive = true }



            );

            // Payment Methods
            modelBuilder.Entity<PaymentMethodMaster>().HasData(
                new PaymentMethodMaster { PaymentMethodId = 1, MethodName = "UPI" },
                new PaymentMethodMaster { PaymentMethodId = 2, MethodName = "Credit Card" },
                new PaymentMethodMaster { PaymentMethodId = 3, MethodName = "Debit Card" },
                new PaymentMethodMaster { PaymentMethodId = 4, MethodName = "Net Banking" }
            );

            // Booking Status
            modelBuilder.Entity<BookingStatusMaster>().HasData(
                new BookingStatusMaster { StatusId = 1, StatusName = "Booked" },
                new BookingStatusMaster { StatusId = 2, StatusName = "Cancelled" }
            );

            // Payment Status
            modelBuilder.Entity<PaymentStatusMaster>().HasData(
                new PaymentStatusMaster { PaymentStatusId = 1, StatusName = "Pending" },
                new PaymentStatusMaster { PaymentStatusId = 2, StatusName = "Paid" },
                new PaymentStatusMaster { PaymentStatusId = 3, StatusName = "Failed" }
            );

            // Location Masters
            modelBuilder.Entity<LocationMaster>().HasData(
                new LocationMaster { LocationId = 1, CityName = "Chennai", State = "Tamil Nadu", Pincode = "600001" },
                new LocationMaster { LocationId = 2, CityName = "Bangalore", State = "Karnataka", Pincode = "560001" },
                new LocationMaster { LocationId = 3, CityName = "Hyderabad", State = "Telangana", Pincode = "500001" }
            );
        }
    }
}
