# Assessment 3 Class Extensions Report (BankSprint1)

## Scope and evidence source
This report compares the **earliest available commit in this repository** (`d98ef22`) with the **current Assessment 3 implementation** on branch `feature/sprint3-integration`.

Important note:
- I can verify changes from `d98ef22` to current code.
- I **cannot directly verify** anything older than `d98ef22` (for example, exact original Assessment 1 files) because those commits are not present in the visible local history.
- Where this happens, I clearly state that limitation.

---

## 1) Customer

### What it did before (verified)
In `d98ef22`, `Customer` already stored customer identity data and a list of accounts, and supported adding and updating customer details.

### Added/changed attributes, properties, methods
From `d98ef22` to current:
- **Added validation in** `AddAccount(Account acc)`:
  - Now throws `BankingException` if `acc` is `null`.
- **Added method** `GetAccountById(int accountId) : Account`.

No new attributes were added. Core fields remained:
- `customerNumber`, `name`, `contactDetails`, `accounts`.

### Why needed for Assessment 3
- Assessment 3 needs safer runtime operations and transfer/account management.
- `GetAccountById` is needed by transfer and account-management logic in the controller.

### How it supports new requirements
- Supports the **Customer 1-to-many Account** model in a practical way.
- Supports dynamic account operations and transfer lookup per customer.

---

## 2) Account (abstract)

### What it did before (verified)
In `d98ef22`, `Account` already provided:
- common fields (`accountId`, `accountName`, `balance`, `transactionHistory`),
- `Deposit`, `Withdraw`, `CalculateInterest` (abstract),
- transaction history helpers.

### Added/changed attributes, properties, methods
From `d98ef22` to current:
- **Added overload** `Withdraw(double amount, BankStaff initiatedBy)` (virtual).
- **Added helper** `ApplyStaffFeeDiscount(double fee, BankStaff initiatedBy)` (protected).

No field/property structure change.

### Why needed for Assessment 3
- Assessment 3 requires staff discount behavior (50% fee benefit).
- The base class needed a reusable way to apply staff discount logic in account types that charge failed-transaction fees.

### How it supports new requirements
- Enables polymorphic withdraw behavior with optional staff initiator.
- Centralizes fee-discount rule used by `InvestmentAccount` and `OmniAccount`.

---

## 3) EverydayAccount

### What it did before (verified)
In `d98ef22`, `EverydayAccount` already:
- blocked overdraft,
- threw `BankingException` on invalid/insufficient withdraw,
- had no interest earnings.

### Added/changed attributes, properties, methods
From `d98ef22` to current:
- **No verified structural changes**.
- Behavior remains the same.

### Why needed for Assessment 3
- This class already met the transfer rule baseline (no overdraft).

### How it supports new requirements
- Provides strict withdrawal checks during intra-customer transfers.

---

## 4) InvestmentAccount

### What it did before (verified)
In `d98ef22`, `InvestmentAccount` already had:
- `interestRate`, `failedTransactionFee`,
- failed-withdraw fee charging,
- interest calculation.

### Added/changed attributes, properties, methods
From `d98ef22` to current:
- `Withdraw(double amount)` now calls `Withdraw(amount, null)`.
- **Added overload** `Withdraw(double amount, BankStaff initiatedBy)`.
- Failed fee charging changed from fixed fee to discounted fee when staff initiates:
  - old: always `failedTransactionFee`
  - new: `ApplyStaffFeeDiscount(failedTransactionFee, initiatedBy)`

### Why needed for Assessment 3
- Required staff discount on failed transaction fees.

### How it supports new requirements
- Correctly applies 50% fee discount for bank staff initiated failed withdrawals/transfers.

---

## 5) OmniAccount

### What it did before (verified)
In `d98ef22`, `OmniAccount` already had:
- overdraft support,
- failed fee when overdraft limit exceeded,
- conditional interest logic.

