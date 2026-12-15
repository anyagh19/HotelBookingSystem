# Hotel Room Booking System

A hotel room booking application built with C#, ASP.NET Core MVC, ASP.NET Core Web API, Entity Framework Core, and SQL Server.

> Before submitting, replace placeholders and verify every feature, route, and setup instruction against your final source code.

## Technology Stack

- C#
- ASP.NET Core MVC and Web API
- Entity Framework Core
- SQL Server
- Razor Views, HTML, CSS, JavaScript, Bootstrap

## Data Model

The supplied entity classes define these tables:

- `Users`
- `Authentications`
- `Hotels`
- `Rooms`
- `Bookings`

The corresponding SQL script and ER diagram are in `database/`.

### Enum values

| Enum | Value | Meaning |
|---|---:|---|
| Role | 0 | Admin |
| Role | 1 | User |
| RoomType | 1 | Standard |
| RoomType | 2 | AC |
| RoomType | 3 | NonAC |
| RoomType | 4 | Deluxe |
| RoomType | 5 | Suite |
| BookingStatus | 1 | Pending |
| BookingStatus | 2 | Confirmed |
| BookingStatus | 3 | Cancelled |
| BookingStatus | 4 | Completed |

## Project Structure

```text
HotelBookingSystem/
├── <YOUR_SOLUTION_AND_SOURCE_CODE>
├── database/
│   ├── HotelBookingDB.bak
│   ├── HotelBookingDB.sql
│   └── ER-Diagram.png
├── screenshots/
│   ├── desktop/
│   └── mobile/
├── AI_TOOLS_USED.md
└── README.md
```

## Features

Document only features that are implemented in your submitted version. Based on the development scope, these may include:

- User registration and login.
- Hotel search and hotel details.
- Room listing and availability checking.
- Room booking and booking confirmation.
- Personal booking history and cancellation.
- Administrative hotel booking information.
- Role-based authorization.

## Database Setup

1. Install SQL Server and SQL Server Management Studio (SSMS).
2. Open `database/HotelBookingDB.sql` in SSMS and execute it, **or** restore `database/HotelBookingDB.bak`.
3. Update the `DefaultConnection` string in `appsettings.json` to point to your SQL Server instance.
4. If your project uses EF Core migrations, ensure the schema matches the migrations and use `Update-Database` as appropriate.

Example connection string (replace the server name):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=<SQL_SERVER_INSTANCE>;Database=HotelBookingDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**Important:** The supplied SQL script is derived from the entity classes shared for documentation. Verify it against your actual `DbContext`, Fluent API configuration, and EF Core migrations before using it as the authoritative database deployment script. Its sample records are illustrative and do not create working login credentials.

## Run the Application

1. Open the `.sln` file in Visual Studio.
2. Configure the SQL Server connection string.
3. Restore NuGet packages.
4. Build the solution.
5. Apply migrations or restore the database.
6. Set the web project as startup project and run it.

CLI alternative:

```bash
dotnet restore
dotnet build
dotnet run --project <PATH_TO_WEB_PROJECT.csproj>
```

## API Endpoints

Verify these routes against the final controllers before submission. The booking routes below were identified during development:

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/Booking/BookRoom` | Book a room |
| GET | `/api/Booking/MyBookings` | Current user's bookings |
| GET | `/api/Booking/Details/{id}` | Booking details |
| PUT | `/api/Booking/Cancel/{id}` | Cancel a booking |
| GET | `/api/Booking/CheckAvailability` | Check room availability |
| GET | `/api/Booking/Hotel/{hotelId}` | Hotel bookings |
| GET | `/api/Booking/Hotel/{hotelId}/Summary` | Hotel booking summary |

## Test Credentials

| Role | Email | Password |
|---|---|---|
| Admin | `<ADMIN_TEST_EMAIL>` | `<ADMIN_TEST_PASSWORD>` |
| User | `<USER_TEST_EMAIL>` | `<USER_TEST_PASSWORD>` |

Replace these with working test-only accounts. Do not publish production credentials.

## Screenshots

Add actual application screenshots to `screenshots/desktop/` and `screenshots/mobile/`. Suggested screens:

- Home
- Login and registration
- Hotel search results
- Hotel details / room list
- Booking form
- Booking confirmation
- My bookings
- Admin booking view

## Testing

Record actual test results before submission:

| Test | Result |
|---|---|
| Registration and login | `<PASS / FAIL / NOT TESTED>` |
| Hotel search | `<PASS / FAIL / NOT TESTED>` |
| Room availability | `<PASS / FAIL / NOT TESTED>` |
| Successful booking | `<PASS / FAIL / NOT TESTED>` |
| Overlapping booking prevention | `<PASS / FAIL / NOT TESTED>` |
| Invalid date validation | `<PASS / FAIL / NOT TESTED>` |
| Booking history | `<PASS / FAIL / NOT TESTED>` |
| Cancellation | `<PASS / FAIL / NOT TESTED>` |
| Role restrictions | `<PASS / FAIL / NOT TESTED>` |
| Responsive layouts | `<PASS / FAIL / NOT TESTED>` |

## Known Issues / Incomplete Features

`<LIST_KNOWN_ISSUES_OR_STATE_NONE_IF_VERIFIED>`

## Future Enhancements

Possible future improvements include payment integration, email notifications, hotel reviews, advanced filtering, and invoice generation.

## AI Assistance

See [AI_TOOLS_USED.md](AI_TOOLS_USED.md) for the tools used, example prompts, and developer verification.

## Author

- Name: `<YOUR_FULL_NAME>`
- Email: `<YOUR_EMAIL>`
