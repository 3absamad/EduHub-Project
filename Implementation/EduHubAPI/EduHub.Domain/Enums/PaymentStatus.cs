namespace EduHub.Domain.Enums;

/// <summary>
/// this enum represents the different statuses a payment can have within the EduHub platform.
/// </summary>
public enum PaymentStatus
{
    /// <summary>Payment has been initiated and is awaiting completion.</summary>
    Pending,
    /// <summary>Payment succeeded and was confirmed.</summary>
    Paid,
    /// <summary>Payment attempt failed.</summary>
    Failed,
    /// <summary>Checkout session was cancelled or expired before completion.</summary>
    Cancelled
}
