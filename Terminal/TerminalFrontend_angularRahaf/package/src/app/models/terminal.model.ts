export interface TerminalDTO {
    id: number;
    isActive: boolean;
    bankName: string;
    retailerName: string;
    levelName: string;
    lastTransactionDate: string;
  }
  
  export interface PaginatedTerminalsDTO {
    data: TerminalDTO[];
    total: number;
    totalPages: number;
    currentPage: number;
  }
