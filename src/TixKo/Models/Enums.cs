namespace TixKo.Models;

public enum VerificationStatus { Unverified, Pending, Verified, Rejected }
public enum ActiveStatus { Active, Inactive }
public enum EventStatus { Draft, Published, Cancelled, Completed }
public enum SeatAvailability { Available, Reserved, Occupied }
public enum OrderStatus { PendingPayment, Confirmed, Expired, Cancelled }
public enum RegistrationStatus { Pending, Confirmed, Cancelled }
public enum PaymentMethod { Cash, GCash, Maya, MariBank }
public enum PaymentStatus { Pending, Verified, Rejected }
public enum TicketStatus { Valid, Used, Cancelled }
public enum ScanResult { Success, Duplicate, Invalid }