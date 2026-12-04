Feature: Failed transaction fee and staff discount rules
  To enforce fee policies consistently
  As a banking system
  I want failed transaction fees and staff discounts applied according to account type rules

  Scenario: Investment account failed transaction fee is charged on insufficient funds transfer
	Given customer 1001 has investment account 301 with balance 100.00 and failed fee 10.00
	And customer 1001 has target account 302 with balance 100.00
	When customer 1001 transfers 200.00 from account 301 to account 302
	Then the transfer is rejected
	And the error message contains "Withdrawal failed: insufficient funds."
	And account 301 balance becomes 90.00
	And account 302 balance remains 100.00

  Scenario: Omni account failed transaction fee is charged when overdraft limit is exceeded
	Given customer 1001 has omni account 303 with balance 100.00 and overdraft limit 50.00 and failed fee 20.00
	And customer 1001 has target account 304 with balance 100.00
	When customer 1001 transfers 200.00 from account 303 to account 304
	Then the transfer is rejected
	And the error message contains "Withdrawal failed: overdraft limit exceeded."
	And account 303 balance becomes 80.00
	And account 304 balance remains 100.00

  Scenario Outline: BankStaff receives a 50% discount on failed transaction fees
	Given customer 1001 has <AccountType> account <SourceAccountId> with balance 100.00, failed fee <Fee>, and overdraft limit <OverdraftLimit>
	And customer 1001 has target account 402 with balance 100.00
	And bank staff member 9001 initiates the transfer
	When customer 1001 transfers 200.00 from account <SourceAccountId> to account 402 with staff initiator 9001
	Then the transfer is rejected
	And the error message contains "<ExpectedMessage>"
	And account <SourceAccountId> balance becomes <ExpectedBalanceAfterFee>
	And account 402 balance remains 100.00

	Examples:
	  | AccountType | SourceAccountId | Fee   | OverdraftLimit | ExpectedMessage                                 | ExpectedBalanceAfterFee |
	  | Investment  | 401             | 10.00 | 0.00           | Withdrawal failed: insufficient funds.          | 95.00                   |
	  | Omni        | 403             | 20.00 | 50.00          | Withdrawal failed: overdraft limit exceeded.    | 90.00                   |

  Scenario Outline: Failed withdrawal charges the normal failed transaction fee
	Given customer 1001 has <AccountType> account <SourceAccountId> with balance 100.00, failed fee <Fee>, and overdraft limit <OverdraftLimit>
	When customer 1001 withdraws 200.00 from account <SourceAccountId>
	Then the withdrawal is rejected
	And the error message contains "<ExpectedMessage>"
	And account <SourceAccountId> balance becomes <ExpectedBalanceAfterFee>

	Examples:
	  | AccountType | SourceAccountId | Fee   | OverdraftLimit | ExpectedMessage                                | ExpectedBalanceAfterFee |
	  | Investment  | 501             | 10.00 | 0.00           | A fee of $10.00 has been charged.              | 90.00                   |
	  | Omni        | 502             | 20.00 | 50.00          | A fee of $20.00 has been charged.              | 80.00                   |

  Scenario Outline: Failed withdrawal fee is reduced by 50% when initiated by BankStaff
	Given customer 1001 has <AccountType> account <SourceAccountId> with balance 100.00, failed fee <Fee>, and overdraft limit <OverdraftLimit>
	And bank staff member 9001 initiates the withdrawal
	When bank staff 9001 withdraws 200.00 from account <SourceAccountId>
	Then the withdrawal is rejected
	And the error message contains "<ExpectedDiscountedFeeMessage>"
	And account <SourceAccountId> balance becomes <ExpectedBalanceAfterDiscountedFee>

	Examples:
	  | AccountType | SourceAccountId | Fee   | OverdraftLimit | ExpectedDiscountedFeeMessage                   | ExpectedBalanceAfterDiscountedFee |
	  | Investment  | 503             | 10.00 | 0.00           | A fee of $5.00 has been charged.               | 95.00                            |
	  | Omni        | 504             | 20.00 | 50.00          | A fee of $10.00 has been charged.              | 90.00                            |

  Scenario: Failed transfer keeps source account balance correct
	Given customer 1001 owns source account 101 and target account 102
	And source account 101 is an everyday account with balance 500.00
	When customer 1001 transfers 700.00 from account 101 to account 102
	Then the transfer is rejected
	And the error message contains "Withdrawal failed: insufficient funds. Overdraft is not allowed for Everyday accounts."
	And account 101 balance remains 500.00
	And account 102 balance remains 100.00
