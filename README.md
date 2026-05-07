# Venmito

**Name:** Hiram Meléndez Yambó  
**Email:** hmelendezyambo@hotmail.com

---

## Description

Venmito is a web-based data management and analytics platform built with **ASP.NET Core MVC (.NET 10)**. It serves as a centralized hub for visualizing and managing data across four core domains: **People**, **Promotions**, **Transactions**, and **Transfers**.

On startup, the application ingests raw data from multiple file formats (JSON, YAML, CSV, XML), merges and transforms the data into a single unified JSON data source, and serves it through a clean, responsive UI.

---

## Technologies Used

| Technology | Purpose |
|---|---|
| ASP.NET Core MVC (.NET 10) | Web framework and server-side rendering |
| Razor Views (`.cshtml`) | HTML templating and UI |
| Bootstrap 5 + Bootstrap Icons | Responsive layout and iconography |
| jQuery / DataTables | Client-side table interaction and filtering |
| CsvHelper | CSV file parsing and mapping |
| YamlDotNet | YAML file deserialization |
| System.Text.Json | JSON serialization/deserialization |
| System.Xml.Linq (XDocument) | XML file parsing |
| Ganss.Xss (HtmlSanitizer) | XSS input sanitization |

---

## Design Decisions

- **Multi-format ETL on startup:** Raw data files (`.json`, `.yml`, `.csv`, `.xml`) are loaded, transformed, and merged into a single canonical JSON file at application startup. Subsequent runs skip this step if the transformed file already exists, keeping startup fast.
- **Centralized JSON data source:** All controllers read from the single transformed JSON file via a singleton `IJsonService`, avoiding repeated file I/O and keeping data access consistent.
- **Service extensions:** Data transformation and DI registration are organized into extension methods (`Services.cs`, `EndpointExtensions.cs`) to keep `Program.cs` clean and readable.
- **XSS protection:** A custom `[Sanitize]` attribute backed by `HtmlSanitizer` is applied to model inputs to prevent cross-site scripting.
- **Insights controller:** A single `InsightsController` handles analytics views for multiple entities (stores, people, promotions, transfers) using a route parameter, reducing controller duplication.

---

## How to Run

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Visual Studio 2022/2026 **or** the `dotnet` CLI

### Steps

1. **Clone the repository:**
   ```bash
   git clone https://dev.azure.com/hmelendezyambocloud/CodingTraining/_git/venmito
   cd venmito
   ```

2. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

3. **Place raw data files** in the `Data/Raw/` folder inside the project output directory (they are copied automatically on build if present in the project):
   - `people.json`
   - `people.yml`
   - `promotions.csv`
   - `transactions.xml`
   - `transfers.csv`

4. **Run the application:**
   ```bash
   dotnet run --project venmito/venmito.csproj
   ```

5. **Open your browser** and navigate to `https://localhost:{port}` (the port is printed in the terminal on startup).

### Running in Visual Studio

1. Open `venmito.sln` in Visual Studio.
2. Set `venmito` as the startup project.
3. Press **F5** to build and run with the debugger, or **Ctrl+F5** to run without.

---

## API Reference

All endpoints are read-only (`GET`) and return JSON. The base URL is `https://localhost:{port}`.

---

### `GET /api/venmito`

Returns all data combined in a single response.

**Response body:**
```json
{
  "people":       [ ...Person[] ],
  "promotions":   [ ...Promotion[] ],
  "transactions": [ ...Transaction[] ],
  "transfers":    [ ...Transfer[] ]
}
```

---

### `GET /api/venmito/people`

Returns all people.

**Response body:** `Person[]`

| Field | Type | Description |
|---|---|---|
| `id` | `int` | Unique person identifier |
| `first_name` | `string` | First name |
| `last_name` | `string` | Last name |
| `telephone` | `string` | Normalized phone number |
| `email` | `string` | Email address |
| `devices` | `string[]` | List of owned devices |
| `location` | `object` | `{ city, country }` |
| `dob` | `string (ISO 8601)` | Date of birth |

---

### `GET /api/venmito/promotions`

Returns all promotions.

**Response body:** `Promotion[]`

| Field | Type | Description |
|---|---|---|
| `id` | `int` | Unique promotion identifier |
| `clientEmail` | `string` | Email of the targeted client |
| `phoneNumber` | `string` | Phone number of the targeted client |
| `brand` | `string` | Promoted brand name |
| `responded` | `bool` | Whether the client responded to the promotion |
| `date` | `string (ISO 8601) \| null` | Date of the promotion |

---

### `GET /api/venmito/transactions`

Returns all transactions.

**Response body:** `Transaction[]`

| Field | Type | Description |
|---|---|---|
| `id` | `int` | Unique transaction identifier |
| `phoneNumber` | `string` | Phone number of the buyer |
| `storeName` | `string` | Name of the store |
| `date` | `string (ISO 8601)` | Transaction date |
| `items` | `Item[]` | Line items purchased |

**`Item` object:**

| Field | Type | Description |
|---|---|---|
| `name` | `string` | Item name |
| `price` | `decimal` | Total price for this line |
| `pricePerItem` | `decimal` | Unit price |
| `quantity` | `int` | Quantity purchased |

---

### `GET /api/venmito/transfers`

Returns all transfers.

**Response body:** `Transfer[]`

| Field | Type | Description |
|---|---|---|
| `senderId` | `int` | ID of the person sending funds |
| `recipientId` | `int` | ID of the person receiving funds |
| `amount` | `decimal` | Amount transferred |
| `date` | `string (ISO 8601) \| null` | Transfer date |

---

## Project Structure

```
venmito/
├── Classes/            # Domain models (Person, Promotion, Transaction, Transfer)
├── Controllers/        # MVC controllers for each domain + Insights
├── Converters/         # CsvHelper maps and custom type converters
├── Extensions/         # Service registration and endpoint extensions
├── Helpers/            # File transform, JSON, HTML sanitizer helpers
├── Interfaces/         # Service abstractions
├── Models/             # View models for each feature area
├── Services/           # JsonService implementation
├── Views/              # Razor views organized by controller
├── wwwroot/            # Static assets (CSS, JS, Bootstrap)
├── Data/Raw/           # Raw input data files (JSON, YAML, CSV, XML)
└── Program.cs          # Application entry point
```
