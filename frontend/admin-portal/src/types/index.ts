export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  role: 'Admin' | 'BankManager' | 'Teller' | 'Customer';
}

export interface Account {
  id: string;
  userId: string;
  accountNumber: string;
  accountType: 'Savings' | 'Current' | 'FixedDeposit';
  balance: number;
  status: 'Active' | 'Frozen' | 'Closed';
  createdAt: string;
  updatedAt?: string;
}

export interface Transaction {
  id: string;
  accountId: string;
  type: 'Deposit' | 'Withdrawal' | 'InternalTransfer' | 'ExternalTransfer';
  amount: number;
  currency: string;
  description: string;
  status: 'Pending' | 'Completed' | 'Failed' | 'Reversed';
  idempotencyKey: string;
  referenceNumber: string;
  destinationAccountId?: string;
  createdAt: string;
  completedAt?: string;
}

export interface Loan {
  id: string;
  userId: string;
  accountId: string;
  loanType: 'Personal' | 'Home' | 'Auto' | 'Education';
  amount: number;
  interestRate: number;
  tenureMonths: number;
  status: 'Pending' | 'UnderReview' | 'Approved' | 'Rejected' | 'Disbursed';
  monthlyEmi?: number;
  notes?: string;
  appliedAt: string;
  reviewedAt?: string;
  disbursedAt?: string;
}

export interface LoanSchedule {
  id: string;
  loanApplicationId: string;
  installmentNumber: number;
  dueDate: string;
  principalAmount: number;
  interestAmount: number;
  totalAmount: number;
  status: 'Pending' | 'Paid' | 'Overdue';
}

export interface Card {
  id: string;
  accountId: string;
  userId: string;
  maskedNumber: string;
  cardType: 'Debit' | 'Credit';
  status: 'Active' | 'Blocked' | 'Expired';
  dailySpendingLimit: number;
  creditLimit?: number;
  expiryDate: string;
  issuedAt: string;
}

export interface KycDocument {
  id: string;
  accountId: string;
  documentType: string;
  documentUrl: string;
  status: 'Pending' | 'Approved' | 'Rejected';
  submittedAt: string;
  reviewedAt?: string;
}

export interface PaginatedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  user: User;
  expiresAt: string;
}

export interface AccountSummaryReport {
  totalAccounts: number;
  accountsByType: Record<string, number>;
  kycPendingCount: number;
}

export interface TransactionReportData {
  totalVolume: number;
  totalValue: number;
  breakdownByType: Record<string, number>;
}

export interface LoanPortfolioReport {
  totalDisbursed: number;
  activeLoans: number;
  npaCount: number;
  collectionsDue: number;
}