### Added/changed attributes, properties, methods
From `d98ef22` to current:
- `Withdraw(double amount)` now calls `Withdraw(amount, null)`.
- **Added overload** `Withdraw(double amount, BankStaff initiatedBy)`.
- Failed fee charging changed to use staff-discount helper:
  - old: always `failedTransactionFee`
  - new: `ApplyStaffFeeDiscount(failedTransactionFee, initiatedBy)`.

### Why needed for Assessment 3
- Required staff discount behavior while keeping overdraft business rules.

### How it supports new requirements
- Keeps Omni overdraft rule intact and applies fee discount correctly for staff.

---

## 6) BankStaff

### What it did before (verified)
In `d98ef22`, `BankStaff` already existed as a subclass of `Customer` and already had fee discount method.

### Added/changed attributes, properties, methods
From `d98ef22` to current:
- **No verified structural changes**.

### Why needed for Assessment 3
- Needed to clearly distinguish staff from regular customers and apply staff benefit.

### How it supports new requirements
- Demonstrates inheritance (`BankStaff : Customer`) and provides `ApplyStaffDiscount(double fee)` used by account withdrawal logic.

---

## 7) CustomerController

### What it did before (verified)
In `d98ef22`, `CustomerController` only handled basic customer CRUD:
- `AddCustomer`, `GetAllCustomers`, `GetCustomerByNumber`, `UpdateCustomer`, `DeleteCustomer`.

### Added/changed attributes, properties, methods
From `d98ef22` to current, major extensions include:

#### Validation and safety improvements
- `AddCustomer(Customer customer)` now checks:
  - null customer,
  - duplicate customer number.
- `UpdateCustomer(...)` now checks empty name/contact and throws `BankingException`.

#### Account management methods (dynamic runtime account operations)
- `HasCustomers() : bool`
- `GetAccountsForCustomer(int customerNumber) : List<Account>`
- `AddAccountToCustomer(int customerNumber, Account account) : void`
- `DeleteAccountFromCustomer(int customerNumber, int accountId) : bool`

#### Transfer feature (intra-account, same customer)
- `TransferBetweenCustomerAccounts(...)` overload without staff parameter.
- `TransferBetweenCustomerAccounts(...)` overload with `BankStaff initiatedBy`.
- Internal transfer safety method:
  - `WasWithdrawalSuccessful(...) : bool`
- Transfer now validates:
  - positive amount,
  - source != target,
  - both accounts belong to the same customer,
  - rollback behavior if destination deposit fails.

#### Persistence integration methods
- `ExportCustomerSnapshots() : List<CustomerSnapshot>`
- `ReplaceCustomersFromSnapshots(List<CustomerSnapshot> snapshots) : void`

### Why needed for Assessment 3
Assessment 3 required:
- one-to-many customer/account usage in real workflows,
- dynamic account creation/deletion through controller,
- intra-customer transfer logic,
- persistence support (save/load through snapshots),
- stronger validation and safer transaction behavior.

### How it supports new requirements
- Makes controller the central MVC business layer for customer/account CRUD and transfer.
- Enforces transfer scope (same customer only).
- Connects live model state to persistence layer through snapshot mapping.

---

## Key Assessment 3 design outcomes (summary)

### A) Customer-to-Account one-to-many relationship
- Clearly implemented as `Customer` containing `List<Account>`.
- Used by controller and forms for account selection/management.

### B) Dynamic account management through controller
- `AddAccountToCustomer` and `DeleteAccountFromCustomer` added.
- Supports runtime account creation/removal for selected customer.

### C) BankStaff inheritance and fee benefit
- `BankStaff : Customer` retained.
- Account withdrawal logic now supports optional staff initiator and discount rule.

### D) Intra-account transfer logic
- Added in `CustomerController` with validation and rollback safety.
- Transfer only within the same customer profile, matching assessment scope.

---

## Final verification statement
This report is based on **verifiable code differences** between local commit `d98ef22` and current project files. If your institution requires comparison directly to original Assessment 1/2 submission files, include those older artifacts/commits for an exact historical comparison.