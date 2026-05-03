# Hotel Booking System - ASP.NET Core MVC Application

## Project Overview
A comprehensive hotel booking management system built with ASP.NET Core MVC, featuring complete hotel management, room booking functionality, customer management, and a responsive web interface. The system supports the full booking lifecycle from hotel search to booking confirmation and management.

## Technologies Used

### Core Framework
- **ASP.NET Core 8.0 MVC** - Web application framework
- **C# .NET 8.0** - Programming language and runtime
- **Entity Framework Core 9.0.9** - Object-Relational Mapping (ORM)

### Database Technologies
- **SQLite** - Primary database engine for development
- **SQL Server** - Alternative database support
- **Code First Migrations** - Database schema management
- **LINQ** - Database querying

### Frontend Technologies
- **Razor Pages** - Server-side rendering
- **Bootstrap 5** - Responsive CSS framework
- **Font Awesome** - Icon library
- **jQuery** - Client-side scripting
- **HTML5/CSS3** - Modern web standards

## Domain Models & Database Schema

### Core Entities
1. **Hotel**
   - Properties: Name, Address, City, Country, Description, StarRating, PhoneNumber, Email, ImageUrl
   - Relationships: One-to-Many with Rooms

2. **Room**
   - Properties: RoomNumber, IsAvailable, Notes
   - Relationships: Many-to-One with Hotel, Many-to-One with RoomType, One-to-Many with Bookings

3. **RoomType**
   - Properties: Name, Description, MaxOccupancy, BasePricePerNight
   - Relationships: One-to-Many with Rooms

4. **Booking**
   - Properties: BookingDate, CheckInDate, CheckOutDate, NumberOfGuests, TotalAmount, Status, SpecialRequests
   - Relationships: Many-to-One with Room, Many-to-One with Customer

5. **Customer**
   - Properties: FirstName, LastName, Email, PhoneNumber, Address
   - Relationships: One-to-Many with Bookings

## Key Features & Functionality

### Hotel Management
- **Hotel Search**: City-based search with autocomplete
- **Hotel Listing**: Comprehensive hotel directory with ratings
- **Hotel Details**: Detailed hotel information with image galleries
- **Room Availability**: Real-time room availability checking

### Booking System
- **Room Selection**: Interactive room browsing and selection
- **Date Selection**: Calendar-based check-in/check-out selection
- **Guest Management**: Multi-guest booking support
- **Booking Creation**: Complete booking form with validation
- **Booking Confirmation**: Email-based booking confirmations

### Customer Features
- **Booking Management**: Customer booking history and management
- **Booking Search**: Email-based booking lookup
- **Booking Modification**: Update and cancellation capabilities
- **Customer Information**: Personal information management

### Administrative Features
- **Booking Status Management**: Confirmed, Pending, Cancelled status tracking
- **Revenue Tracking**: Booking amount calculations
- **Availability Management**: Room availability control
- **Customer Data**: Customer relationship management

## Architecture & Design Patterns

### MVC Architecture
- **Controllers**: Business logic and request handling
- **Models**: Data entities and business logic
- **Views**: User interface and presentation logic
- **ViewModels**: Data transfer objects for complex views

### Repository Pattern (via Entity Framework)
- **DbContext**: Database access abstraction
- **CRUD Operations**: Create, Read, Update, Delete operations
- **Query Optimization**: Efficient database querying
- **Transaction Management**: Data consistency and integrity

### Key Controllers
1. **HomeController**: Main navigation and featured content
2. **HotelsController**: Hotel management and room viewing
3. **BookingsController**: Booking creation and management
4. **Shared Components**: Layout and navigation management

## Database Design & Relationships

### Entity Relationships
- **Hotel → Rooms**: One-to-Many (A hotel has many rooms)
- **RoomType → Rooms**: One-to-Many (A room type has many rooms)
- **Room → Bookings**: One-to-Many (A room can have many bookings)
- **Customer → Bookings**: One-to-Many (A customer can have many bookings)

### Data Integrity
- **Foreign Key Constraints**: Referential integrity
- **Validation Attributes**: Model-level validation
- **Business Rules**: Booking date validation and availability checking
- **Cascade Operations**: Related data management

## Key Methods & Business Logic

### Booking Logic
- CreateBookingAsync(): Process new booking creation
- IsRoomAvailable(): Check room availability for date range
- CalculateTotalAmount(): Compute booking costs
- GenerateBookingReference(): Unique booking identifier
- ValidateBookingDates(): Date validation and business rules
```

### Search & Filtering
- **Hotel Search**: City-based filtering with autocomplete
- **Availability Search**: Date-range room availability
- **Booking Lookup**: Customer booking retrieval
- **Advanced Filtering**: Multi-criteria search capabilities

### Data Management
- **Async Operations**: Non-blocking database operations
- **LINQ Queries**: Complex data retrieval
- **Include Operations**: Eager loading of related data
- **Pagination**: Large dataset management

## User Interface Components

### Responsive Design
- **Mobile-First**: Optimized for mobile devices
- **Bootstrap Grid**: Flexible layout system
- **Component Cards**: Modern card-based UI
- **Navigation**: Intuitive navigation structure

### Interactive Features
- **Autocomplete**: City search suggestions
- **Date Pickers**: Calendar-based date selection
- **Form Validation**: Client and server-side validation
- **Modal Dialogs**: Booking confirmation and cancellation
- **Image Galleries**: Hotel image visualization

### User Experience
- **Loading States**: Visual feedback during operations
- **Error Handling**: User-friendly error messages
- **Success Notifications**: Booking confirmation messages
- **Breadcrumb Navigation**: Clear navigation paths

## View Models & Data Transfer

### Specialized ViewModels
- **CreateBookingViewModel**: Booking creation form data
- **BookingDetailsViewModel**: Detailed booking information
- **HotelRoomsViewModel**: Hotel room availability display
- **BookingManagementViewModel**: Customer booking management

### Data Validation
- **Model Validation**: Data annotation attributes
- **Custom Validation**: Business rule validation
- **Client Validation**: JavaScript form validation
- **Server Validation**: Model state validation

## Security & Validation Features
- **Anti-Forgery Tokens**: CSRF protection
- **Input Validation**: XSS prevention
- **Data Sanitization**: Safe data handling
- **Email Validation**: Proper email format checking
- **Date Validation**: Logical date range checking

## Project Structure
```
HotelBookingSystem/
├── Controllers/          # MVC Controllers
├── Models/              # Entity models and ViewModels
├── Views/               # Razor view templates
├── Migrations/          # EF Core database migrations
├── wwwroot/            # Static files (CSS, JS, images)
├── appsettings.json    # Configuration files
└── Program.cs          # Application entry point and DI setup
```

## Business Rules & Logic
- **Booking Dates**: Check-out must be after check-in
- **Room Availability**: Prevent double-booking
- **Guest Limits**: Respect room occupancy limits
- **Pricing Calculation**: Dynamic pricing based on duration
- **Cancellation Policy**: Time-based cancellation rules