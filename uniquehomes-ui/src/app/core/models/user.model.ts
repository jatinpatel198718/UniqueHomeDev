export interface User {
  userId?: number;
  userName: string;
  password: string;
  roleId: number;
  email: string;
  countryCode: number;
  mobileNo: string;
  createdBy: number;
  createdOn: Date;
  updatedBy: number;
  updatedOn: Date;
}
