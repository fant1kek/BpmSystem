export interface User {
  Id: number;
  FullName: string;
  Role: string;
}

export interface Ticket {
  Id?: number;
  Title: string;
  Description: string;
  Status?: string;
  CreatedAt?: string;
  EngineerId?: number;
  Engineer?: User;
}
