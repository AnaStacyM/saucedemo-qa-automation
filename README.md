# SauceDemo QA Automation

Automated end-to-end UI tests for [SauceDemo](https://www.saucedemo.com/), built with **C# · Playwright · NUnit** and structured using the **Page Object Model** pattern.

[![Playwright Tests](https://github.com/AnaStacyM/saucedemo-qa-automation/actions/workflows/ci.yml/badge.svg)](https://github.com/AnaStacyM/saucedemo-qa-automation/actions/workflows/ci.yml)

---

## Test Cases

### TC-01 — Complete T-shirt purchase (happy path)

| # | Step | Expected result |
|---|------|----------------|
| 1 | Navigate to `https://www.saucedemo.com/` | Login page is displayed |
| 2 | Log in with valid credentials | Redirect to Products page |
| 3 | Verify Products page title | Page title element is visible |
| 4 | Add **Sauce Labs Bolt T-Shirt** to cart | Remove button appears for the item |
| 5 | Verify cart badge | Badge shows `1` |
| 6 | Open shopping cart | Cart page is displayed |
| 7 | Verify item name and price | `Sauce Labs Bolt T-Shirt` · `$15.99` are visible |
| 8 | Click Checkout | Checkout information form is displayed |
| 9 | Fill in first name, last name, postal code | Form is accepted, overview page opens |
| 10 | Verify item on order overview | T-Shirt is listed |
| 11 | Click Finish | Confirmation page is displayed |
| 12 | Verify order success | "Thank you for your order!" is visible |

### TC-02 — Locked-out user (negative path)

| # | Step | Expected result |
|---|------|----------------|
| 1 | Navigate to the login page | Login page is displayed |
| 2 | Log in as `locked_out_user` | Login is rejected |
| 3 | Verify error message | "Epic sadface: Sorry, this user has been locked out." |
| 4 | Verify user stays on login page | URL does not contain `inventory` |

> On test failure a **full-page screenshot** is captured automatically and attached to the test report.

---

## Tech Stack

| Tool | Version | Purpose |
|------|---------|---------|
| C# / .NET | 8 | Language & runtime |
| Playwright | 1.46 | Browser automation |
| NUnit | 3.14 | Test framework |
| GitHub Actions | — | CI/CD pipeline |

---

## Project Structure

```
.github/
  workflows/
    ci.yml                    CI/CD pipeline
Pages/
  LoginPage.cs                Login form interactions
  ProductsPage.cs             Product listing, cart badge
  CartPage.cs                 Cart verification, checkout navigation
  CheckoutPage.cs             Checkout info form, order overview
  CheckoutCompletePage.cs     Order confirmation
Tests/
  TestData/
    TestConstants.cs          Centralised constants (URLs, selectors, messages)
  PurchaseFlowTests.cs        TC-01 and TC-02
sauce-demotests.csproj        Project file
README.md
```

---

## Running Tests Locally

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### 1. Clone and restore

```bash
git clone https://github.com/AnaStacyM/saucedemo-qa-automation.git
cd saucedemo-qa-automation
dotnet restore
```

### 2. Build

```bash
dotnet build
```

### 3. Install Playwright browsers

**Windows (PowerShell):**
```powershell
powershell bin/Debug/net8.0/playwright.ps1 install chromium
```

**macOS / Linux:**
```bash
./bin/Debug/net8.0/playwright.sh install chromium
```

### 4. Configure credentials (optional)

Tests fall back to the public demo credentials automatically.  
To use custom values, export them before running:

**Windows (PowerShell):**
```powershell
$env:SAUCE_USERNAME = "standard_user"
$env:SAUCE_PASSWORD = "secret_sauce"
```

**macOS / Linux:**
```bash
export SAUCE_USERNAME="standard_user"
export SAUCE_PASSWORD="secret_sauce"
```

### 5. Run tests

```bash
dotnet test
```

With HTML report:

```bash
dotnet test --logger "html;LogFileName=TestReport.html"
# Report saved to: TestResults/TestReport.html
```

---

## CI/CD Pipeline

The pipeline runs on every **push** and **pull request** to `main`/`master`, and can be triggered manually via **Actions → Run workflow**.

### How it works

```
push / PR / manual trigger
        │
        ▼
  Checkout code
        │
        ▼
  dotnet restore & build
        │
        ▼
  dotnet test  ──── SAUCE_USERNAME / SAUCE_PASSWORD (from Secrets)
        │
        ├── TestResults/TestReport.html   ──► artifact: test-report-html
        ├── TestResults/TestReport.trx    ──► artifact: test-report-trx
        └── Screenshots/*.png             ──► artifact: failure-screenshots
                                               (only when tests fail)
```

### Setting up secrets

Credentials are stored as **GitHub Actions Secrets** — they are never printed in logs.

1. Repository → **Settings** → **Secrets and variables** → **Actions**
2. Click **New repository secret** and add:

| Secret name | Value |
|-------------|-------|
| `SAUCE_USERNAME` | `standard_user` |
| `SAUCE_PASSWORD` | `secret_sauce` |

### Downloading reports

**Actions** → select a run → **Artifacts** section at the bottom of the page.

---

## Application Under Test

[https://www.saucedemo.com](https://www.saucedemo.com) — Sauce Labs sample e-commerce application.
