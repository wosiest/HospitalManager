import { Specialty } from '../specialties/specialty';

export interface Doctor {
  id: number;
  firstName: string;
  lastName: string;
  nationalId: string;
  birthDate: string;
  email: string | null;
  phoneNumber: string | null;
  city: string | null;
  licenseNumber: string;
  registrationDate: string;
  isActive: boolean;
  specialties: Specialty[];
}
