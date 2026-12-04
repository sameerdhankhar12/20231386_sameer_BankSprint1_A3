# Assessment 3 Task 6 - Manual Test Plan

## Scope
This manual test plan is based on these feature files:
- `Features/Transfers.feature`
- `Features/FailedTransactionFees.feature`

This document is for **manual execution** in the running WinForms app.

## Test environment
- Project: BankSprint1
- Framework: .NET Framework 4.7.2
- UI used for manual tests: `Form1`, `CustomerForm`, `TransferForm`

## General manual test setup
1. Start the application.
2. Open **Customer Management**.
3. Create or confirm the required customer(s) and account(s) for each scenario.
4. Open **Transfer Form** for transfer scenarios.
5. Use account IDs and balances exactly as defined below.
6. Record actual outcome in `docs/manual-test-results.md`.

---

## A) Transfers.feature manual scenarios

### TR-01 - Successful transfer between two accounts of same customer
- **Feature scenario:** Successful transfer between two accounts belonging to the same customer
- **Setup:** Customer 1001 has account 101 balance 500.00 and account 102 balance 100.00.
- **Manual steps:**
  1. Open Transfer form.
  2. Select customer 1001.
  3. Source account = 101.
  4. Destination account = 102.
  5. Enter amount 150.00.
  6. Click Transfer.
- **Expected:** Transfer succeeds; account 101 becomes 350.00; account 102 becomes 250.00.

### TR-02 - Transfer between different customers is rejected
- **Feature scenario:** Transfer between different customers is rejected
- **Setup:** Customer 1001 owns account 101 (500.00). Customer 2002 owns account 201 (100.00).
- **Manual steps:**
  1. Try to transfer 50.00 from account 101 (customer 1001) to account 201 (different customer).
- **Expected:** Transfer rejected; message contains "Target account was not found for this customer."; balances unchanged.

### TR-03 - Source cannot provide funds (example 1)
- **Feature scenario:** Transfer is rejected when source account cannot provide funds
- **Example:** SourceAccountId=101, Amount=700.00
- **Setup:** Customer 1001 account 101 balance 500.00, target 102 balance 100.00.
- **Manual steps:** Transfer 700.00 from 101 to 102.
- **Expected:** Rejected with insufficient funds/overdraft not allowed message; source remains 500.00; target remains 100.00.

### TR-04 - Invalid transfer amount (example 2)
- **Feature scenario:** Transfer is rejected when source account cannot provide funds
- **Example:** SourceAccountId=101, Amount=0.00
- **Setup:** Customer 1001 account 101 balance 500.00, target 102 balance 100.00.
- **Manual steps:** Transfer 0.00 from 101 to 102.
- **Expected:** Rejected with "Transfer amount must be positive."; balances unchanged.

### TR-05 - Everyday overdraft withdrawal rejected
- **Feature scenario:** Everyday account overdraft is rejected
- **Setup:** Customer 1001 everyday account 101 balance 500.00.
- **Manual steps:** In main dashboard, withdraw 600.00 from account 101.
- **Expected:** Withdrawal rejected; message contains overdraft not allowed; balance remains 500.00.

### TR-06 - Omni transfer uses overdraft
- **Feature scenario:** Omni account transfer uses overdraft facility
- **Setup:** Customer 1001 source account 103 balance 100.00 overdraft 200.00; target 102 balance 100.00.
- **Manual steps:** Transfer 250.00 from 103 to 102.
- **Expected:** Transfer succeeds; source becomes -150.00; target becomes 350.00.

---

## B) FailedTransactionFees.feature manual scenarios

### FF-01 - Investment failed transfer fee charged
- **Setup:** Customer 1001 investment account 301 balance 100.00 failed fee 10.00; target 302 balance 100.00.
- **Manual steps:** Transfer 200.00 from 301 to 302.
- **Expected:** Rejected; message contains insufficient funds; source becomes 90.00; target remains 100.00.

### FF-02 - Omni failed transfer fee charged when overdraft exceeded
- **Setup:** Customer 1001 omni account 303 balance 100.00 overdraft 50.00 failed fee 20.00; target 304 balance 100.00.
- **Manual steps:** Transfer 200.00 from 303 to 304.
- **Expected:** Rejected; message contains overdraft limit exceeded; source becomes 80.00; target remains 100.00.

### FF-03 - Staff discount on failed transfer fee (Investment)
- **Scenario outline example:** Investment, Source 401, Fee 10.00, Overdraft 0.00.
- **Manual steps:** Trigger failed transfer 200.00 with staff initiator 9001.
- **Expected:** Rejected; fee is discounted to 5.00; source becomes 95.00.

### FF-04 - Staff discount on failed transfer fee (Omni)
- **Scenario outline example:** Omni, Source 403, Fee 20.00, Overdraft 50.00.
- **Manual steps:** Trigger failed transfer 200.00 with staff initiator 9001.
- **Expected:** Rejected; fee is discounted to 10.00; source becomes 90.00.

### FF-05 - Failed withdrawal normal fee (Investment)
- **Scenario outline example:** Investment, Source 501, Fee 10.00.
- **Manual steps:** Withdraw 200.00 from 501 (no staff initiator).
- **Expected:** Rejected; message shows fee 10.00 charged; balance becomes 90.00.

### FF-06 - Failed withdrawal normal fee (Omni)
- **Scenario outline example:** Omni, Source 502, Fee 20.00, Overdraft 50.00.
- **Manual steps:** Withdraw 200.00 from 502 (no staff initiator).
- **Expected:** Rejected; message shows fee 20.00 charged; balance becomes 80.00.

### FF-07 - Failed withdrawal discounted fee (Investment)
- **Scenario outline example:** Investment, Source 503, Fee 10.00.
- **Manual steps:** Withdraw 200.00 from 503 with staff 9001.
- **Expected:** Rejected; message shows fee 5.00 charged; balance becomes 95.00.

### FF-08 - Failed withdrawal discounted fee (Omni)
- **Scenario outline example:** Omni, Source 504, Fee 20.00, Overdraft 50.00.
- **Manual steps:** Withdraw 200.00 from 504 with staff 9001.
- **Expected:** Rejected; message shows fee 10.00 charged; balance becomes 90.00.

### FF-09 - Failed transfer keeps source balance correct
- **Setup:** Customer 1001 source 101 everyday balance 500.00; target 102 balance 100.00.
- **Manual steps:** Transfer 700.00 from 101 to 102.
- **Expected:** Transfer rejected; source stays 500.00; target stays 100.00.

---

## Manual execution notes
- If any setup data already exists from previous runs, reset or recreate test accounts before each case.
- Capture screenshot evidence for each case where possible.
- Record result as Pass/Fail/Not Run in `docs/manual-test-results.md`.