# Venmito

**Name:** Hiram Meléndez Yambó  
**Email:** hmelendezyambo@hotmail.com

---

## Description

Venmito is a web-based data management and analytics platform built with **ASP.NET Core MVC (.NET 10)**. It serves as a centralized hub for visualizing and managing data across four core domains: **People**, **Promotions**, **Transactions**, and **Transfers**.

On startup, the application ingests raw data from multiple file formats (JSON, YAML, CSV, XML), merges and transforms the data into a single unified JSON data source, and serves it through a clean, responsive UI.

---

## Authentication

Both the **web application** and the **REST API** require authentication before accessing any protected content.

### Allowed Emails

To sign in or obtain an API token, your email must meet **one** of the following conditions:

- The email domain contains **`xtillion`** (e.g., `user@xtillion.com`, `name@mail.xtillion.com`)
- The exact address `hmelendezyambo@hotmail.com` is used

Any other email will be rejected with an unauthorized response.

### Web Application

Use the sign-in page and enter an email that satisfies the rule above.

### REST API

Send a `POST` request to obtain a JWT bearer token:

```http
POST /api/venmito/authenticate
Content-Type: application/json

{
  "email": "user@xtillion.com"
}
```

Then pass the returned token in the `Authorization` header on all subsequent requests:

```
Authorization: Bearer <token>
```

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

| Requirement | Minimum version | Notes |
|---|---|---|
| .NET SDK | **10.0** | The full SDK is required – the runtime alone is not enough |
| Git | Any recent version | Needed to clone the repository |
| A modern browser | – | Chrome, Firefox, Edge, and Safari all work |

> **Admin / sudo is only needed during SDK installation** (and optionally for trusting the HTTPS developer certificate). Running the application itself requires no elevated privileges.

### Steps (all platforms)

1. **Install the .NET 10 SDK** – see the platform-specific guides below.

2. **Clone the repository:**
   ```bash
   git clone https://dev.azure.com/hmelendezyambocloud/CodingTraining/_git/venmito
   cd venmito
   ```
   > If the Azure DevOps repository requires authentication, you will be prompted for your Microsoft account credentials or a Personal Access Token (PAT). Generate one at <https://dev.azure.com> → User Settings → Personal Access Tokens, and paste it as the password when Git asks.

3. **Navigate into the project folder and run:**
   ```bash
   cd venmito
   dotnet run --launch-profile http
   ```
   The terminal will print a line like `Now listening on: http://localhost:5026`. Open that URL in your browser.

   > On the **first run** the application reads and transforms all raw data files and writes `Data/Transformed/VenmitoDatabase.json`. Subsequent runs skip this step and start faster.

   > **Testing / re-running the data load:**
   > - To force the ETL step to re-run without deleting any files, set `"OverrideJsonFile": true` in `appsettings.json` (default is `false`). The app will re-process all raw data and overwrite `VenmitoDatabase.json` on the next startup. Remember to set it back to `false` afterwards.
   > - Alternatively, delete `venmito/Data/Transformed/VenmitoDatabase.json` directly — the app will regenerate it automatically on the next run.

