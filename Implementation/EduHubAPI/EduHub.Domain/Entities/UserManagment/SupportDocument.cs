using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Domain.Entities.UserManagment
{
    /// <summary>Represents a document used by the support assistant.</summary>
    public class SupportDocument
    {
        /// <summary>Gets or sets the document identifier.</summary>
        public int Id { get; set; }
        /// <summary>Gets or sets the document title.</summary>
        public string Title { get; set; } = string.Empty;
        /// <summary>Gets or sets the document content.</summary>
        public string Content { get; set; } = string.Empty;
        /// <summary>Gets or sets whether the document is approved.</summary>
        public bool IsApproved { get; set; } = true;
        /// <summary>Gets or sets when the document was last updated.</summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
