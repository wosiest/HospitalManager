export type AllergyStatus = 'Unknown' | 'No' | 'Yes';

export interface Patient {
  id: number;
  firstName: string;
  lastName: string;
  nationalId: string;
  birthDate: string;
  email: string | null;
  phoneNumber: string | null;
  city: string | null;
  bloodType: string | null;
  emergencyContactName: string | null;
  emergencyContactPhone: string | null;
  registrationDate: string;
  allergyStatus: AllergyStatus;
  allergies: string[];
  isActive: boolean;
}