4. **To use HTTPS** (optional – see [HTTPS developer certificate](#https-developer-certificate)):
   ```bash
   dotnet run --launch-profile https
   ```

### Running in Visual Studio (Windows only)

> **Visual Studio 2026 or later is required.** The project targets **.NET 10**, which is not supported by earlier versions of Visual Studio.

1. Open `venmito.sln` in **Visual Studio 2026**.
2. Set `venmito` as the startup project.
3. Press **F5** to build and run with the debugger, or **Ctrl+F5** to run without.

### Running in VS Code (or any terminal)

If you do not have Visual Studio 2026, you can use **VS Code** or any terminal:

1. Navigate to the web project directory:
   ```bash
   cd venmito/venmito
   ```
2. Run with the HTTPS launch profile:
   ```bash
   dotnet watch run --launch-profile https
   ```

---

## Running Unit Tests (optional)

The solution includes a `venmito.Tests` project with **90 unit tests** covering helpers, services, converters, and domain classes. Running the tests is entirely optional and is not required to use the application.

### Command line (all platforms)

From the repository root:

```bash
dotnet test venmito.Tests/venmito.Tests.csproj
```

To see per-test results in the terminal output, add the verbose flag:

```bash
dotnet test venmito.Tests/venmito.Tests.csproj --logger "console;verbosity=detailed"
```

### Visual Studio (Windows only)

1. Open `venmito.sln`.
2. Go to **Test → Run All Tests** (or press **Ctrl+R, A**).
3. Results appear in the **Test Explorer** window.

### What is tested

| Area | Tests |
|---|---|
| `GlobalHelper` | Phone number cleaning and formatting |
| `HtmlSanitizerHelper` | All `Sanitize()` overloads and `SanitizeModel` |
| `FileTransformHelper` | JSON, YAML, CSV, and XML file ingestion; `WriteToJson` output |
| `JsonHelper` / `JsonService` | File-not-found error handling |
| Converters | `StringToInt`, `PhoneNumber`, `StringToDevicesList`, `StringToDateTime`, `Location`, `PersonYaml` |
| Domain classes | `Person` computed properties; `Transfer.IsTransferValid` |

> **Note:** Tests that exercise file I/O (`JsonHelper`, `JsonService`) verify the expected `FileNotFoundException` is raised when the transformed data file is absent. They do not require the application to be run first.

---

## Running on macOS

### Option A – Homebrew (recommended)

[Homebrew](https://brew.sh) is the most popular package manager for macOS and handles architecture selection automatically (Intel vs Apple Silicon).

#### 1. Install Homebrew (if not already installed)

Open **Terminal** (`Command + Space` → type "Terminal") and run:

```bash
/bin/bash -c "$(curl -fsSL https://raw.githubusercontent.com/Homebrew/install/HEAD/install.sh)"
```

The installer will ask for your macOS user password once (to create `/usr/local` or `/opt/homebrew`). This is expected and required.

After installation, the terminal prints instructions to add Homebrew to your `PATH`. **Apple Silicon (M1/M2/M3)** users typically need to run:

```bash
echo 'eval "$(/opt/homebrew/bin/brew shellenv)"' >> ~/.zprofile
eval "$(/opt/homebrew/bin/brew shellenv)"
```

Intel Mac users usually need no extra steps since Homebrew installs to `/usr/local` which is already on the PATH.

#### 2. Install the .NET 10 SDK

```bash
brew install --cask dotnet-sdk
```

If the above installs an older version, use the versioned cask:

```bash
brew install --cask dotnet-sdk@10
```

#### 3. Verify the installation

```bash
dotnet --version
# Expected: 10.x.x
```

#### 4. Continue to the [Steps (all platforms)](#steps-all-platforms) section above.

---

### Option B – Official .pkg installer

1. Go to <https://dotnet.microsoft.com/en-us/download/dotnet/10.0> in your browser.
2. Under **SDK**, click the macOS download link:
   - **Arm64** – for Apple Silicon Macs (M1, M2, M3, M4).
   - **x64** – for Intel Macs.
3. Open the downloaded `.pkg` file and follow the installation wizard. You will be prompted for your password once.
4. Open a **new** Terminal window and verify:

```bash
dotnet --version
```

If `dotnet` is not found after installing, add the default install location to your PATH:

```bash
export PATH="$PATH:/usr/local/share/dotnet"
# Make it permanent:
echo 'export PATH="$PATH:/usr/local/share/dotnet"' >> ~/.zshrc
source ~/.zshrc
```

---

### Option C – dotnet-install script (no admin required)

This method installs the SDK under your home directory and requires no `sudo`.

```bash
# Download the install script
curl -fsSL https://dot.net/v1/dotnet-install.sh -o dotnet-install.sh
chmod +x dotnet-install.sh

# Install .NET 10 SDK to ~/.dotnet
./dotnet-install.sh --channel 10.0 --install-dir "$HOME/.dotnet"

# Add to PATH (add these lines to ~/.zshrc or ~/.bash_profile)
export DOTNET_ROOT="$HOME/.dotnet"
export PATH="$PATH:$HOME/.dotnet:$HOME/.dotnet/tools"

# Reload your shell
source ~/.zshrc   # or source ~/.bash_profile

# Verify
dotnet --version
```

---

## Running on Linux

### Option A – apt (Debian / Ubuntu / Linux Mint)

Microsoft publishes an official APT repository. `sudo` is required to add the repository and install packages.

```bash
# 1. Update package lists and install prerequisites
sudo apt-get update
sudo apt-get install -y wget apt-transport-https ca-certificates

# 2. Download and install the Microsoft packages feed
# Replace "24.04" with your actual Ubuntu version (check with: lsb_release -rs)
wget https://packages.microsoft.com/config/ubuntu/$(lsb_release -rs)/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

# 3. Update again and install the SDK
sudo apt-get update
sudo apt-get install -y dotnet-sdk-10.0

# 4. Verify
dotnet --version
```

> **Ubuntu 22.04 or older note:** If `dotnet-sdk-10.0` is not found, the .NET 10 package may not be available in the feed for that Ubuntu version yet. Use Option E (manual install) instead.
>
> **Debian note:** Replace the config URL with your Debian version, e.g.:
> ```bash
> wget https://packages.microsoft.com/config/debian/12/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
> ```
> Replace `12` with `11` or `10` to match your Debian release.
>
> **Linux Mint note:** Mint is Debian/Ubuntu-based. Use the Ubuntu URL that matches the Mint version's Ubuntu base (e.g., Mint 21 → Ubuntu 22.04).

---

### Option B – dnf / yum (Fedora / RHEL / CentOS Stream / Rocky / AlmaLinux)

```bash
# Fedora 38+ (Microsoft packages are in the default repos)
sudo dnf install dotnet-sdk-10.0

# RHEL 9 / CentOS Stream 9 / Rocky 9 / AlmaLinux 9
sudo rpm --import https://packages.microsoft.com/keys/microsoft.asc
sudo dnf config-manager --add-repo https://packages.microsoft.com/config/rhel/9/prod.repo
sudo dnf install dotnet-sdk-10.0

# RHEL 8 / CentOS Stream 8 / Rocky 8 / AlmaLinux 8
sudo rpm --import https://packages.microsoft.com/keys/microsoft.asc
sudo dnf config-manager --add-repo https://packages.microsoft.com/config/rhel/8/prod.repo
sudo dnf install dotnet-sdk-10.0

# Verify
dotnet --version
```

---

### Option C – zypper (openSUSE Leap / Tumbleweed)

```bash
# openSUSE Leap 15
sudo rpm --import https://packages.microsoft.com/keys/microsoft.asc
sudo zypper addrepo https://packages.microsoft.com/config/opensuse/15/prod.repo
sudo zypper refresh
sudo zypper install dotnet-sdk-10.0

# Verify
dotnet --version
```

---

### Option D – Snap (universal, any distro with snapd)

Works on Ubuntu, Debian, Fedora, Arch (with snap), and others.

```bash
# Install snapd if not already present
sudo apt-get install snapd       # Debian / Ubuntu
sudo dnf install snapd           # Fedora / RHEL

# Install the .NET 10 SDK
sudo snap install dotnet-sdk --classic --channel=10.0/stable

# Create a global alias so the dotnet command is available in any terminal
sudo snap alias dotnet-sdk.dotnet dotnet

# Verify
dotnet --version
```

> **Note:** The `--classic` flag grants the snap access to your full filesystem (needed by `dotnet` to build and run projects). You will see a warning about this during installation – it is expected.

---

### Option E – dotnet-install script (no sudo required)

Use this if you do not have administrator access or prefer a per-user install.

```bash
# Download the official install script
curl -fsSL https://dot.net/v1/dotnet-install.sh -o dotnet-install.sh
chmod +x dotnet-install.sh

# Install .NET 10 SDK to your home directory
./dotnet-install.sh --channel 10.0 --install-dir "$HOME/.dotnet"

# Add to PATH – add these lines to your shell profile file
# For bash: ~/.bashrc or ~/.bash_profile
# For zsh:  ~/.zshrc
export DOTNET_ROOT="$HOME/.dotnet"
export PATH="$PATH:$HOME/.dotnet:$HOME/.dotnet/tools"

# Reload your current session
source ~/.bashrc   # or source ~/.zshrc

# Verify
dotnet --version
```

For **ARM64 Linux** (Raspberry Pi 4/5, AWS Graviton, etc.):

```bash
./dotnet-install.sh --channel 10.0 --architecture arm64 --install-dir "$HOME/.dotnet"
```

---

## HTTPS Developer Certificate

ASP.NET Core uses a self-signed certificate for local HTTPS development. You must trust it once per machine. **If you want to skip HTTPS entirely, always use `--launch-profile http`.**

### macOS

```bash
dotnet dev-certs https --trust
```

A Keychain Access dialog will appear. Click **Always Trust**. You will be asked for your macOS password.

To reset a broken certificate:

```bash
dotnet dev-certs https --clean
dotnet dev-certs https --trust
```

### Linux

Linux does not have a unified browser trust store that `dotnet dev-certs` can update automatically.

**Simplest option – skip HTTPS:**

```bash
dotnet run --launch-profile http
```

**Option to trust the certificate system-wide:**

```bash
# Export the certificate
dotnet dev-certs https --export-path ~/aspnetcore-dev.crt --format PEM --no-password

# Ubuntu / Debian
sudo cp ~/aspnetcore-dev.crt /usr/local/share/ca-certificates/aspnetcore-dev.crt
sudo update-ca-certificates

# Fedora / RHEL / Rocky / AlmaLinux
sudo cp ~/aspnetcore-dev.crt /etc/pki/ca-trust/source/anchors/aspnetcore-dev.crt
sudo update-ca-trust
```

**For Chrome / Chromium on Linux** (uses its own NSS database):

```bash
# Install certutil
sudo apt-get install libnss3-tools   # Debian / Ubuntu
sudo dnf install nss-tools           # Fedora

# Create the NSS database if it does not exist
mkdir -p "$HOME/.pki/nssdb"
certutil -d sql:"$HOME/.pki/nssdb" -N --empty-password

# Import the certificate
certutil -d sql:"$HOME/.pki/nssdb" -A -t "P,," -n "ASP.NET Core Dev Cert" -i ~/aspnetcore-dev.crt
```

Restart Chrome after importing.

**For Firefox** (any OS): Firefox manages its own certificate store.
1. Go to **Settings → Privacy & Security → Certificates → View Certificates**.
2. Click the **Authorities** tab → **Import**.
3. Select `~/aspnetcore-dev.crt` and check *"Trust this CA to identify websites"*.
4. Restart Firefox.

---

## Troubleshooting

### `dotnet: command not found`

The `dotnet` binary is not on your `PATH`.

- **macOS (Homebrew):** Open a new terminal. If still missing, run `brew doctor` and follow any path suggestions. Also try `brew link --force dotnet-sdk`.
- **macOS (official installer):** Add to PATH manually:
  ```bash
  export PATH="$PATH:/usr/local/share/dotnet"
  echo 'export PATH="$PATH:/usr/local/share/dotnet"' >> ~/.zshrc
  source ~/.zshrc
  ```
- **Linux (manual / dotnet-install.sh):** Make sure you added the `DOTNET_ROOT` and `PATH` exports to your shell profile and reloaded it (`source ~/.bashrc`).
- **Linux (snap):** Confirm the alias: `sudo snap alias dotnet-sdk.dotnet dotnet`. Then open a new terminal.

---

### `Permission denied` when running `dotnet run`

The project directory or data folder is not writable by the current user.

```bash
# From the repository root
chmod -R u+rwX venmito/
```

---

### Data files missing / `FileNotFoundException` at startup

The raw data files must exist under `venmito/Data/Raw/`. They are tracked in Git and should be present after cloning. If they are missing:

```bash
git status
git checkout HEAD -- venmito/Data/Raw/
```

---

### `Data/Transformed/VenmitoDatabase.json` is never created

The directory must be writable. Create it manually if needed:

```bash
mkdir -p venmito/Data/Transformed
chmod u+rwx venmito/Data/Transformed
```

If you want to force a full re-transformation on the next run, delete the file:

```bash
rm venmito/Data/Transformed/VenmitoDatabase.json
```

---

### `NET::ERR_CERT_AUTHORITY_INVALID` / Certificate error in browser

- **macOS:** Run `dotnet dev-certs https --clean` then `dotnet dev-certs https --trust`, restart the browser.
- **Linux:** Use `--launch-profile http`, or follow the manual certificate trust steps above.
- **Firefox (any OS):** Import the certificate manually via Firefox Settings as described in the [HTTPS Developer Certificate](#https-developer-certificate) section.

---

### `SSL_ERROR_RX_RECORD_TOO_LONG` in Firefox on Linux

Firefox is connecting to an HTTP endpoint over what it expects to be HTTPS. Use the HTTP profile:

```bash
dotnet run --launch-profile http
```

---

### Port already in use (`address already in use` / `EADDRINUSE`)

Another process is already listening on port 5026 or 7183.

```bash
# Find the process
lsof -i :5026

# Kill it (replace <PID> with the actual process ID)
kill -9 <PID>
```

Or override the port at runtime without modifying any config file:

```bash
dotnet run --launch-profile http --urls "http://localhost:5100"
```

---

### NuGet restore fails (`Unable to load the service index` / network error)

You may be behind a corporate proxy or firewall.

```bash
export http_proxy=http://your-proxy-host:port
export https_proxy=http://your-proxy-host:port
dotnet restore venmito/venmito.csproj
```

---

### macOS – Gatekeeper blocks the `dotnet` binary

macOS Gatekeeper may show *"dotnet cannot be opened because the developer cannot be verified"* when running a manually downloaded binary.

Remove the quarantine attribute from the binary (no `sudo` needed):

```bash
xattr -d com.apple.quarantine "$(which dotnet)"
```

Alternatively, go to **System Settings → Privacy & Security** and click **Allow Anyway** next to the blocked binary message.

---

### Apple Silicon (M1/M2/M3/M4) – `Bad CPU type in executable`

You downloaded the **x64** installer instead of **Arm64**. Re-download the correct Arm64 package from <https://dotnet.microsoft.com/en-us/download/dotnet/10.0>, or use Homebrew which automatically picks the right architecture:

```bash
brew install --cask dotnet-sdk
```

---

### Linux ARM (Raspberry Pi, AWS Graviton, etc.)

Use Option E (dotnet-install script) and specify the architecture:

```bash
./dotnet-install.sh --channel 10.0 --architecture arm64 --install-dir "$HOME/.dotnet"
```

---

### Slow first run

On first startup the app reads all raw data files, transforms them, and writes the JSON database. This is a one-time cost. After the first run, `Data/Transformed/VenmitoDatabase.json` exists and startup is nearly instant.

---

### `CERTIFICATE_VERIFY_FAILED` during `dotnet restore` on macOS

macOS may not trust the NuGet HTTPS endpoints if the system root certificates are outdated.

```bash
# Update the root certificates via Homebrew
brew install openssl
```

Or re-run the macOS Certificate Trust utility: open **Keychain Access → Certificate Assistant → Request a Certificate from a Certificate Authority** (this forces a root certificate refresh).

---

## API Testing

> **The project must be running before making any API requests.** Start it with `dotnet run` or press **F5** / **Ctrl+F5** in Visual Studio before testing any endpoint.

You can test the API using either of the following options:

### Option 1 – Postman

Import the base URL (`https://localhost:44383`) and manually build requests for each endpoint listed in the [API Reference](#api-reference) section below. Make sure to:

1. Call `POST /api/venmito/authenticate` first with your email in the request body to receive a Bearer token.
2. Include the token as an `Authorization: Bearer <token>` header on all subsequent requests.

### Option 2 (RECOMMENDED) – `.http` file (Visual Studio / VS Code)

A ready-to-use HTTP request file is included in the repository at:

```
venmito.Tests/Api/Venmito.Api.http
```

This file contains pre-configured requests for all endpoints (authenticate, all, people, promotions, transactions, transfers) and automatically extracts the Bearer token from the authentication response for reuse.

**In Visual Studio:** Open the file and click the ▶ **Send Request** button next to each entry. Run the `Authenticate` request first so the token is captured, then run any other request.

**In VS Code:** Install the [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) extension, open the file, and click **Send Request** above each block.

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
