# Assessment 3 Task 6 - Debugging Log

## Scope and evidence rule
This log includes only items that can be verified from:
- current source code, and/or
- available Git history in this local repository.

Local visible commits:
- `d98ef22` Set up Sprint 3 integration project
- `3b47f4d` Complete Gherkin BDD testing integration
- `48d9b09` Complete Assessment 3 GUI implementation

Because the local commit history is short, this log uses:
1) verified code differences between baseline `d98ef22` and current code, and
2) currently implemented safeguards visible in source.

---

## Log entries

### DBG-01 - Staff discount was not applied in failed Investment withdrawals
- **Where verified:** `InvestmentAccount.cs`
- **Root cause (baseline behavior):** In baseline code, failed withdraw always used `failedTransactionFee` directly.
- **Fix in current code:** Added overload `Withdraw(double amount, BankStaff initiatedBy)` and now fee is computed by `ApplyStaffFeeDiscount(failedTransactionFee, initiatedBy)`.
- **Outcome:** Failed transaction fee can be reduced by 50% when initiated by bank staff.

### DBG-02 - Staff discount was not applied in failed Omni withdrawals
- **Where verified:** `OmniAccount.cs`
- **Root cause (baseline behavior):** In baseline code, failed overdraft withdraw always charged full `failedTransactionFee`.
- **Fix in current code:** Added staff-aware withdraw overload and fee now uses `ApplyStaffFeeDiscount(...)`.
- **Outcome:** Omni failed-fee behavior supports staff discount requirement.

### DBG-03 - Transfer safety/rollback hardening in controller
- **Where verified:** `CustomerController.cs`
- **Root cause/risk:** During transfer, if destination deposit throws after source withdrawal, money could become inconsistent without recovery.
- **Fix in current code:** Transfer wrapped with try/catch and rollback (`sourceAccount.Deposit(amount)`), with follow-up validation and clear exception messages.
- **Outcome:** Better balance integrity when transfer fails mid-process.

### DBG-04 - Invalid or duplicate data safety in customer/account management
- **Where verified:** `CustomerController.cs`, `Customer.cs`
- **Root cause/risk:** Missing validation could allow null customers/accounts or duplicate IDs.
- **Fix in current code:** Added null checks and duplicate checks in `AddCustomer` and `AddAccountToCustomer`; added `Customer.GetAccountById` for precise lookup.
- **Outcome:** Safer CRUD and fewer invalid states before transfer/persistence operations.

### DBG-05 - Persistence corruption recovery path
- **Where verified:** `Persistence/JsonBankDataStore.cs`, `Program.cs`
- **Root cause/risk:** Corrupted JSON could break load process and risk bad overwrite on next save.
- **Fix in current code:** On `JsonException`, file is backed up (`.corrupt.<timestamp>.bak`) and recovery status is returned. Program shows warning and handles load statuses. On load failure, auto-save can be disabled to avoid unsafe overwrite.
- **Outcome:** Better protection against data corruption and accidental data loss.

### DBG-06 - Manual QA evidence limitation in transfer UI
- **Where observed:** `TransferForm` manual testing captures for TR-01, TR-03, TR-04, TR-06, FF-01, FF-02, FF-09
- **Observed behavior:** Transfer form screenshots capture transfer success/rejection messages and test amounts, but do not reliably show a full post-transfer balance view in the same capture.
- **Impact on Task 6 evidence:** These scenarios are recorded as **Partial Evidence** rather than Pass when balance confirmation is not visible in screenshot evidence.
- **Outcome:** Manual results table now distinguishes supported evidence from not-visible data and avoids overstating verification.

---

## Notes for assessor
- This log avoids invented timeline details that are not in visible commits.
- It documents verifiable bug/risk areas and their fixes from the code currently in the project.
- Manual execution outcomes are tracked separately in `docs/manual-test-results.md`.