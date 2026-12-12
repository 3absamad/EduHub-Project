namespace EduHub.Web.Models
{
    /// <summary>View model for displaying unhandled request error information.</summary>
    public class ErrorViewModel
    {
        /// <summary>Gets or sets the trace request identifier.</summary>
        public string? RequestId { get; set; }

        /// <summary>Gets a value indicating whether <see cref="RequestId"/> should be displayed.</summary>
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
