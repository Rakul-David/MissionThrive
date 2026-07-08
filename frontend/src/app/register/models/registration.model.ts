export interface RegistrationCreateDto {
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
}

export interface RegistrationResponseDto {
  registrationId: number;
  fullName: string;
  emailAddress: string;
  createdDate: string;
  redirectUrl: string;
}

export interface ExistsResponseDto {
  exists: boolean;
}
