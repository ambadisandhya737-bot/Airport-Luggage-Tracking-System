export interface LuggageItem {
  luggageId: number;
  tagNumber: string;
  passengerName: string;
  flightNo: string;
  sourcePlace: string;
  destination: string;
  weightKg: number;
  status: string;
  email: string;
  addedDate: string;
}

export const CITIES = [
  'Bangalore',
  'Delhi',
  'Mumbai',
  'Hyderabad',
  'Chennai',
  'Kolkata',
  'Goa',
] as const;

export const STATUSES = [
  'Checked-In',
  'In-Transit',
  'Arrived',
  'Lost',
  'Claimed',
  'Delivered',
] as const;
