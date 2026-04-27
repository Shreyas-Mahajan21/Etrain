export interface LoginRequest { email: string; password: string; }
export interface RegisterRequest { name: string; email: string; password: string; confirmPassword: string; }
export interface AuthResponse { token: string; role: string; }
export interface UserInfo { name: string; email: string; role: string; }

export interface TrainOutput {
  trainId: number; trainName: string; source: string; destination: string;
  runningDays: string; departureTime: string; arrivalTime: string;
  baseFarePerKm: number;
  route: RouteOutput[]; coaches: CoachOutput[];
}
export interface RouteOutput { stationName: string; arrivalTime: string; departureTime: string; }
export interface CoachOutput { type: string; seatCount: number; availableSeats: number; priceMultiplier?: number; }

export interface PassengerDto { name: string; gender: string; age: number; }
export interface ReservationDto {
  trainId: number; travelDate: string; fromStation: string;
  toStation: string; coachType: string; passengers: PassengerDto[];
}

export interface PassengerOutput { name: string; gender: string; age: number; seatNumber: string; berth: string; coachType: string; }
export interface PaymentOutput { amount: number; status: string; paymentDate: string; }
export interface ReservationOutput {
  reservationId: number; pnr: string; status: string;
  travelDate: string; totalAmount: number;
  passengers: PassengerOutput[]; payment: PaymentOutput | null;
}

export interface PaymentRequest { reservationId: number; amount: number; pnr: string; }
export interface FareResponse { fare: number; }
export interface AvailabilityResponse { bookedSeats: number; }
