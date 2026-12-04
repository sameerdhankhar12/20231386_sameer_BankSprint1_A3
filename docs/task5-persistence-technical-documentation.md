# Task 5 Technical Documentation - JSON Persistence (System.Text.Json)

## Scope
This document describes the current Task 5 persistence implementation in the `BankSprint1` solution after migration to `System.Text.Json`, without changing banking business logic.

## 1) `JsonBankDataStore` and its `SaveCustomers`/`LoadCustomers` methods
**File:** `Persistence/JsonBankDataStore.cs`

- `LoadCustomers()`
  - Reads JSON from disk (`DataFilePath`).
  - Deserializes into `List<CustomerSnapshot>`.
  - Returns `BankDataLoadResult` with status:
	- `Success`
	- `MissingFile`
	- `CorruptedFileRecovered`
	- `Failed`
- `SaveCustomers(List<CustomerSnapshot> customers)`
  - Serializes snapshot data to JSON.
  - Writes to temporary file first.
  - Replaces the main data file atomically.

## 2) `JsonSerializerOptions` configuration
**File:** `Persistence/JsonBankDataStore.cs`

Current options are configured to preserve existing behavior:
- `WriteIndented = true` (readable formatted JSON)
- `PropertyNameCaseInsensitive = true` (robust reading of property casing)
- `DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull` (null values omitted on write)

## 3) `CustomerSnapshot` and `AccountSnapshot`
**Files:**
- `Persistence/Models/CustomerSnapshot.cs`
- `Persistence/Models/AccountSnapshot.cs`

These DTOs represent persisted state and keep persistence separate from runtime domain behavior:
- `CustomerSnapshot`: `CustomerNumber`, `Name`, `ContactDetails`, `Accounts`
- `AccountSnapshot`: `AccountType`, `AccountId`, `AccountName`, `Balance`, optional type-specific fields (`InterestRate`, `OverdraftLimit`, `FailedTransactionFee`)

## 4) `AccountType` discriminator
**File:** `Persistence/Models/AccountSnapshot.cs`

`AccountSnapshot.AccountType` is the discriminator used to identify concrete account subtype during restoration. Supported values are:
- `Everyday`
- `Investment`
- `Omni`

## 5) `CustomerSnapshotMapper.CreateAccount()`
**File:** `Persistence/CustomerSnapshotMapper.cs`

`CreateAccount(AccountSnapshot snapshot)` resolves `snapshot.AccountType` and constructs the appropriate concrete account object. If a type is unsupported, it returns `null` and the account is skipped.

## 6) Restoration of `EverydayAccount`, `InvestmentAccount`, and `OmniAccount`
**File:** `Persistence/CustomerSnapshotMapper.cs`

Restoration logic currently maps as follows:
- `Everyday` -> `new EverydayAccount(...)`
- `Investment` -> `new InvestmentAccount(...)`
- `Omni` -> `new OmniAccount(...)`

This restoration occurs during `ToCustomers(...)` when loading snapshots into runtime domain objects.

## 7) Automatic startup loading in `Program.cs`
**File:** `Program.cs`

In `Main()`:
1. Create `CustomerController`.
2. Create `JsonBankDataStore`.
3. Call `LoadCustomers()`.
4. On successful/recovered load, call `controller.ReplaceCustomersFromSnapshots(...)`.
5. Handle load errors with user messaging and safety behavior.

## 8) Automatic saving through `FormClosing`
**File:** `Program.cs`

In `Main()`, the main form (`Form1`) is created and a `FormClosing` handler is registered. On close:
- Persist data using `dataStore.SaveCustomers(controller.ExportCustomerSnapshots())`.
- If save fails, an error is shown and close is canceled to avoid silent data loss.

## 9) Temporary file replacement and corrupted JSON backup
**File:** `Persistence/JsonBankDataStore.cs`

### Temporary write and replacement
- Save path workflow:
  1. Serialize to JSON string.
  2. Write to `bank-data.json.tmp`.
  3. Delete existing `bank-data.json` (if present).
  4. Move temp file to final path.

### Corrupted JSON backup
- On JSON parse exceptions in `LoadCustomers()`:
  - Create timestamped backup: `.corrupt.yyyymmddHHMMss.bak`
  - Attempt to remove corrupted original file
  - Return recovery status and message

## 10) Existing data compatibility
Compatibility is preserved because:
- The snapshot DTO shape (`CustomerSnapshot` / `AccountSnapshot`) is unchanged.
- `AccountType` discriminator values are unchanged.
- Mapper restoration logic is unchanged.

Existing persisted customer/account data remains compatible under the current snapshot-based format.

---

## Important compliance note (polymorphism)
Current polymorphic restoration is implemented through **snapshot discriminator mapping** (`AccountType` + `CustomerSnapshotMapper.CreateAccount(...)`).

It is **not** currently implemented via:
- `System.Text.Json` `JsonConverter<Account>`, or
- `[JsonDerivedType]` attributes.

This means the project uses explicit DTO mapping for polymorphism, not direct runtime polymorphic serialization of abstract `Account`.
