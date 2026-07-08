export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  username: string;
  expiresAtUtc: string;
}

export interface RegistrationListItem {
  registrationId: number;
  fullName: string;
  mobileNumber: string;
  emailAddress: string;
  occupation: string;
  createdDate: string;
}

export interface RegistrationDetail {
  registrationId: number;
  fullName: string;
  mobileNumber: string;
  whatsAppNumber?: string | null;
  emailAddress: string;
  occupation: string;
  occupationOther?: string | null;
  engagementTypes: string[];
  engagementOther?: string | null;
  referralSource: string;
  referralSourceOther?: string | null;
  referralPerson?: string | null;
  referralPersonMobile?: string | null;
  consentGiven: boolean;
  createdDate: string;
}
